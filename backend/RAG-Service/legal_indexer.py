"""
Legal Documents Indexer for FAISS
Creates vector embeddings and FAISS index for legal documents
"""

import pickle
from pathlib import Path
from typing import List, Dict
import numpy as np
from loguru import logger
import faiss

from legal_document_processor import LegalDocumentProcessor
from embeddings_service import EmbeddingsService


class LegalIndexer:
    """Index legal documents using FAISS for semantic search."""

    def __init__(
        self,
        index_path: Path = Path("./indices/legal"),
        embedding_model: str = "sentence-transformers/all-MiniLM-L6-v2"
    ):
        """
        Initialize legal indexer.

        Args:
            index_path: Directory to save FAISS index
            embedding_model: Model for generating embeddings
        """
        self.index_path = Path(index_path)
        self.index_path.mkdir(parents=True, exist_ok=True)

        self.index_file = self.index_path / "legal_index.faiss"
        self.metadata_file = self.index_path / "legal_metadata.pkl"

        # Initialize embeddings service (local, no API key needed)
        self.embeddings_service = EmbeddingsService(
            model_name=embedding_model,
            use_local=True
        )

        self.index = None
        self.metadata = []

        logger.info(f"Legal Indexer initialized. Index path: {self.index_path}")

    def index_all_documents(self, force_reindex: bool = False) -> Dict:
        """
        Index all legal documents from PostgreSQL.

        Args:
            force_reindex: If True, rebuild index even if exists

        Returns:
            Dict with indexing statistics
        """
        # Check if index already exists
        if not force_reindex and self.index_file.exists() and self.metadata_file.exists():
            logger.info("Index already exists. Use force_reindex=True to rebuild.")
            self.load_index()
            return {
                'status': 'loaded',
                'num_documents': len(self.metadata),
                'index_exists': True
            }

        logger.info("Starting legal document indexing...")

        # Step 1: Fetch documents from PostgreSQL
        processor = LegalDocumentProcessor()
        documents = processor.fetch_all_legal_documents()
        processor.disconnect()

        if not documents:
            logger.error("No documents found in database")
            return {'status': 'error', 'message': 'No documents found'}

        # Step 2: Prepare chunks for indexing
        chunks = processor.prepare_documents_for_indexing(documents)
        logger.info(f"Prepared {len(chunks)} chunks for indexing")

        # Step 3: Generate embeddings
        logger.info("Generating embeddings (this may take a few minutes)...")
        texts = [chunk['text'] for chunk in chunks]
        embeddings = self.embeddings_service.embed_texts(texts)

        logger.success(f"Generated {len(embeddings)} embeddings")

        # Step 4: Create FAISS index
        logger.info("Creating FAISS index...")
        dimension = embeddings.shape[1]
        self.index = faiss.IndexFlatIP(dimension)  # Inner product (cosine similarity with normalized vectors)

        # Normalize embeddings for cosine similarity
        faiss.normalize_L2(embeddings)

        # Add embeddings to index
        self.index.add(embeddings)

        # Store metadata
        self.metadata = chunks

        logger.success(f"Index created with {self.index.ntotal} vectors")

        # Step 5: Save index to disk
        self.save_index()

        return {
            'status': 'success',
            'num_documents': len(documents),
            'num_chunks': len(chunks),
            'num_vectors': self.index.ntotal,
            'dimension': dimension
        }

    def save_index(self):
        """Save FAISS index and metadata to disk."""
        if self.index is None:
            logger.error("No index to save")
            return

        # Save FAISS index
        faiss.write_index(self.index, str(self.index_file))
        logger.success(f"Saved FAISS index to {self.index_file}")

        # Save metadata
        with open(self.metadata_file, 'wb') as f:
            pickle.dump(self.metadata, f)
        logger.success(f"Saved metadata to {self.metadata_file}")

    def load_index(self):
        """Load FAISS index and metadata from disk."""
        if not self.index_file.exists() or not self.metadata_file.exists():
            logger.error("Index files not found. Run index_all_documents() first.")
            return False

        # Load FAISS index
        self.index = faiss.read_index(str(self.index_file))
        logger.info(f"Loaded FAISS index with {self.index.ntotal} vectors")

        # Load metadata
        with open(self.metadata_file, 'rb') as f:
            self.metadata = pickle.load(f)
        logger.info(f"Loaded metadata for {len(self.metadata)} chunks")

        return True

    def search(
        self,
        query: str,
        top_k: int = 10,
        filters: Dict = None
    ) -> List[Dict]:
        """
        Search legal documents by semantic similarity.

        Args:
            query: Search query
            top_k: Number of results to return
            filters: Optional filters (country_iso3, year_enacted, etc.)

        Returns:
            List of matching documents with similarity scores
        """
        if self.index is None:
            if not self.load_index():
                return []

        # Generate query embedding
        query_embedding = self.embeddings_service.embed_query(query)
        query_embedding = np.array([query_embedding], dtype=np.float32)

        # Normalize for cosine similarity
        faiss.normalize_L2(query_embedding)

        # Search
        similarities, indices = self.index.search(query_embedding, top_k * 2)  # Get more for filtering

        # Prepare results
        results = []
        for similarity, idx in zip(similarities[0], indices[0]):
            if idx == -1:  # FAISS returns -1 for empty results
                continue

            chunk = self.metadata[idx]

            # Apply filters
            if filters:
                if 'country_iso3' in filters:
                    if not any(c in chunk['country_iso3'] for c in filters['country_iso3']):
                        continue

                if 'year_enacted' in filters:
                    if chunk['year_enacted'] != filters['year_enacted']:
                        continue

                if 'mcda_relevant' in filters:
                    if chunk['mcda_relevant'] != filters['mcda_relevant']:
                        continue

            result = {
                'chunk_id': chunk['chunk_id'],
                'doc_id': chunk['doc_id'],
                'title': chunk['title'],
                'text': chunk['text'],
                'country_iso3': chunk['country_iso3'],
                'year_enacted': chunk['year_enacted'],
                'doc_type': chunk['doc_type'],
                'energy_sectors': chunk['energy_sectors'],
                'policy_instruments': chunk['policy_instruments'],
                'technologies': chunk['technologies'],
                'mcda_relevant': chunk['mcda_relevant'],
                'source_url': chunk['source_url'],
                'similarity': float(similarity)
            }
            results.append(result)

            if len(results) >= top_k:
                break

        return results


def main():
    """Index legal documents."""
    logger.info("="*80)
    logger.info("Legal Documents Indexer")
    logger.info("="*80)

    indexer = LegalIndexer()

    # Index all documents
    stats = indexer.index_all_documents(force_reindex=True)

    logger.info("Indexing Results:")
    for key, value in stats.items():
        logger.info(f"  {key}: {value}")

    # Test search
    if stats['status'] == 'success':
        logger.info("\nTesting search...")
        results = indexer.search("renewable energy solar power", top_k=5)

        logger.info(f"Found {len(results)} results:")
        for i, result in enumerate(results, 1):
            logger.info(f"{i}. {result['title']}")
            logger.info(f"   Countries: {result['country_iso3']}")
            logger.info(f"   Year: {result['year_enacted']}")
            logger.info(f"   Similarity: {result['similarity']:.3f}")
            logger.info(f"   Sectors: {result['energy_sectors']}")


if __name__ == "__main__":
    # Configure logging
    logger.remove()
    logger.add(
        lambda msg: print(msg, end=''),
        format="<green>{time:HH:mm:ss}</green> | <level>{level: <8}</level> | <level>{message}</level>",
        level="INFO"
    )

    main()
