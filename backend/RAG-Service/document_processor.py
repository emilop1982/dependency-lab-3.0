"""
Document processing: PDF/Markdown parsing and semantic chunking
"""
import os
import re
from typing import List, Dict, Tuple, Optional
from dataclasses import dataclass
import PyPDF2
import pdfplumber
from pathlib import Path
import logging

logger = logging.getLogger(__name__)


@dataclass
class DocumentChunk:
    """Represents a chunk of text from a document"""
    chunk_id: str
    paper_id: str
    title: str
    authors: str
    year: int
    category: str
    page: int
    text: str
    metadata: Dict


class DocumentProcessor:
    """Processes PDFs and Markdown files into semantic chunks"""

    def __init__(
        self,
        chunk_size: int = 500,
        chunk_overlap: int = 50,
        max_chunks: int = 1000
    ):
        self.chunk_size = chunk_size
        self.chunk_overlap = chunk_overlap
        self.max_chunks = max_chunks

    def process_pdf(
        self,
        file_path: str,
        category: str
    ) -> List[DocumentChunk]:
        """
        Extract text from PDF and split into chunks

        Args:
            file_path: Path to PDF file
            category: Literature category

        Returns:
            List of DocumentChunk objects
        """
        logger.info(f"Processing PDF: {file_path}")

        try:
            # Extract metadata from filename and PDF
            metadata = self._extract_pdf_metadata(file_path)

            # Extract text from PDF
            full_text, page_texts = self._extract_pdf_text(file_path)

            if not full_text.strip():
                logger.warning(f"No text extracted from {file_path}")
                return []

            # Create chunks
            chunks = self._create_chunks(
                full_text=full_text,
                page_texts=page_texts,
                file_path=file_path,
                category=category,
                metadata=metadata
            )

            logger.info(f"Created {len(chunks)} chunks from {os.path.basename(file_path)}")
            return chunks

        except Exception as e:
            logger.error(f"Error processing PDF {file_path}: {e}")
            return []

    def process_markdown(
        self,
        file_path: str,
        category: str
    ) -> List[DocumentChunk]:
        """
        Extract text from Markdown and split into chunks

        Args:
            file_path: Path to Markdown file
            category: Literature category

        Returns:
            List of DocumentChunk objects
        """
        logger.info(f"Processing Markdown: {file_path}")

        try:
            with open(file_path, 'r', encoding='utf-8') as f:
                full_text = f.read()

            # Extract metadata from Markdown frontmatter or filename
            metadata = self._extract_markdown_metadata(file_path, full_text)

            # For Markdown, treat as single "page" since no page numbers
            page_texts = {1: full_text}

            # Create chunks
            chunks = self._create_chunks(
                full_text=full_text,
                page_texts=page_texts,
                file_path=file_path,
                category=category,
                metadata=metadata
            )

            logger.info(f"Created {len(chunks)} chunks from {os.path.basename(file_path)}")
            return chunks

        except Exception as e:
            logger.error(f"Error processing Markdown {file_path}: {e}")
            return []

    def _extract_pdf_text(self, file_path: str) -> Tuple[str, Dict[int, str]]:
        """
        Extract text from PDF using pdfplumber (better for complex PDFs)
        Falls back to PyPDF2 if pdfplumber fails

        Returns:
            Tuple of (full_text, page_texts_dict)
        """
        page_texts = {}

        try:
            # Try pdfplumber first (better quality)
            with pdfplumber.open(file_path) as pdf:
                for page_num, page in enumerate(pdf.pages, start=1):
                    text = page.extract_text()
                    if text:
                        page_texts[page_num] = text

            full_text = "\n\n".join(page_texts.values())

        except Exception as e:
            logger.warning(f"pdfplumber failed for {file_path}, trying PyPDF2: {e}")

            try:
                # Fallback to PyPDF2
                with open(file_path, 'rb') as f:
                    pdf_reader = PyPDF2.PdfReader(f)
                    for page_num in range(len(pdf_reader.pages)):
                        page = pdf_reader.pages[page_num]
                        text = page.extract_text()
                        if text:
                            page_texts[page_num + 1] = text

                full_text = "\n\n".join(page_texts.values())

            except Exception as e2:
                logger.error(f"Both PDF extraction methods failed: {e2}")
                return "", {}

        return full_text, page_texts

    def _extract_pdf_metadata(self, file_path: str) -> Dict:
        """Extract metadata from PDF file and filename"""
        filename = os.path.basename(file_path)
        paper_id = Path(file_path).stem

        # Try to extract metadata from PDF
        try:
            with open(file_path, 'rb') as f:
                pdf_reader = PyPDF2.PdfReader(f)
                metadata = pdf_reader.metadata or {}
        except:
            metadata = {}

        # Parse filename for author/year (common patterns in academic PDFs)
        # Example: "Dosantos 1970.pdf" or "Marini-1992.pdf"
        year_match = re.search(r'(\d{4})', filename)
        year = int(year_match.group(1)) if year_match else 2020

        # Extract author from filename
        author_match = re.match(r'^([A-Za-z\-]+)', filename)
        authors = author_match.group(1).replace('-', ' ') if author_match else "Unknown"

        # Try to get title from PDF metadata or filename
        title = metadata.get('/Title', '') or filename.replace('.pdf', '')

        return {
            'paper_id': paper_id,
            'title': title,
            'authors': authors,
            'year': year,
            'filename': filename
        }

    def _extract_markdown_metadata(self, file_path: str, content: str) -> Dict:
        """Extract metadata from Markdown frontmatter or content"""
        filename = os.path.basename(file_path)
        paper_id = Path(file_path).stem

        # Try to extract from Markdown frontmatter
        frontmatter_match = re.match(r'^---\s*\n(.*?)\n---', content, re.DOTALL)

        if frontmatter_match:
            frontmatter = frontmatter_match.group(1)
            # Simple key: value parsing
            metadata = {}
            for line in frontmatter.split('\n'):
                if ':' in line:
                    key, value = line.split(':', 1)
                    metadata[key.strip().lower()] = value.strip()
        else:
            metadata = {}

        # Extract title from first # heading or filename
        title_match = re.search(r'^#\s+(.+)$', content, re.MULTILINE)
        title = title_match.group(1) if title_match else filename.replace('.md', '')

        # Extract author and year from metadata or filename
        authors = metadata.get('authors', metadata.get('author', 'Unknown'))

        # Check for Lopez papers specifically
        if 'lopez' in filename.lower():
            authors = 'López, E.'
            year = 2025
            if 'beyond' in filename.lower():
                title = 'Beyond Obsolescence: Dependency Analysis in the Multipolar Era'
            elif 'sdi' in filename.lower() or 'synthetic' in filename.lower():
                title = 'Dependency Theory and the Synthetic Dependency Index'
        else:
            year_match = re.search(r'(\d{4})', filename)
            year = int(year_match.group(1)) if year_match else int(metadata.get('year', 2020))

        return {
            'paper_id': paper_id,
            'title': title,
            'authors': authors,
            'year': year,
            'filename': filename
        }

    def _create_chunks(
        self,
        full_text: str,
        page_texts: Dict[int, str],
        file_path: str,
        category: str,
        metadata: Dict
    ) -> List[DocumentChunk]:
        """
        Split document into overlapping chunks with page tracking
        """
        chunks = []

        # Clean the text
        full_text = self._clean_text(full_text)

        # Split by paragraphs first (better semantic boundaries)
        paragraphs = re.split(r'\n\s*\n', full_text)

        current_chunk = ""
        chunk_counter = 0
        current_page = 1
        chars_in_page = 0
        page_char_counts = {page: len(text) for page, text in page_texts.items()}

        for paragraph in paragraphs:
            paragraph = paragraph.strip()
            if not paragraph:
                continue

            # Track which page we're on based on character count
            chars_in_page += len(paragraph)
            while current_page in page_char_counts and chars_in_page > page_char_counts[current_page]:
                chars_in_page -= page_char_counts[current_page]
                current_page += 1

            # If adding this paragraph would exceed chunk size, save current chunk
            if len(current_chunk) + len(paragraph) > self.chunk_size and current_chunk:
                chunk_id = f"{metadata['paper_id']}_chunk_{chunk_counter}"

                chunks.append(DocumentChunk(
                    chunk_id=chunk_id,
                    paper_id=metadata['paper_id'],
                    title=metadata['title'],
                    authors=metadata['authors'],
                    year=metadata['year'],
                    category=category,
                    page=max(1, current_page - 1),
                    text=current_chunk,
                    metadata=metadata
                ))

                chunk_counter += 1

                # Start new chunk with overlap
                words = current_chunk.split()
                overlap_words = words[-self.chunk_overlap:] if len(words) > self.chunk_overlap else []
                current_chunk = ' '.join(overlap_words) + ' ' + paragraph
            else:
                current_chunk += ' ' + paragraph if current_chunk else paragraph

            # Safety limit
            if chunk_counter >= self.max_chunks:
                logger.warning(f"Reached max chunks ({self.max_chunks}) for {file_path}")
                break

        # Add final chunk
        if current_chunk.strip():
            chunk_id = f"{metadata['paper_id']}_chunk_{chunk_counter}"
            chunks.append(DocumentChunk(
                chunk_id=chunk_id,
                paper_id=metadata['paper_id'],
                title=metadata['title'],
                authors=metadata['authors'],
                year=metadata['year'],
                category=category,
                page=current_page,
                text=current_chunk,
                metadata=metadata
            ))

        return chunks

    def _clean_text(self, text: str) -> str:
        """Clean extracted text"""
        # Remove excessive whitespace
        text = re.sub(r'\s+', ' ', text)

        # Remove page numbers and headers (common patterns)
        text = re.sub(r'\n\s*\d+\s*\n', '\n', text)

        # Remove URLs
        text = re.sub(r'http[s]?://\S+', '', text)

        return text.strip()
