"""
Vector store wrapper for ChromaDB - handles paper storage and semantic search
"""
import chromadb
from chromadb.config import Settings
from sentence_transformers import SentenceTransformer
from typing import List, Dict, Optional
import logging

logging.basicConfig(level=logging.INFO)
logger = logging.getLogger(__name__)


class LiteratureVectorStore:
    """Manages academic papers in a vector database using ChromaDB"""

    def __init__(self, persist_directory: str = "./chroma_db"):
        """
        Initialize the vector store

        Args:
            persist_directory: Directory to store ChromaDB data
        """
        logger.info(f"Initializing LiteratureVectorStore at {persist_directory}")

        # Initialize ChromaDB client with persistence
        self.client = chromadb.Client(Settings(
            persist_directory=persist_directory,
            anonymized_telemetry=False
        ))

        # Load embedding model (local, no API needed)
        logger.info("Loading sentence-transformers model...")
        self.embedding_model = SentenceTransformer('all-MiniLM-L6-v2')
        logger.info("Model loaded successfully")

        # Get or create collection for papers
        self.collection = self.client.get_or_create_collection(
            name="academic_papers",
            metadata={"description": "Academic literature for dependency theory and trade economics"}
        )

        logger.info(f"Collection has {self.collection.count()} documents")

    def add_paper_chunk(
        self,
        chunk_id: str,
        text: str,
        metadata: Dict
    ) -> None:
        """
        Add a single chunk from a paper to the vector store

        Args:
            chunk_id: Unique identifier for this chunk
            text: The text content to embed and store
            metadata: Dictionary with paper info (title, authors, year, page, etc.)
        """
        # Generate embedding
        embedding = self.embedding_model.encode(text).tolist()

        # Add to collection
        self.collection.add(
            ids=[chunk_id],
            embeddings=[embedding],
            documents=[text],
            metadatas=[metadata]
        )

        logger.debug(f"Added chunk {chunk_id} with {len(text)} chars")

    def add_paper_chunks_batch(
        self,
        chunk_ids: List[str],
        texts: List[str],
        metadatas: List[Dict]
    ) -> None:
        """
        Add multiple chunks at once (more efficient)

        Args:
            chunk_ids: List of unique identifiers
            texts: List of text contents
            metadatas: List of metadata dicts
        """
        # Generate embeddings for all texts
        embeddings = self.embedding_model.encode(texts).tolist()

        # Add batch to collection
        self.collection.add(
            ids=chunk_ids,
            embeddings=embeddings,
            documents=texts,
            metadatas=metadatas
        )

        logger.info(f"Added batch of {len(chunk_ids)} chunks")

    def search(
        self,
        query: str,
        top_k: int = 5,
        filters: Optional[Dict] = None
    ) -> List[Dict]:
        """
        Search for relevant paper chunks using semantic similarity

        Args:
            query: The search query
            top_k: Number of results to return
            filters: Optional metadata filters (e.g., {"year": 2020})

        Returns:
            List of search results with text, metadata, and similarity scores
        """
        # Generate query embedding
        query_embedding = self.embedding_model.encode(query).tolist()

        # Search in collection
        results = self.collection.query(
            query_embeddings=[query_embedding],
            n_results=top_k,
            where=filters if filters else None
        )

        # Format results
        formatted_results = []
        for i in range(len(results['ids'][0])):
            formatted_results.append({
                "chunk_id": results['ids'][0][i],
                "text": results['documents'][0][i],
                "metadata": results['metadatas'][0][i],
                "similarity": 1 - results['distances'][0][i],  # Convert distance to similarity
            })

        logger.info(f"Search for '{query}' returned {len(formatted_results)} results")
        return formatted_results

    def count(self) -> int:
        """Return total number of chunks in the database"""
        return self.collection.count()

    def delete_paper(self, paper_id: str) -> int:
        """
        Delete all chunks from a specific paper

        Args:
            paper_id: The paper identifier

        Returns:
            Number of chunks deleted
        """
        # Get all chunks for this paper
        results = self.collection.get(
            where={"paper_id": paper_id}
        )

        if results['ids']:
            self.collection.delete(ids=results['ids'])
            count = len(results['ids'])
            logger.info(f"Deleted {count} chunks for paper {paper_id}")
            return count

        return 0

    def get_stats(self) -> Dict:
        """Get statistics about the vector store"""
        return {
            "total_chunks": self.count(),
            "collection_name": self.collection.name,
            "embedding_model": "all-MiniLM-L6-v2",
            "embedding_dimensions": 384
        }

    def list_papers(self) -> Dict[str, Dict]:
        """
        List all unique papers in the vector store with their metadata

        Returns:
            Dictionary mapping paper_id to aggregated metadata
        """
        # Get all documents
        all_data = self.collection.get()

        # Group by paper_id
        papers_map = {}
        for i, metadata in enumerate(all_data['metadatas']):
            paper_id = metadata.get('paper_id', 'unknown')

            if paper_id not in papers_map:
                # First time seeing this paper, initialize it
                papers_map[paper_id] = {
                    'title': metadata.get('title', 'Untitled'),
                    'authors': metadata.get('authors', 'Unknown'),
                    'year': metadata.get('year', 0),
                    'category': metadata.get('category', 'unknown'),
                    'publisher': metadata.get('publisher'),
                    'doi': metadata.get('doi'),
                    'url': metadata.get('url'),
                    'indexed_at': metadata.get('indexed_at', ''),
                    'chunk_count': 0
                }

            # Increment chunk count
            papers_map[paper_id]['chunk_count'] += 1

        logger.info(f"Found {len(papers_map)} unique papers")
        return papers_map
