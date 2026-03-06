"""
Literature RAG Service - FastAPI microservice for semantic search of academic papers
"""
from fastapi import FastAPI, HTTPException
from fastapi.middleware.cors import CORSMiddleware
from pydantic import BaseModel
from typing import List, Optional, Dict
import logging
from pathlib import Path

from vector_store import LiteratureVectorStore
from indexer import PaperIndexer, create_paper_metadata

# Setup logging
logging.basicConfig(
    level=logging.INFO,
    format='%(asctime)s - %(name)s - %(levelname)s - %(message)s'
)
logger = logging.getLogger(__name__)

# Initialize FastAPI app
app = FastAPI(
    title="Literature RAG Service",
    description="Semantic search service for academic papers using RAG",
    version="1.0.0"
)

# Add CORS middleware
app.add_middleware(
    CORSMiddleware,
    allow_origins=["*"],
    allow_credentials=True,
    allow_methods=["*"],
    allow_headers=["*"],
)

# Initialize vector store and indexer
vector_store = LiteratureVectorStore(persist_directory="./chroma_db")
indexer = PaperIndexer(chunk_size=1000, chunk_overlap=200)


# ===== Request/Response Models =====

class SearchRequest(BaseModel):
    query: str
    top_k: int = 5
    filters: Optional[Dict] = None


class SearchResult(BaseModel):
    chunk_id: str
    paper_id: str
    title: str
    authors: str
    year: int
    category: str
    page: int
    text: str
    similarity: float
    citation: Optional[str] = None


class IndexPaperRequest(BaseModel):
    pdf_path: str
    paper_id: str
    title: str
    authors: List[str]
    year: int
    category: str
    publisher: Optional[str] = None
    doi: Optional[str] = None
    url: Optional[str] = None


class HealthResponse(BaseModel):
    status: str
    papers_indexed: int
    total_chunks: int
    embedding_model: str


class StatsResponse(BaseModel):
    total_chunks: int
    collection_name: str
    embedding_model: str
    embedding_dimensions: int


# ===== Endpoints =====

@app.get("/", response_model=HealthResponse)
async def root():
    """Root endpoint - health check"""
    stats = vector_store.get_stats()
    return HealthResponse(
        status="healthy",
        papers_indexed=0,  # TODO: track unique papers
        total_chunks=stats["total_chunks"],
        embedding_model=stats["embedding_model"]
    )


@app.get("/health", response_model=HealthResponse)
async def health():
    """Health check endpoint"""
    stats = vector_store.get_stats()
    return HealthResponse(
        status="healthy",
        papers_indexed=0,
        total_chunks=stats["total_chunks"],
        embedding_model=stats["embedding_model"]
    )


@app.get("/stats", response_model=StatsResponse)
async def get_stats():
    """Get vector store statistics"""
    return StatsResponse(**vector_store.get_stats())


@app.post("/search", response_model=List[SearchResult])
async def search_literature(request: SearchRequest):
    """
    Search for relevant paper chunks using semantic similarity

    Args:
        request: Search parameters (query, top_k, filters)

    Returns:
        List of relevant chunks with metadata
    """
    try:
        logger.info(f"Search request: '{request.query}' (top_k={request.top_k})")

        results = vector_store.search(
            query=request.query,
            top_k=request.top_k,
            filters=request.filters
        )

        # Format results for response
        formatted_results = []
        for result in results:
            metadata = result["metadata"]

            # Create APA citation
            authors = metadata.get("authors", "Unknown")
            year = metadata.get("year", "n.d.")
            title = metadata.get("title", "Untitled")
            citation = f"{authors} ({year}). {title}."

            formatted_results.append(SearchResult(
                chunk_id=result["chunk_id"],
                paper_id=metadata.get("paper_id", "unknown"),
                title=title,
                authors=authors,
                year=int(year) if str(year).isdigit() else 0,
                category=metadata.get("category", "unknown"),
                page=int(metadata.get("page", 0)),
                text=result["text"],
                similarity=float(result["similarity"]),
                citation=citation
            ))

        logger.info(f"Returning {len(formatted_results)} results")
        return formatted_results

    except Exception as e:
        logger.error(f"Search error: {e}")
        raise HTTPException(status_code=500, detail=str(e))


@app.post("/index/paper")
async def index_paper(request: IndexPaperRequest):
    """
    Index a new PDF paper into the vector store

    Args:
        request: Paper metadata and file path

    Returns:
        Status and number of chunks indexed
    """
    try:
        logger.info(f"Indexing paper: {request.title} ({request.pdf_path})")

        # Check if PDF exists
        pdf_path = Path(request.pdf_path)
        if not pdf_path.exists():
            raise HTTPException(
                status_code=404,
                detail=f"PDF file not found: {request.pdf_path}"
            )

        # Build additional metadata, filtering out None and empty values
        additional_metadata = {}
        if request.publisher and request.publisher.strip():
            additional_metadata["publisher"] = request.publisher
        if request.doi and request.doi.strip():
            additional_metadata["doi"] = request.doi
        if request.url and request.url.strip():
            additional_metadata["url"] = request.url

        # Index the PDF
        chunks = indexer.index_pdf(
            pdf_path=request.pdf_path,
            paper_id=request.paper_id,
            title=request.title,
            authors=request.authors,
            year=request.year,
            category=request.category,
            additional_metadata=additional_metadata if additional_metadata else None
        )

        if not chunks:
            raise HTTPException(
                status_code=500,
                detail="No text could be extracted from PDF"
            )

        # Add chunks to vector store in batch
        chunk_ids = [c["chunk_id"] for c in chunks]
        texts = [c["text"] for c in chunks]
        metadatas = [c["metadata"] for c in chunks]

        vector_store.add_paper_chunks_batch(chunk_ids, texts, metadatas)

        logger.info(f"Successfully indexed {len(chunks)} chunks for {request.paper_id}")

        return {
            "status": "success",
            "paper_id": request.paper_id,
            "chunks_indexed": len(chunks),
            "message": f"Indexed {request.title} with {len(chunks)} chunks"
        }

    except HTTPException:
        raise
    except Exception as e:
        logger.error(f"Indexing error: {e}")
        raise HTTPException(status_code=500, detail=str(e))


@app.delete("/paper/{paper_id}")
async def delete_paper(paper_id: str):
    """Delete all chunks for a specific paper"""
    try:
        count = vector_store.delete_paper(paper_id)

        if count == 0:
            raise HTTPException(
                status_code=404,
                detail=f"Paper {paper_id} not found"
            )

        return {
            "status": "success",
            "paper_id": paper_id,
            "chunks_deleted": count
        }

    except HTTPException:
        raise
    except Exception as e:
        logger.error(f"Delete error: {e}")
        raise HTTPException(status_code=500, detail=str(e))


@app.get("/list")
async def list_papers():
    """
    List all indexed papers with their metadata

    Returns:
        List of papers with summary information (unique papers, not chunks)
    """
    try:
        logger.info("Listing all indexed papers")

        # Get all documents with metadata from vector store
        papers_dict = vector_store.list_papers()

        # Convert to list of paper summaries
        papers = []
        for paper_id, metadata in papers_dict.items():
            paper = {
                "paper_id": paper_id,
                "title": metadata.get("title", "Untitled"),
                "authors": metadata.get("authors", "Unknown"),
                "year": int(metadata.get("year", 0)) if str(metadata.get("year", "0")).isdigit() else 0,
                "category": metadata.get("category", "unknown"),
                "chunk_count": metadata.get("chunk_count", 0),
                "publisher": metadata.get("publisher"),
                "doi": metadata.get("doi"),
                "url": metadata.get("url"),
                "citation": f"{metadata.get('authors', 'Unknown')} ({metadata.get('year', 'n.d.')}). {metadata.get('title', 'Untitled')}.",
                "indexed_at": metadata.get("indexed_at", "")
            }
            papers.append(paper)

        # Sort by year descending, then by title
        papers.sort(key=lambda x: (-x["year"], x["title"]))

        logger.info(f"Returning {len(papers)} indexed papers")

        return {
            "papers": papers,
            "total_papers": len(papers),
            "total_chunks": sum(p["chunk_count"] for p in papers)
        }

    except Exception as e:
        logger.error(f"List papers error: {e}")
        raise HTTPException(status_code=500, detail=str(e))


# ===== Startup/Shutdown Events =====

@app.on_event("startup")
async def startup_event():
    """Run on application startup"""
    logger.info("=" * 60)
    logger.info("Literature RAG Service Starting...")
    logger.info("=" * 60)
    stats = vector_store.get_stats()
    logger.info(f"Vector store initialized: {stats['total_chunks']} chunks")
    logger.info(f"Embedding model: {stats['embedding_model']}")
    logger.info("Service ready to accept requests")
    logger.info("=" * 60)


@app.on_event("shutdown")
async def shutdown_event():
    """Run on application shutdown"""
    logger.info("Literature RAG Service shutting down...")


# ===== Main =====

if __name__ == "__main__":
    import uvicorn

    uvicorn.run(
        "main:app",
        host="0.0.0.0",
        port=8000,
        reload=True,  # Auto-reload on code changes
        log_level="info"
    )
