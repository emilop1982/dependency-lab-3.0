"""
Auto-index all PDFs with metadata extraction
"""
import asyncio
import httpx
from pathlib import Path
import re
from typing import Dict, Optional, List
import PyPDF2


def extract_pdf_metadata(pdf_path: Path) -> Dict:
    """Extract metadata from PDF file"""
    metadata = {
        "title": None,
        "authors": [],
        "year": None
    }

    try:
        with open(pdf_path, 'rb') as file:
            pdf_reader = PyPDF2.PdfReader(file)

            # Try to get metadata
            pdf_metadata = pdf_reader.metadata

            if pdf_metadata:
                # Extract title
                if pdf_metadata.get('/Title'):
                    title = str(pdf_metadata.get('/Title')).strip()
                    if len(title) > 10 and not title.startswith('Microsoft'):
                        metadata['title'] = title

                # Extract author
                if pdf_metadata.get('/Author'):
                    author = str(pdf_metadata.get('/Author')).strip()
                    if author and len(author) > 2:
                        # Split by common separators
                        authors = re.split(r'[;,&]|\band\b', author)
                        metadata['authors'] = [a.strip() for a in authors if a.strip()]

                # Extract creation date (try to get year)
                if pdf_metadata.get('/CreationDate'):
                    date_str = str(pdf_metadata.get('/CreationDate'))
                    year_match = re.search(r'(19|20)\d{2}', date_str)
                    if year_match:
                        metadata['year'] = int(year_match.group())

            # Try to extract from first page text
            if not metadata['title'] and len(pdf_reader.pages) > 0:
                first_page_text = pdf_reader.pages[0].extract_text()
                if first_page_text:
                    lines = [line.strip() for line in first_page_text.split('\n') if line.strip()]
                    # First non-empty line is often the title
                    if lines:
                        potential_title = lines[0]
                        # Check if it looks like a title (not too short, not all caps unless reasonable)
                        if 15 <= len(potential_title) <= 200:
                            metadata['title'] = potential_title

    except Exception as e:
        print(f"   ⚠️  Could not extract metadata: {str(e)[:50]}")

    return metadata


def clean_filename_to_title(filename: str) -> str:
    """Clean filename to create a readable title"""
    # Remove .pdf extension
    name = filename.replace('.pdf', '')

    # Remove common patterns
    name = re.sub(r'^\d+\.?\s*', '', name)  # Numbers at start
    name = re.sub(r'--.*--', ' ', name)  # Anna's Archive pattern
    name = re.sub(r'\([^)]*\)', '', name)  # Remove parentheses content
    name = re.sub(r'\[[^\]]*\]', '', name)  # Remove brackets content

    # Replace separators with spaces
    name = name.replace('_', ' ').replace('-', ' ')

    # Clean up spaces
    name = re.sub(r'\s+', ' ', name).strip()

    # Title case
    name = name.title()

    # Truncate if too long
    if len(name) > 120:
        name = name[:117] + '...'

    return name if name else "Untitled Document"


def extract_year_from_filename(filename: str) -> Optional[int]:
    """Try to extract year from filename"""
    # Look for 4-digit year (19xx or 20xx)
    matches = re.findall(r'\b(19\d{2}|20\d{2})\b', filename)
    if matches:
        return int(matches[0])
    return None


def extract_authors_from_filename(filename: str) -> List[str]:
    """Try to extract authors from filename patterns"""
    authors = []

    # Pattern: "Author1-Author2-2020-title.pdf"
    # Pattern: "author_et_al_2020.pdf"

    # Look for "et al" pattern
    et_al_match = re.search(r'^([^_-]+)[\s_-]+et[\s_-]+al', filename, re.IGNORECASE)
    if et_al_match:
        author = et_al_match.group(1).replace('_', ' ').replace('-', ' ').strip()
        if author:
            authors.append(author.title() + " et al.")
            return authors

    # Look for multiple names separated by dashes before year
    parts = re.split(r'[-_]', filename)
    potential_authors = []

    for part in parts[:3]:  # Only check first 3 parts
        part = part.strip()
        # Check if it looks like a name (starts with capital, no numbers)
        if part and part[0].isupper() and not any(c.isdigit() for c in part) and len(part) > 2:
            potential_authors.append(part.title())
        else:
            break

    if potential_authors:
        if len(potential_authors) == 1:
            authors.append(potential_authors[0])
        else:
            authors.append(", ".join(potential_authors))

    return authors


def create_paper_id(filepath: Path, title: str) -> str:
    """Create a unique paper ID"""
    category = filepath.parent.name

    # Use cleaned title for ID
    safe_title = re.sub(r'[^a-zA-Z0-9]', '_', title)
    safe_title = re.sub(r'_+', '_', safe_title)
    safe_title = safe_title[:40].strip('_')

    # Add hash of full path to ensure uniqueness
    path_hash = str(hash(str(filepath)))[-4:]

    return f"{category}_{safe_title}_{path_hash}".lower()


async def index_paper(
    pdf_path: str,
    paper_id: str,
    title: str,
    authors: List[str],
    year: int,
    category: str
):
    """Index a single paper"""
    async with httpx.AsyncClient() as client:
        try:
            # Build payload without None values
            payload = {
                "pdf_path": pdf_path,
                "paper_id": paper_id,
                "title": title,
                "authors": authors if authors else ["Unknown"],
                "year": year if year else 2024,
                "category": category,
                "publisher": "",  # Empty string instead of None
                "doi": "",
                "url": ""
            }

            response = await client.post(
                "http://localhost:8000/index/paper",
                json=payload,
                timeout=300.0
            )

            if response.status_code == 200:
                result = response.json()
                print(f"   ✅ Indexed: {result['chunks_indexed']} chunks")
                return result
            else:
                print(f"   ❌ Failed: {response.text[:100]}")
                return None
        except Exception as e:
            print(f"   ❌ Error: {str(e)[:100]}")
            return None


async def index_all_papers():
    """Index all PDFs with smart metadata extraction"""

    papers_dir = Path("papers")

    if not papers_dir.exists():
        print("❌ papers/ directory not found!")
        return

    # Find all PDFs
    pdf_files = sorted(list(papers_dir.glob("**/*.pdf")))

    if not pdf_files:
        print("❌ No PDF files found in papers/ directory")
        return

    print(f"📚 Found {len(pdf_files)} PDF files")
    print("=" * 80)

    indexed = 0
    failed = 0

    for i, pdf_file in enumerate(pdf_files, 1):
        category = pdf_file.parent.name

        print(f"\n[{i}/{len(pdf_files)}] 📄 {pdf_file.name}")
        print(f"   Category: {category}")

        # Extract metadata from PDF
        print("   🔍 Extracting metadata...")
        pdf_metadata = extract_pdf_metadata(pdf_file)

        # Determine title
        if pdf_metadata['title']:
            title = pdf_metadata['title']
            print(f"   📋 Title (from PDF): {title}")
        else:
            title = clean_filename_to_title(pdf_file.name)
            print(f"   📋 Title (from filename): {title}")

        # Determine authors
        if pdf_metadata['authors']:
            authors = pdf_metadata['authors']
            print(f"   👤 Authors (from PDF): {', '.join(authors)}")
        else:
            authors = extract_authors_from_filename(pdf_file.stem)
            if authors:
                print(f"   👤 Authors (from filename): {', '.join(authors)}")
            else:
                authors = ["Unknown"]
                print(f"   👤 Authors: Unknown")

        # Determine year
        if pdf_metadata['year']:
            year = pdf_metadata['year']
            print(f"   📅 Year (from PDF): {year}")
        else:
            year = extract_year_from_filename(pdf_file.stem)
            if year:
                print(f"   📅 Year (from filename): {year}")
            else:
                year = 2024
                print(f"   📅 Year: {year} (default)")

        # Create paper ID
        paper_id = create_paper_id(pdf_file, title)

        # Index the paper
        print("   ⏳ Indexing...")
        result = await index_paper(
            pdf_path=str(pdf_file),
            paper_id=paper_id,
            title=title,
            authors=authors,
            year=year,
            category=category
        )

        if result:
            indexed += 1
        else:
            failed += 1

    print("\n" + "=" * 80)
    print(f"✅ Successfully indexed: {indexed}/{len(pdf_files)}")
    print(f"❌ Failed: {failed}/{len(pdf_files)}")


async def test_search():
    """Test search after indexing"""
    print("\n" + "=" * 80)
    print("🧪 Testing search functionality...")

    async with httpx.AsyncClient() as client:
        response = await client.post(
            "http://localhost:8000/search",
            json={
                "query": "dependency theory and economic development",
                "top_k": 5
            }
        )

        if response.status_code == 200:
            results = response.json()
            print(f"\n🔍 Found {len(results)} results for 'dependency theory and economic development':")
            for i, result in enumerate(results, 1):
                print(f"\n{i}. {result['title']}")
                print(f"   Authors: {result['authors']}")
                print(f"   Year: {result['year']} | Page: {result['page']} | Similarity: {result['similarity']:.3f}")

        # Check stats
        stats_response = await client.get("http://localhost:8000/stats")
        if stats_response.status_code == 200:
            stats = stats_response.json()
            print(f"\n📊 Vector Store Statistics:")
            print(f"   Total chunks indexed: {stats['total_chunks']}")


if __name__ == "__main__":
    print("🚀 Starting automatic PDF indexing with metadata extraction...")
    print("=" * 80)

    asyncio.run(index_all_papers())
    asyncio.run(test_search())
