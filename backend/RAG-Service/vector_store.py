"""
Vector database using FAISS for fast similarity search
"""
import os
import pickle
from typing import List, Tuple, Optional, Dict
import numpy as np
import faiss
import logging
from document_processor import DocumentChunk

logger = logging.getLogger(__name__)


class FAISSVectorStore:
    """FAISS-based vector store for literature chunks"""

    def __init__(
        self,
        embedding_dim: int,
        index_path: str = "./indices",
        index_type: str = "IndexFlatL2"
    ):
        """
        Initialize FAISS vector store

        Args:
            embedding_dim: Dimension of embeddings
            index_path: Path to save/load indices
            index_type: Type of FAISS index (IndexFlatL2, IndexIVFFlat, etc.)
        """
        self.embedding_dim = embedding_dim
        self.index_path = index_path
        self.index_type = index_type

        # Create index directory
        os.makedirs(index_path, exist_ok=True)

        # Initialize FAISS index
        if index_type == "IndexFlatL2":
            # Exact search, L2 distance (use for cosine with normalized vectors)
            self.index = faiss.IndexFlatL2(embedding_dim)
        elif index_type == "IndexFlatIP":
            # Inner product (faster for cosine similarity with normalized vectors)
            self.index = faiss.IndexFlatIP(embedding_dim)
        else:
            raise ValueError(f"Unsupported index type: {index_type}")

        # Metadata storage (chunk info, IDs, etc.)
        self.chunks: List[DocumentChunk] = []
        self.chunk_ids: List[str] = []

        logger.info(f"Initialized FAISS index: {index_type}, dim={embedding_dim}")

    def add_chunks(
        self,
        chunks: List[DocumentChunk],
        embeddings: np.ndarray
    ):
        """
        Add chunks and their embeddings to the index

        Args:
            chunks: List of DocumentChunk objects
            embeddings: numpy array of embeddings, shape (n_chunks, embedding_dim)
        """
        if len(chunks) != len(embeddings):
            raise ValueError("Number of chunks must match number of embeddings")

        if len(chunks) == 0:
            return

        # Ensure embeddings are float32
        embeddings = embeddings.astype(np.float32)

        # Normalize embeddings for cosine similarity
        faiss.normalize_L2(embeddings)

        # Add to FAISS index
        self.index.add(embeddings)

        # Store metadata
        self.chunks.extend(chunks)
        self.chunk_ids.extend([chunk.chunk_id for chunk in chunks])

        logger.info(f"Added {len(chunks)} chunks to index. Total: {self.index.ntotal}")

    def search(
        self,
        query_embedding: np.ndarray,
        top_k: int = 10,
        filters: Optional[Dict] = None
    ) -> List[Tuple[DocumentChunk, float]]:
        """
        Search for similar chunks

        Args:
            query_embedding: Query embedding vector
            top_k: Number of results to return
            filters: Optional filters (category, year, etc.)

        Returns:
            List of (DocumentChunk, similarity_score) tuples
        """
        if self.index.ntotal == 0:
            logger.warning("Index is empty, no results to return")
            return []

        # Ensure query is correct shape and type
        query_embedding = query_embedding.astype(np.float32).reshape(1, -1)

        # Normalize query
        faiss.normalize_L2(query_embedding)

        # Search
        # We retrieve more than top_k to allow for filtering
        search_k = min(top_k * 5, self.index.ntotal) if filters else top_k

        distances, indices = self.index.search(query_embedding, search_k)

        # Convert L2 distances to cosine similarity
        # For normalized vectors: cosine_sim = 1 - (L2_dist^2 / 2)
        similarities = 1 - (distances[0] ** 2) / 2

        # Gather results
        results = []
        for idx, similarity in zip(indices[0], similarities):
            if idx < 0 or idx >= len(self.chunks):
                continue

            chunk = self.chunks[idx]

            # Apply filters
            if filters:
                if 'category' in filters and chunk.category != filters['category']:
                    continue
                if 'year' in filters and chunk.year != filters['year']:
                    continue
                if 'author' in filters and filters['author'].lower() not in chunk.authors.lower():
                    continue

            results.append((chunk, float(similarity)))

            if len(results) >= top_k:
                break

        return results

    def save(self, name: str = "literature_index"):
        """
        Save index and metadata to disk

        Args:
            name: Name for the saved index files
        """
        index_file = os.path.join(self.index_path, f"{name}.faiss")
        metadata_file = os.path.join(self.index_path, f"{name}_metadata.pkl")

        # Save FAISS index
        faiss.write_index(self.index, index_file)

        # Save metadata
        metadata = {
            'chunks': self.chunks,
            'chunk_ids': self.chunk_ids,
            'embedding_dim': self.embedding_dim,
            'index_type': self.index_type
        }

        with open(metadata_file, 'wb') as f:
            pickle.dump(metadata, f)

        logger.info(f"Saved index with {self.index.ntotal} vectors to {index_file}")

    def load(self, name: str = "literature_index") -> bool:
        """
        Load index and metadata from disk

        Args:
            name: Name of the saved index files

        Returns:
            True if loaded successfully, False otherwise
        """
        index_file = os.path.join(self.index_path, f"{name}.faiss")
        metadata_file = os.path.join(self.index_path, f"{name}_metadata.pkl")

        if not os.path.exists(index_file) or not os.path.exists(metadata_file):
            logger.warning(f"Index files not found: {name}")
            return False

        try:
            # Load FAISS index
            self.index = faiss.read_index(index_file)

            # Load metadata
            with open(metadata_file, 'rb') as f:
                metadata = pickle.load(f)

            self.chunks = metadata['chunks']
            self.chunk_ids = metadata['chunk_ids']
            self.embedding_dim = metadata['embedding_dim']
            self.index_type = metadata['index_type']

            logger.info(f"Loaded index with {self.index.ntotal} vectors from {index_file}")
            return True

        except Exception as e:
            logger.error(f"Error loading index: {e}")
            return False

    def clear(self):
        """Clear the index and metadata"""
        if self.index_type == "IndexFlatL2":
            self.index = faiss.IndexFlatL2(self.embedding_dim)
        elif self.index_type == "IndexFlatIP":
            self.index = faiss.IndexFlatIP(self.embedding_dim)

        self.chunks = []
        self.chunk_ids = []
        logger.info("Index cleared")

    def get_stats(self) -> Dict:
        """Get index statistics"""
        # Count unique papers
        unique_papers = set(chunk.paper_id for chunk in self.chunks)

        # Count by category
        category_counts = {}
        for chunk in self.chunks:
            category_counts[chunk.category] = category_counts.get(chunk.category, 0) + 1

        return {
            'total_chunks': len(self.chunks),
            'total_papers': len(unique_papers),
            'categories': category_counts,
            'embedding_dim': self.embedding_dim,
            'index_type': self.index_type
        }

    def list_papers(self) -> List[Dict]:
        """
        List all unique papers with their metadata

        Returns:
            List of paper dictionaries with metadata
        """
        papers_dict = {}

        # Group chunks by paper_id
        for chunk in self.chunks:
            if chunk.paper_id not in papers_dict:
                papers_dict[chunk.paper_id] = {
                    'paper_id': chunk.paper_id,
                    'title': chunk.title,
                    'authors': chunk.authors,
                    'year': chunk.year,
                    'category': chunk.category,
                    'chunk_count': 0,
                    'publisher': getattr(chunk, 'publisher', None),
                    'doi': getattr(chunk, 'doi', None),
                    'url': getattr(chunk, 'url', None),
                    'citation': f"{chunk.authors} ({chunk.year}). {chunk.title}.",
                    'indexed_at': getattr(chunk, 'indexed_at', None)
                }

            papers_dict[chunk.paper_id]['chunk_count'] += 1

        # Convert to list and sort by title
        papers_list = list(papers_dict.values())
        papers_list.sort(key=lambda x: x['title'])

        return papers_list
