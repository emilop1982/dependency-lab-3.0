"""
RAG Literature Service - FastAPI Application
Semantic search over academic literature for AI Reports
"""
import os
import logging
from typing import List
from contextlib import asynccontextmanager
from fastapi import FastAPI, HTTPException
from fastapi.middleware.cors import CORSMiddleware
from dotenv import load_dotenv

from models import (
    SearchRequest,
    SearchResponse,
    HealthResponse,
    IndexRequest,
    IndexResponse,
    LiteratureSearchResult
)
from embeddings_service import EmbeddingsService
from vector_store import FAISSVectorStore
from indexer import LiteratureIndexer

# Load environment variables
load_dotenv()

# Configure logging
logging.basicConfig(
    level=logging.INFO,
    format='%(asctime)s - %(name)s - %(levelname)s - %(message)s'
)
logger = logging.getLogger(__name__)

# Global variables for services
embedding_service = None
vector_store = None
indexer = None


@asynccontextmanager
async def lifespan(app: FastAPI):
    """Startup and shutdown events"""
    global embedding_service, vector_store, indexer

    logger.info("="*60)
    logger.info("Starting RAG Literature Service")
    logger.info("="*60)

    # Configuration
    use_local_embeddings = os.getenv('USE_LOCAL_EMBEDDINGS', 'true').lower() == 'true'
    embedding_model = os.getenv('LOCAL_EMBEDDING_MODEL', 'sentence-transformers/all-MiniLM-L6-v2')
    rag_data_path = os.getenv('RAG_DATA_PATH', '../../data/rag/theoretical')
    index_path = os.getenv('INDEX_PATH', './indices')

    # Initialize embedding service
    logger.info(f"Initializing embeddings service (local={use_local_embeddings})")
    embedding_service = EmbeddingsService(
        model_name=embedding_model,
        use_local=use_local_embeddings
    )

    # Initialize vector store
    logger.info("Initializing vector store")
    vector_store = FAISSVectorStore(
        embedding_dim=embedding_service.get_embedding_dim(),
        index_path=index_path,
        index_type="IndexFlatL2"
    )

    # Try to load existing index
    logger.info("Attempting to load existing index")
    loaded = vector_store.load("literature_index")

    if loaded:
        stats = vector_store.get_stats()
        logger.info(f"✓ Loaded index with {stats['total_chunks']} chunks from {stats['total_papers']} papers")
    else:
        logger.warning("⚠ No existing index found. Run POST /index to create one.")

    # Initialize indexer
    logger.info("Initializing indexer")
    indexer = LiteratureIndexer(
        rag_data_path=rag_data_path,
        embedding_service=embedding_service,
        vector_store=vector_store,
        chunk_size=int(os.getenv('CHUNK_SIZE', 500)),
        chunk_overlap=int(os.getenv('CHUNK_OVERLAP', 50))
    )

    logger.info("="*60)
    logger.info("✓ RAG Literature Service ready")
    logger.info("="*60)

    yield

    # Shutdown
    logger.info("Shutting down RAG Literature Service")


# Create FastAPI app
app = FastAPI(
    title="RAG Literature Service",
    description="Semantic search over academic literature for AI-generated dependency theory reports",
    version="1.0.0",
    lifespan=lifespan
)

# CORS middleware
app.add_middleware(
    CORSMiddleware,
    allow_origins=["*"],
    allow_credentials=True,
    allow_methods=["*"],
    allow_headers=["*"],
)


@app.get("/", tags=["Root"])
async def root():
    """Root endpoint"""
    return {
        "service": "RAG Literature Service",
        "version": "1.0.0",
        "status": "running",
        "endpoints": {
            "health": "/health",
            "search": "/search",
            "index": "/index",
            "stats": "/stats",
            "list": "/list"
        }
    }


@app.get("/health", response_model=HealthResponse, tags=["Health"])
async def health_check():
    """Health check endpoint - required by LiteratureRAGAgent"""
    if vector_store is None:
        raise HTTPException(status_code=503, detail="Service not initialized")

    stats = vector_store.get_stats()

    return HealthResponse(
        status="healthy",
        version="1.0.0",
        indexed_documents=stats['total_papers'],
        indexed_chunks=stats['total_chunks'],
        embedding_model=embedding_service.model_name
    )


@app.post("/search", response_model=List[LiteratureSearchResult], tags=["Search"])
async def search_literature(request: SearchRequest):
    """
    Semantic search over academic literature

    This endpoint is called by the C# LiteratureRAGAgent
    """
    if vector_store is None or embedding_service is None:
        raise HTTPException(status_code=503, detail="Service not initialized")

    if vector_store.index.ntotal == 0:
        raise HTTPException(
            status_code=404,
            detail="No documents indexed. Please run POST /index first."
        )

    try:
        logger.info(f"Search query: '{request.query}' (top_k={request.top_k})")

        # Generate query embedding
        query_embedding = embedding_service.embed_query(request.query)

        # Search vector store
        results = vector_store.search(
            query_embedding=query_embedding,
            top_k=request.top_k,
            filters=request.filters
        )

        # Convert to response format
        search_results = []
        for chunk, similarity in results:
            # Generate citation
            citation = f"{chunk.authors} ({chunk.year}). {chunk.title}. p. {chunk.page}."

            search_results.append(
                LiteratureSearchResult(
                    chunk_id=chunk.chunk_id,
                    paper_id=chunk.paper_id,
                    title=chunk.title,
                    authors=chunk.authors,
                    year=chunk.year,
                    category=chunk.category,
                    page=chunk.page,
                    text=chunk.text,
                    similarity=similarity,
                    citation=citation
                )
            )

        logger.info(f"Returning {len(search_results)} results")
        return search_results

    except Exception as e:
        logger.error(f"Error during search: {e}")
        raise HTTPException(status_code=500, detail=f"Search failed: {str(e)}")


@app.post("/index", response_model=IndexResponse, tags=["Indexing"])
async def index_documents(request: IndexRequest = None):
    """
    Index all documents from the RAG literature directory

    This creates the vector database from PDFs and Markdown files
    """
    if indexer is None:
        raise HTTPException(status_code=503, detail="Service not initialized")

    try:
        logger.info("Starting indexing process")

        stats = indexer.index_all(
            force_reindex=request.force_reindex if request else False,
            specific_categories=request.categories if request else None
        )

        return IndexResponse(
            success=stats['success'],
            message="Indexing completed successfully" if stats['success'] else "Indexing completed with errors",
            documents_processed=stats['documents_processed'],
            chunks_created=stats['chunks_created'],
            time_elapsed=stats['time_elapsed']
        )

    except Exception as e:
        logger.error(f"Error during indexing: {e}")
        raise HTTPException(status_code=500, detail=f"Indexing failed: {str(e)}")


@app.get("/stats", tags=["Stats"])
async def get_stats():
    """Get index statistics"""
    if vector_store is None:
        raise HTTPException(status_code=503, detail="Service not initialized")

    stats = vector_store.get_stats()

    return {
        "total_chunks": stats['total_chunks'],
        "total_papers": stats['total_papers'],
        "categories": stats['categories'],
        "embedding_dim": stats['embedding_dim'],
        "index_type": stats['index_type']
    }


@app.get("/list", tags=["Papers"])
async def list_papers():
    """
    List all indexed papers with metadata

    This endpoint is called by the C# ReportController to display available literature
    """
    if vector_store is None:
        raise HTTPException(status_code=503, detail="Service not initialized")

    if vector_store.index.ntotal == 0:
        return {
            "papers": [],
            "total_papers": 0,
            "total_chunks": 0
        }

    try:
        papers = vector_store.list_papers()
        stats = vector_store.get_stats()

        return {
            "papers": papers,
            "total_papers": stats['total_papers'],
            "total_chunks": stats['total_chunks']
        }

    except Exception as e:
        logger.error(f"Error listing papers: {e}")
        raise HTTPException(status_code=500, detail=f"Failed to list papers: {str(e)}")


if __name__ == "__main__":
    import uvicorn

    host = os.getenv('SERVICE_HOST', '0.0.0.0')
    port = int(os.getenv('SERVICE_PORT', 8000))

    logger.info(f"Starting server at {host}:{port}")

    uvicorn.run(
        "main:app",
        host=host,
        port=port,
        reload=True,
        log_level="info"
    )
