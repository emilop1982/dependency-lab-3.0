# RAG Literature Service

Semantic search service for academic literature supporting AI-generated dependency theory reports.

## Overview

This FastAPI service provides:
- **PDF & Markdown parsing** - Extracts text from 90+ academic papers
- **Semantic chunking** - Splits documents into meaningful segments
- **Vector embeddings** - Using sentence-transformers (local, no API key)
- **FAISS similarity search** - Fast retrieval of relevant literature
- **Integration with C# LiteratureRAGAgent** - Seamless connection to backend

## Quick Start

### 1. Install Dependencies

```bash
cd backend/RAG-Service
python3 -m venv venv
source venv/bin/activate  # On Windows: venv\Scripts\activate
pip install -r requirements.txt
```

### 2. Start the Service

```bash
python main.py
```

Service will start at `http://localhost:8000`

### 3. Index the Literature

```bash
# Open http://localhost:8000/docs in browser
# Use POST /index endpoint to index all PDFs
```

Or use curl:
```bash
curl -X POST http://localhost:8000/index
```

This will:
- Process 87 PDFs + 3 MD files (90 total documents)
- Extract ~4,500-5,000 chunks
- Generate embeddings using local model (no internet required)
- Create FAISS index (~500MB on disk)
- Takes ~5-10 minutes on first run

### 4. Test Search

```bash
curl -X POST http://localhost:8000/search \
  -H "Content-Type: application/json" \
  -d '{
    "query": "peripheral financialization dependency theory",
    "top_k": 5
  }'
```

## API Endpoints

### `GET /health`
Health check - used by C# LiteratureRAGAgent

Response:
```json
{
  "status": "healthy",
  "version": "1.0.0",
  "indexed_documents": 90,
  "indexed_chunks": 4532,
  "embedding_model": "all-MiniLM-L6-v2"
}
```

### `POST /search`
Semantic literature search

Request:
```json
{
  "query": "Marini super-exploitation theory",
  "top_k": 10,
  "filters": {
    "category": "dependency_theory_core"
  }
}
```

Response:
```json
[
  {
    "chunk_id": "marini1992_chunk_23",
    "paper_id": "marini1992",
    "title": "América Latina: Dependencia e Integração",
    "authors": "Ruy Mauro Marini",
    "year": 1992,
    "category": "dependency_theory_core",
    "page": 15,
    "text": "The theory of super-exploitation explains how peripheral capitalism...",
    "similarity": 0.87,
    "citation": "Marini, R. M. (1992). América Latina: Dependencia e Integração. p. 15."
  }
]
```

### `POST /index`
Index all documents from RAG directory

Request (optional):
```json
{
  "force_reindex": true,
  "categories": ["dependency_theory_core", "contemporary_dependency"]
}
```

### `GET /stats`
Get index statistics

## Architecture

```
RAG-Service/
├── main.py                     # FastAPI application
├── models.py                   # Pydantic models
├── document_processor.py       # PDF/MD parsing + chunking
├── embeddings_service.py       # Sentence-transformers embeddings
├── vector_store.py             # FAISS vector database
├── indexer.py                  # Document indexing pipeline
├── requirements.txt            # Python dependencies
├── .env                        # Configuration
└── indices/                    # FAISS index storage
    ├── literature_index.faiss
    └── literature_index_metadata.pkl
```

## Integration with C# Backend

The C# `LiteratureRAGAgent` calls this service:

```csharp
// In ReportController.cs
private readonly LiteratureRAGAgent _literatureRetriever;

// Agent searches literature
var task = new AgentTask("search_literature")
    .WithParameter("query", "Dos Santos dependency theory")
    .WithParameter("topK", 10);

var result = await _literatureRetriever.ExecuteAsync(task);
```

## Configuration

Edit `.env` to customize:

```env
# Use local embeddings (recommended - no API costs)
USE_LOCAL_EMBEDDINGS=true
LOCAL_EMBEDDING_MODEL=sentence-transformers/all-MiniLM-L6-v2

# Or use OpenAI (requires API key)
USE_LOCAL_EMBEDDINGS=false
OPENAI_API_KEY=your_key_here
EMBEDDING_MODEL=text-embedding-3-small

# Paths
RAG_DATA_PATH=../../data/rag/theoretical
INDEX_PATH=./indices

# Chunking
CHUNK_SIZE=500          # ~100-150 words per chunk
CHUNK_OVERLAP=50        # Overlap to preserve context
```

## Literature Categories

The service indexes 11 categories:

1. **dependency_theory_core** (9 PDFs) - Dos Santos, Marini, Amin, Baran
2. **structural_dependency** (2 MD) - López SDI methodology
3. **contemporary_dependency** (15 PDFs) - Kvangraven, modern theory
4. **financialization** (5 PDFs) - Peripheral financialization
5. **world_systems_theory** (5 PDFs) - Gunder Frank, Wallerstein
6. **developmental_state** (7 PDFs) - Wade, Chibber
7. **geopolitics** (8 PDFs) - Hegemony, world order
8. **samir_amin** (4 PDFs) - Delinking theory
9. **global_value_chains** (4 PDFs) - GVC analysis
10. **imperialism** (4 PDFs + 1 MD) - Imperialism theory
11. **regional_studies** (27 PDFs) - Vietnam, Latin America

## Troubleshooting

### Error: "No module named 'sentence_transformers'"
```bash
pip install sentence-transformers
```

### Error: "FAISS index not found"
Run `POST /index` to create the index first.

### Slow indexing
- Normal on first run (~5-10 minutes for 90 documents)
- Index is saved to disk, subsequent starts are instant

### Out of memory
Reduce `CHUNK_SIZE` or process categories individually:
```json
{
  "categories": ["dependency_theory_core"]
}
```

## Performance

- **Indexing time:** 5-10 minutes (first time only)
- **Search latency:** <100ms for 10 results
- **Index size:** ~500MB on disk
- **Memory usage:** ~2GB during indexing, ~500MB at runtime

## Development

Interactive API docs: http://localhost:8000/docs

Run tests:
```bash
pytest tests/
```

## Next Steps

1. ✅ Service is ready to use
2. Start service: `python main.py`
3. Index literature: `POST /index`
4. Integrate with AI Reports frontend
5. Test search quality with sample queries

## Support

See main project documentation: `/docs/DependencyLab3_Master_Document.md`
