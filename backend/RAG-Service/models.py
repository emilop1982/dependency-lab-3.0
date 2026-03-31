"""
Pydantic models for RAG Literature Service
"""
from pydantic import BaseModel, Field
from typing import Optional, List, Dict, Any
from enum import Enum


class Category(str, Enum):
    """Literature categories aligned with organized folders"""
    DEPENDENCY_CORE = "dependency_theory_core"
    STRUCTURAL = "structural_dependency"
    CONTEMPORARY = "contemporary_dependency"
    FINANCIALIZATION = "financialization"
    WORLD_SYSTEMS = "world_systems_theory"
    DEVELOPMENTAL_STATE = "developmental_state"
    GVC = "global_value_chains"
    IMPERIALISM = "imperialism"
    GEOPOLITICS = "geopolitics"
    SAMIR_AMIN = "samir_amin"
    REGIONAL = "regional_studies"


class SearchRequest(BaseModel):
    """Request model for literature search"""
    query: str = Field(..., description="Search query for semantic retrieval")
    top_k: int = Field(10, ge=1, le=50, description="Number of results to return")
    filters: Optional[Dict[str, Any]] = Field(None, description="Optional filters (category, year, etc.)")

    class Config:
        json_schema_extra = {
            "example": {
                "query": "peripheral financialization and dependency theory",
                "top_k": 10,
                "filters": {"category": "financialization"}
            }
        }


class LiteratureSearchResult(BaseModel):
    """Individual search result from RAG system"""
    chunk_id: str = Field(..., description="Unique identifier for this chunk")
    paper_id: str = Field(..., description="Unique identifier for the source paper")
    title: str = Field(..., description="Paper title")
    authors: str = Field(..., description="Paper authors")
    year: int = Field(..., description="Publication year")
    category: str = Field(..., description="Literature category")
    page: int = Field(..., description="Page number in source")
    text: str = Field(..., description="Chunk text content")
    similarity: float = Field(..., ge=0, le=1, description="Cosine similarity score")
    citation: Optional[str] = Field(None, description="Formatted citation")

    class Config:
        json_schema_extra = {
            "example": {
                "chunk_id": "dosantos1970_chunk_12",
                "paper_id": "dosantos1970",
                "title": "The Structure of Dependence",
                "authors": "Theotonio Dos Santos",
                "year": 1970,
                "category": "dependency_theory_core",
                "page": 5,
                "text": "Dependence is a conditioning situation in which the economies of one group of countries are conditioned by the development and expansion of others...",
                "similarity": 0.87,
                "citation": "Dos Santos, T. (1970). The Structure of Dependence. American Economic Review, 60(2), 231-236."
            }
        }


class SearchResponse(BaseModel):
    """Response model for literature search"""
    results: List[LiteratureSearchResult] = Field(..., description="List of search results")
    query: str = Field(..., description="Original query")
    count: int = Field(..., description="Number of results returned")
    total_indexed: int = Field(..., description="Total documents indexed")

    class Config:
        json_schema_extra = {
            "example": {
                "results": [],
                "query": "peripheral financialization",
                "count": 10,
                "total_indexed": 90
            }
        }


class HealthResponse(BaseModel):
    """Health check response"""
    status: str = Field(..., description="Service status")
    version: str = Field(..., description="Service version")
    indexed_documents: int = Field(..., description="Number of indexed documents")
    indexed_chunks: int = Field(..., description="Number of indexed chunks")
    embedding_model: str = Field(..., description="Embedding model being used")

    class Config:
        json_schema_extra = {
            "example": {
                "status": "healthy",
                "version": "1.0.0",
                "indexed_documents": 90,
                "indexed_chunks": 4532,
                "embedding_model": "all-MiniLM-L6-v2"
            }
        }


class IndexRequest(BaseModel):
    """Request to index documents"""
    force_reindex: bool = Field(False, description="Force reindexing even if index exists")
    categories: Optional[List[str]] = Field(None, description="Specific categories to index")


class IndexResponse(BaseModel):
    """Response from indexing operation"""
    success: bool
    message: str
    documents_processed: int
    chunks_created: int
    time_elapsed: float
