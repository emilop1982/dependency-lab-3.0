"""
Document indexing pipeline
Processes PDFs and Markdown files from the RAG literature directory
"""
import os
from pathlib import Path
from typing import List, Dict
import time
import logging
from tqdm import tqdm

from document_processor import DocumentProcessor, DocumentChunk
from embeddings_service import EmbeddingsService
from vector_store import FAISSVectorStore

logger = logging.getLogger(__name__)


class LiteratureIndexer:
    """Indexes literature from the organized RAG directory"""

    def __init__(
        self,
        rag_data_path: str,
        embedding_service: EmbeddingsService,
        vector_store: FAISSVectorStore,
        chunk_size: int = 500,
        chunk_overlap: int = 50
    ):
        """
        Initialize the indexer

        Args:
            rag_data_path: Path to the RAG literature directory
            embedding_service: Embeddings generation service
            vector_store: Vector database
            chunk_size: Size of text chunks
            chunk_overlap: Overlap between chunks
        """
        self.rag_data_path = rag_data_path
        self.embedding_service = embedding_service
        self.vector_store = vector_store
        self.document_processor = DocumentProcessor(
            chunk_size=chunk_size,
            chunk_overlap=chunk_overlap
        )

        # Literature categories (matches the organized folder structure)
        self.categories = [
            "dependency_theory_core",
            "structural_dependency",
            "contemporary_dependency",
            "financialization",
            "world_systems_theory",
            "developmental_state",
            "global_value_chains",
            "imperialism",
            "geopolitics",
            "samir_amin",
            "regional_studies"
        ]

    def index_all(
        self,
        force_reindex: bool = False,
        specific_categories: List[str] = None
    ) -> Dict:
        """
        Index all documents from the RAG directory

        Args:
            force_reindex: If True, clear existing index and reindex
            specific_categories: If provided, only index these categories

        Returns:
            Dictionary with indexing statistics
        """
        start_time = time.time()

        if force_reindex:
            logger.info("Forcing reindex, clearing existing data")
            self.vector_store.clear()

        # Determine which categories to index
        categories_to_index = specific_categories if specific_categories else self.categories

        logger.info(f"Starting indexing of {len(categories_to_index)} categories")

        all_chunks = []
        documents_processed = 0
        errors = []

        # Process each category
        for category in categories_to_index:
            category_path = os.path.join(self.rag_data_path, category)

            if not os.path.exists(category_path):
                logger.warning(f"Category path not found: {category_path}")
                continue

            logger.info(f"\n{'='*60}")
            logger.info(f"Processing category: {category}")
            logger.info(f"{'='*60}")

            # Find all PDFs and Markdown files
            files = list(Path(category_path).rglob("*.pdf")) + \
                    list(Path(category_path).rglob("*.md"))

            # Filter out README files
            files = [f for f in files if 'README' not in f.name]

            logger.info(f"Found {len(files)} documents in {category}")

            # Process each file
            for file_path in tqdm(files, desc=f"Processing {category}"):
                try:
                    if file_path.suffix == '.pdf':
                        chunks = self.document_processor.process_pdf(
                            str(file_path),
                            category
                        )
                    elif file_path.suffix == '.md':
                        chunks = self.document_processor.process_markdown(
                            str(file_path),
                            category
                        )
                    else:
                        continue

                    if chunks:
                        all_chunks.extend(chunks)
                        documents_processed += 1
                        logger.debug(f"  ✓ {file_path.name}: {len(chunks)} chunks")
                    else:
                        logger.warning(f"  ⚠ No chunks extracted from {file_path.name}")

                except Exception as e:
                    error_msg = f"Error processing {file_path.name}: {e}"
                    logger.error(error_msg)
                    errors.append(error_msg)

        # Generate embeddings for all chunks
        if all_chunks:
            logger.info(f"\n{'='*60}")
            logger.info(f"Generating embeddings for {len(all_chunks)} chunks")
            logger.info(f"{'='*60}")

            # Extract texts
            chunk_texts = [chunk.text for chunk in all_chunks]

            # Generate embeddings in batches
            batch_size = 100
            all_embeddings = []

            for i in tqdm(range(0, len(chunk_texts), batch_size), desc="Generating embeddings"):
                batch = chunk_texts[i:i + batch_size]
                embeddings = self.embedding_service.embed_texts(batch)
                all_embeddings.append(embeddings)

            # Concatenate all embeddings
            import numpy as np
            embeddings_array = np.vstack(all_embeddings)

            # Add to vector store
            logger.info("Adding chunks to vector store")
            self.vector_store.add_chunks(all_chunks, embeddings_array)

            # Save the index
            logger.info("Saving index to disk")
            self.vector_store.save("literature_index")

        elapsed_time = time.time() - start_time

        # Generate statistics
        stats = {
            'success': len(errors) == 0,
            'documents_processed': documents_processed,
            'chunks_created': len(all_chunks),
            'time_elapsed': elapsed_time,
            'errors': errors,
            'categories_indexed': categories_to_index
        }

        logger.info(f"\n{'='*60}")
        logger.info("INDEXING COMPLETE")
        logger.info(f"{'='*60}")
        logger.info(f"Documents processed: {documents_processed}")
        logger.info(f"Chunks created: {len(all_chunks)}")
        logger.info(f"Time elapsed: {elapsed_time:.2f}s")
        logger.info(f"Errors: {len(errors)}")

        if errors:
            logger.warning("Errors encountered:")
            for error in errors[:10]:  # Show first 10 errors
                logger.warning(f"  - {error}")

        return stats

    def index_single_document(
        self,
        file_path: str,
        category: str
    ) -> Dict:
        """
        Index a single document

        Args:
            file_path: Path to the document
            category: Literature category

        Returns:
            Dictionary with indexing statistics
        """
        start_time = time.time()

        try:
            # Process document
            if file_path.endswith('.pdf'):
                chunks = self.document_processor.process_pdf(file_path, category)
            elif file_path.endswith('.md'):
                chunks = self.document_processor.process_markdown(file_path, category)
            else:
                return {
                    'success': False,
                    'error': 'Unsupported file format'
                }

            if not chunks:
                return {
                    'success': False,
                    'error': 'No chunks extracted'
                }

            # Generate embeddings
            chunk_texts = [chunk.text for chunk in chunks]
            embeddings = self.embedding_service.embed_texts(chunk_texts)

            # Add to vector store
            self.vector_store.add_chunks(chunks, embeddings)

            # Save
            self.vector_store.save("literature_index")

            elapsed_time = time.time() - start_time

            return {
                'success': True,
                'chunks_created': len(chunks),
                'time_elapsed': elapsed_time
            }

        except Exception as e:
            logger.error(f"Error indexing document {file_path}: {e}")
            return {
                'success': False,
                'error': str(e)
            }
