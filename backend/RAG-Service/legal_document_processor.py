"""
Legal Document Processor for RAG Service
Fetches and processes legal documents from PostgreSQL for semantic search
"""

import psycopg2
import os
from typing import List, Dict, Optional
from loguru import logger
import getpass


class LegalDocumentProcessor:
    """Process legal documents from PostgreSQL for FAISS indexing."""

    def __init__(self, db_config: Optional[Dict] = None):
        """Initialize with database configuration."""
        default_user = getpass.getuser()

        self.db_config = db_config or {
            'host': os.getenv('POSTGRES_HOST', 'localhost'),
            'port': os.getenv('POSTGRES_PORT', '5432'),
            'database': os.getenv('POSTGRES_DB', 'efd_research'),
            'user': os.getenv('POSTGRES_USER', default_user),
            'password': os.getenv('POSTGRES_PASSWORD', '')
        }

        self.conn = None
        self.cursor = None

    def connect(self) -> bool:
        """Connect to PostgreSQL database."""
        try:
            self.conn = psycopg2.connect(**self.db_config)
            self.cursor = self.conn.cursor()
            logger.info(f"Connected to PostgreSQL: {self.db_config['database']}")
            return True
        except psycopg2.Error as e:
            logger.error(f"Failed to connect to PostgreSQL: {e}")
            return False

    def disconnect(self):
        """Close database connection."""
        if self.cursor:
            self.cursor.close()
        if self.conn:
            self.conn.close()
        logger.info("Disconnected from PostgreSQL")

    def fetch_all_legal_documents(self) -> List[Dict]:
        """
        Fetch all legal documents from PostgreSQL.

        Returns:
            List of document dictionaries with metadata
        """
        if not self.conn:
            if not self.connect():
                return []

        try:
            query = """
                SELECT
                    doc_id,
                    title,
                    country_iso3,
                    doc_type,
                    year_enacted,
                    energy_sectors,
                    policy_instruments,
                    technologies,
                    mcda_relevant,
                    affects_criteria,
                    summary_text,
                    source_db,
                    source_url
                FROM legal_documents
                ORDER BY year_enacted DESC NULLS LAST, title
            """

            self.cursor.execute(query)
            rows = self.cursor.fetchall()

            documents = []
            for row in rows:
                doc = {
                    'doc_id': str(row[0]),
                    'title': row[1],
                    'country_iso3': row[2],  # Array
                    'doc_type': row[3],
                    'year_enacted': row[4],
                    'energy_sectors': row[5] or [],  # Array
                    'policy_instruments': row[6] or [],  # Array
                    'technologies': row[7] or [],  # Array
                    'mcda_relevant': row[8],
                    'affects_criteria': row[9] or [],  # Array
                    'summary_text': row[10] or '',
                    'source_db': row[11],
                    'source_url': row[12]
                }
                documents.append(doc)

            logger.success(f"Fetched {len(documents)} legal documents from database")
            return documents

        except psycopg2.Error as e:
            logger.error(f"Failed to fetch legal documents: {e}")
            return []

    def prepare_documents_for_indexing(self, documents: List[Dict]) -> List[Dict]:
        """
        Prepare documents for FAISS indexing by creating searchable chunks.

        Args:
            documents: Raw legal documents from database

        Returns:
            List of chunks ready for embedding
        """
        chunks = []

        for doc in documents:
            # Create main chunk with full metadata
            main_text = self._create_searchable_text(doc)

            chunk = {
                'chunk_id': f"{doc['doc_id']}_main",
                'doc_id': doc['doc_id'],
                'title': doc['title'],
                'text': main_text,
                'country_iso3': doc['country_iso3'],
                'year_enacted': doc['year_enacted'],
                'doc_type': doc['doc_type'],
                'energy_sectors': doc['energy_sectors'],
                'policy_instruments': doc['policy_instruments'],
                'technologies': doc['technologies'],
                'mcda_relevant': doc['mcda_relevant'],
                'source_url': doc['source_url'],
                'category': 'legal_document'
            }
            chunks.append(chunk)

            # If summary is long, create additional chunks
            if doc.get('summary_text') and len(doc['summary_text']) > 1000:
                # Split long summaries into smaller chunks
                summary_chunks = self._split_text(doc['summary_text'], chunk_size=500)
                for i, text in enumerate(summary_chunks):
                    chunk = {
                        'chunk_id': f"{doc['doc_id']}_summary_{i}",
                        'doc_id': doc['doc_id'],
                        'title': doc['title'],
                        'text': text,
                        'country_iso3': doc['country_iso3'],
                        'year_enacted': doc['year_enacted'],
                        'doc_type': doc['doc_type'],
                        'energy_sectors': doc['energy_sectors'],
                        'policy_instruments': doc['policy_instruments'],
                        'technologies': doc['technologies'],
                        'mcda_relevant': doc['mcda_relevant'],
                        'source_url': doc['source_url'],
                        'category': 'legal_document'
                    }
                    chunks.append(chunk)

        logger.info(f"Prepared {len(chunks)} searchable chunks from {len(documents)} documents")
        return chunks

    def _create_searchable_text(self, doc: Dict) -> str:
        """Create searchable text from document metadata."""
        parts = [
            f"Title: {doc['title']}",
            f"Countries: {', '.join(doc['country_iso3'])}",
        ]

        if doc['year_enacted']:
            parts.append(f"Year: {doc['year_enacted']}")

        if doc['doc_type']:
            parts.append(f"Type: {doc['doc_type']}")

        if doc['energy_sectors']:
            parts.append(f"Energy Sectors: {', '.join(doc['energy_sectors'])}")

        if doc['policy_instruments']:
            parts.append(f"Policy Instruments: {', '.join(doc['policy_instruments'])}")

        if doc['technologies']:
            parts.append(f"Technologies: {', '.join(doc['technologies'])}")

        if doc['summary_text']:
            parts.append(f"Summary: {doc['summary_text'][:500]}")  # First 500 chars

        return "\n".join(parts)

    def _split_text(self, text: str, chunk_size: int = 500, overlap: int = 50) -> List[str]:
        """Split long text into overlapping chunks."""
        if len(text) <= chunk_size:
            return [text]

        chunks = []
        start = 0
        while start < len(text):
            end = start + chunk_size
            chunk = text[start:end]
            chunks.append(chunk)
            start = end - overlap

        return chunks


if __name__ == "__main__":
    """Test the legal document processor."""
    logger.info("Testing Legal Document Processor")

    processor = LegalDocumentProcessor()

    # Fetch documents
    documents = processor.fetch_all_legal_documents()
    logger.info(f"Fetched {len(documents)} documents")

    if documents:
        # Show sample
        sample = documents[0]
        logger.info(f"Sample document: {sample['title']}")
        logger.info(f"  Countries: {sample['country_iso3']}")
        logger.info(f"  Year: {sample['year_enacted']}")
        logger.info(f"  Sectors: {sample['energy_sectors']}")

        # Prepare for indexing
        chunks = processor.prepare_documents_for_indexing(documents)
        logger.success(f"Prepared {len(chunks)} chunks for indexing")

        # Show sample chunk
        logger.info(f"Sample chunk text:\n{chunks[0]['text'][:300]}...")

    processor.disconnect()
