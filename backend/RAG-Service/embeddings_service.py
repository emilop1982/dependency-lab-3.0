"""
Embeddings generation service
Supports both local sentence-transformers and OpenAI embeddings
"""
import os
from typing import List
import numpy as np
from sentence_transformers import SentenceTransformer
import logging

logger = logging.getLogger(__name__)


class EmbeddingsService:
    """Generate text embeddings using local or cloud models"""

    def __init__(
        self,
        model_name: str = "sentence-transformers/all-MiniLM-L6-v2",
        use_local: bool = True
    ):
        """
        Initialize embeddings service

        Args:
            model_name: Name of the embedding model
            use_local: Use local sentence-transformers (True) or OpenAI API (False)
        """
        self.use_local = use_local
        self.model_name = model_name

        if use_local:
            logger.info(f"Loading local embedding model: {model_name}")
            self.model = SentenceTransformer(model_name)
            self.embedding_dim = self.model.get_sentence_embedding_dimension()
            logger.info(f"Model loaded. Embedding dimension: {self.embedding_dim}")
        else:
            # OpenAI embeddings (requires API key)
            try:
                import openai
                self.openai_client = openai.OpenAI(api_key=os.getenv('OPENAI_API_KEY'))
                self.embedding_dim = 1536  # text-embedding-3-small dimension
                logger.info("Using OpenAI embeddings")
            except ImportError:
                raise ImportError("OpenAI package not installed. Run: pip install openai")

    def embed_texts(self, texts: List[str]) -> np.ndarray:
        """
        Generate embeddings for a list of texts

        Args:
            texts: List of text strings to embed

        Returns:
            numpy array of shape (len(texts), embedding_dim)
        """
        if not texts:
            return np.array([])

        if self.use_local:
            return self._embed_local(texts)
        else:
            return self._embed_openai(texts)

    def embed_query(self, query: str) -> np.ndarray:
        """
        Generate embedding for a single query

        Args:
            query: Query text

        Returns:
            numpy array of shape (embedding_dim,)
        """
        return self.embed_texts([query])[0]

    def _embed_local(self, texts: List[str]) -> np.ndarray:
        """Generate embeddings using local sentence-transformers model"""
        try:
            # sentence-transformers handles batching automatically
            embeddings = self.model.encode(
                texts,
                show_progress_bar=len(texts) > 100,
                convert_to_numpy=True,
                normalize_embeddings=True  # L2 normalization for cosine similarity
            )
            return embeddings

        except Exception as e:
            logger.error(f"Error generating local embeddings: {e}")
            raise

    def _embed_openai(self, texts: List[str]) -> np.ndarray:
        """Generate embeddings using OpenAI API"""
        try:
            # OpenAI has a max batch size, so we need to chunk
            batch_size = 100
            all_embeddings = []

            for i in range(0, len(texts), batch_size):
                batch = texts[i:i + batch_size]

                response = self.openai_client.embeddings.create(
                    model=self.model_name,
                    input=batch
                )

                batch_embeddings = [item.embedding for item in response.data]
                all_embeddings.extend(batch_embeddings)

            return np.array(all_embeddings, dtype=np.float32)

        except Exception as e:
            logger.error(f"Error generating OpenAI embeddings: {e}")
            raise

    def get_embedding_dim(self) -> int:
        """Return the dimension of the embeddings"""
        return self.embedding_dim
