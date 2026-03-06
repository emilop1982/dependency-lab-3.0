"""
Example script to index academic papers into the vector store

Run this after placing PDFs in the papers/ directories
"""
import asyncio
import httpx
from pathlib import Path


async def index_paper(
    pdf_path: str,
    paper_id: str,
    title: str,
    authors: list,
    year: int,
    category: str,
    publisher: str = None,
    doi: str = None,
    url: str = None
):
    """Index a single paper"""
    async with httpx.AsyncClient() as client:
        response = await client.post(
            "http://localhost:8000/index/paper",
            json={
                "pdf_path": pdf_path,
                "paper_id": paper_id,
                "title": title,
                "authors": authors,
                "year": year,
                "category": category,
                "publisher": publisher,
                "doi": doi,
                "url": url
            },
            timeout=300.0  # 5 minutes timeout for large PDFs
        )

        if response.status_code == 200:
            result = response.json()
            print(f"✅ Indexed {paper_id}: {result['chunks_indexed']} chunks")
            return result
        else:
            print(f"❌ Failed to index {paper_id}: {response.text}")
            return None


async def index_all_papers():
    """Index all papers in the corpus"""

    # =================================================================
    # DEPENDENCY THEORY PAPERS
    # =================================================================

    papers = [
        # Prebisch 1950
        {
            "pdf_path": "papers/dependency_theory/prebisch_1950.pdf",
            "paper_id": "prebisch_1950",
            "title": "The Economic Development of Latin America and Its Principal Problems",
            "authors": ["Raúl Prebisch"],
            "year": 1950,
            "category": "dependency_theory",
            "publisher": "United Nations",
            "url": "https://repositorio.cepal.org/handle/11362/9862"
        },

        # Cardoso & Faletto 1979
        {
            "pdf_path": "papers/dependency_theory/cardoso_faletto_1979.pdf",
            "paper_id": "cardoso_faletto_1979",
            "title": "Dependency and Development in Latin America",
            "authors": ["Fernando Henrique Cardoso", "Enzo Faletto"],
            "year": 1979,
            "category": "dependency_theory",
            "publisher": "University of California Press"
        },

        # Frank 1967
        {
            "pdf_path": "papers/dependency_theory/frank_1967.pdf",
            "paper_id": "frank_1967",
            "title": "Capitalism and Underdevelopment in Latin America",
            "authors": ["Andre Gunder Frank"],
            "year": 1967,
            "category": "dependency_theory",
            "publisher": "Monthly Review Press"
        },

        # =================================================================
        # NETWORK ANALYSIS PAPERS
        # =================================================================

        # Barabási 2016
        {
            "pdf_path": "papers/network_analysis/barabasi_2016.pdf",
            "paper_id": "barabasi_2016",
            "title": "Network Science",
            "authors": ["Albert-László Barabási"],
            "year": 2016,
            "category": "network_analysis",
            "publisher": "Cambridge University Press",
            "url": "http://networksciencebook.com/"
        },

        # Fagiolo 2007
        {
            "pdf_path": "papers/network_analysis/fagiolo_2007.pdf",
            "paper_id": "fagiolo_2007",
            "title": "The International-Trade Network: Gravity Equations and Topological Properties",
            "authors": ["Giorgio Fagiolo"],
            "year": 2007,
            "category": "network_analysis",
            "doi": "10.1016/j.jedc.2007.01.032"
        },

        # =================================================================
        # TRADE ECONOMICS PAPERS
        # =================================================================

        # Baldwin 2016
        {
            "pdf_path": "papers/trade_economics/baldwin_2016.pdf",
            "paper_id": "baldwin_2016",
            "title": "The Great Convergence: Information Technology and the New Globalization",
            "authors": ["Richard Baldwin"],
            "year": 2016,
            "category": "trade_economics",
            "publisher": "Harvard University Press"
        },

        # Melitz 2003
        {
            "pdf_path": "papers/trade_economics/melitz_2003.pdf",
            "paper_id": "melitz_2003",
            "title": "The Impact of Trade on Intra-Industry Reallocations and Aggregate Industry Productivity",
            "authors": ["Marc J. Melitz"],
            "year": 2003,
            "category": "trade_economics",
            "doi": "10.1111/1468-0262.00467"
        },

        # =================================================================
        # EMPIRICAL METHODS PAPERS
        # =================================================================

        # Head & Mayer 2014
        {
            "pdf_path": "papers/empirical_methods/head_mayer_2014.pdf",
            "paper_id": "head_mayer_2014",
            "title": "Gravity Equations: Workhorse, Toolkit, and Cookbook",
            "authors": ["Keith Head", "Thierry Mayer"],
            "year": 2014,
            "category": "empirical_methods",
            "doi": "10.1016/B978-0-444-54314-1.00003-3"
        },

        # Silva & Tenreyro 2006
        {
            "pdf_path": "papers/empirical_methods/silva_tenreyro_2006.pdf",
            "paper_id": "silva_tenreyro_2006",
            "title": "The Log of Gravity",
            "authors": ["J. M. C. Santos Silva", "Silvana Tenreyro"],
            "year": 2006,
            "category": "empirical_methods",
            "doi": "10.1162/rest.88.4.641"
        },
    ]

    # Index each paper
    print(f"Starting indexing of {len(papers)} papers...")
    print("=" * 60)

    for paper in papers:
        # Check if PDF exists
        if not Path(paper["pdf_path"]).exists():
            print(f"⚠️  Skipping {paper['paper_id']}: PDF not found at {paper['pdf_path']}")
            continue

        await index_paper(**paper)

    print("=" * 60)
    print(f"Indexing complete!")


async def search_example(query: str, top_k: int = 5):
    """Example search query"""
    async with httpx.AsyncClient() as client:
        response = await client.post(
            "http://localhost:8000/search",
            json={
                "query": query,
                "top_k": top_k
            }
        )

        if response.status_code == 200:
            results = response.json()
            print(f"\n🔍 Search results for: '{query}'")
            print("=" * 60)
            for i, result in enumerate(results, 1):
                print(f"\n{i}. {result['citation']}")
                print(f"   Page {result['page']} | Similarity: {result['similarity']:.3f}")
                print(f"   {result['text'][:200]}...")
            print("=" * 60)
            return results
        else:
            print(f"❌ Search failed: {response.text}")
            return None


if __name__ == "__main__":
    import sys

    if len(sys.argv) > 1 and sys.argv[1] == "search":
        # Run a search
        query = " ".join(sys.argv[2:]) if len(sys.argv) > 2 else "dependency theory and trade"
        asyncio.run(search_example(query))
    else:
        # Index papers
        asyncio.run(index_all_papers())
