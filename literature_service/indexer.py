"""
PDF indexer - extracts text from PDFs and chunks it for vector storage
"""
import PyPDF2
import re
from pathlib import Path
from typing import List, Dict, Optional
import logging

logging.basicConfig(level=logging.INFO)
logger = logging.getLogger(__name__)


class PaperIndexer:
    """Handles PDF extraction and chunking for indexing"""

    def __init__(self, chunk_size: int = 1000, chunk_overlap: int = 200):
        """
        Initialize the indexer

        Args:
            chunk_size: Target size of each chunk in characters
            chunk_overlap: Overlap between consecutive chunks
        """
        self.chunk_size = chunk_size
        self.chunk_overlap = chunk_overlap

    def extract_text_from_pdf(self, pdf_path: str) -> List[Dict]:
        """
        Extract text from PDF and maintain page numbers

        Args:
            pdf_path: Path to the PDF file

        Returns:
            List of dicts with {page_num, text}
        """
        pages = []

        try:
            with open(pdf_path, 'rb') as file:
                pdf_reader = PyPDF2.PdfReader(file)
                total_pages = len(pdf_reader.pages)

                logger.info(f"Processing PDF: {pdf_path} ({total_pages} pages)")

                for page_num in range(total_pages):
                    page = pdf_reader.pages[page_num]
                    text = page.extract_text()

                    # Clean the text
                    text = self._clean_text(text)

                    if text.strip():  # Only add non-empty pages
                        pages.append({
                            "page_num": page_num + 1,  # 1-indexed
                            "text": text
                        })

                logger.info(f"Extracted text from {len(pages)} pages")

        except Exception as e:
            logger.error(f"Error extracting PDF {pdf_path}: {e}")
            raise

        return pages

    def _clean_text(self, text: str) -> str:
        """
        Clean extracted text

        Args:
            text: Raw text from PDF

        Returns:
            Cleaned text
        """
        # Remove excessive whitespace
        text = re.sub(r'\s+', ' ', text)

        # Remove page numbers and headers/footers (heuristic)
        text = re.sub(r'^\d+\s*$', '', text, flags=re.MULTILINE)

        # Remove strange characters
        text = text.replace('\x00', '')

        return text.strip()

    def chunk_text(
        self,
        pages: List[Dict],
        paper_id: str,
        metadata: Dict
    ) -> List[Dict]:
        """
        Split pages into overlapping chunks

        Args:
            pages: List of page dicts from extract_text_from_pdf
            paper_id: Unique identifier for the paper
            metadata: Paper metadata (title, authors, year, etc.)

        Returns:
            List of chunk dicts ready for indexing
        """
        chunks = []
        chunk_counter = 0

        # Combine all pages into one text while tracking page boundaries
        full_text = ""
        page_boundaries = []

        for page in pages:
            page_start = len(full_text)
            full_text += page["text"] + " "
            page_boundaries.append({
                "start": page_start,
                "end": len(full_text),
                "page_num": page["page_num"]
            })

        # Create overlapping chunks
        start = 0
        while start < len(full_text):
            end = start + self.chunk_size
            chunk_text = full_text[start:end].strip()

            if chunk_text:
                # Find which page this chunk belongs to
                chunk_mid = start + (end - start) // 2
                page_num = self._find_page_for_position(chunk_mid, page_boundaries)

                chunk_id = f"{paper_id}_chunk_{chunk_counter}"
                chunk_counter += 1

                # Create chunk metadata
                chunk_metadata = {
                    **metadata,  # Include all paper metadata
                    "paper_id": paper_id,
                    "chunk_id": chunk_id,
                    "page": page_num,
                    "chunk_index": chunk_counter - 1
                }

                chunks.append({
                    "chunk_id": chunk_id,
                    "text": chunk_text,
                    "metadata": chunk_metadata
                })

            # Move to next chunk with overlap
            start += (self.chunk_size - self.chunk_overlap)

        logger.info(f"Created {len(chunks)} chunks for paper {paper_id}")
        return chunks

    def _find_page_for_position(self, position: int, page_boundaries: List[Dict]) -> int:
        """Find which page a character position belongs to"""
        for boundary in page_boundaries:
            if boundary["start"] <= position < boundary["end"]:
                return boundary["page_num"]
        # Default to last page if not found
        return page_boundaries[-1]["page_num"] if page_boundaries else 1

    def index_pdf(
        self,
        pdf_path: str,
        paper_id: str,
        title: str,
        authors: List[str],
        year: int,
        category: str,
        additional_metadata: Optional[Dict] = None
    ) -> List[Dict]:
        """
        Full pipeline: extract PDF → chunk → prepare for indexing

        Args:
            pdf_path: Path to PDF file
            paper_id: Unique identifier
            title: Paper title
            authors: List of author names
            year: Publication year
            category: Category (e.g., "dependency_theory")
            additional_metadata: Any extra metadata

        Returns:
            List of chunks ready to add to vector store
        """
        # Base metadata
        metadata = {
            "title": title,
            "authors": ", ".join(authors),
            "year": year,
            "category": category,
            "filename": Path(pdf_path).name
        }

        # Add additional metadata if provided
        if additional_metadata:
            metadata.update(additional_metadata)

        # Extract text from PDF
        pages = self.extract_text_from_pdf(pdf_path)

        if not pages:
            logger.warning(f"No text extracted from {pdf_path}")
            return []

        # Create chunks
        chunks = self.chunk_text(pages, paper_id, metadata)

        logger.info(f"Successfully indexed {pdf_path}: {len(chunks)} chunks")
        return chunks


def create_paper_metadata(
    title: str,
    authors: List[str],
    year: int,
    category: str,
    publisher: Optional[str] = None,
    doi: Optional[str] = None,
    url: Optional[str] = None
) -> Dict:
    """
    Helper function to create standardized paper metadata

    Args:
        title: Paper title
        authors: List of authors
        year: Publication year
        category: Category/topic
        publisher: Publisher name
        doi: DOI identifier
        url: URL to paper

    Returns:
        Metadata dict
    """
    metadata = {
        "title": title,
        "authors": ", ".join(authors),
        "year": year,
        "category": category
    }

    if publisher:
        metadata["publisher"] = publisher
    if doi:
        metadata["doi"] = doi
    if url:
        metadata["url"] = url

    return metadata
