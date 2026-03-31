"""
============================================================================
RISE Data Ingester - Expanded to 140 Countries
============================================================================
Purpose: Scrape World Bank RISE (Regulatory Indicators for Sustainable Energy)
Source:  https://rise.esmap.org
Date:    2026-03-30
Coverage: 140+ countries (expanded from 15 MVP)
Pillars:  Electricity Access, Clean Cooking, Renewable Energy, Energy Efficiency
============================================================================
"""

import asyncio
from playwright.async_api import async_playwright
from pathlib import Path
from loguru import logger
from typing import List, Dict, Optional
from datetime import datetime, timezone
import json
import re

# Complete country name mappings for RISE URLs (140+ countries)
COUNTRY_NAMES_RISE = {
    # South Asia (7)
    'AFG': 'afghanistan',
    'BGD': 'bangladesh',
    'IND': 'india',
    'MDV': 'maldives',
    'NPL': 'nepal',
    'PAK': 'pakistan',
    'LKA': 'sri-lanka',

    # Europe & Central Asia (23)
    'ALB': 'albania',
    'ARM': 'armenia',
    'AZE': 'azerbaijan',
    'BLR': 'belarus',
    'BIH': 'bosnia-and-herzegovina',
    'BGR': 'bulgaria',
    'HRV': 'croatia',
    'GEO': 'georgia',
    'KAZ': 'kazakhstan',
    'XKX': 'kosovo',
    'KGZ': 'kyrgyz-republic',
    'MDA': 'moldova',
    'MNE': 'montenegro',
    'MKD': 'north-macedonia',
    'ROU': 'romania',
    'RUS': 'russian-federation',
    'SRB': 'serbia',
    'SVK': 'slovak-republic',
    'TJK': 'tajikistan',
    'TUR': 'turkey',
    'TKM': 'turkmenistan',
    'UKR': 'ukraine',
    'UZB': 'uzbekistan',

    # Middle East & North Africa (15)
    'DZA': 'algeria',
    'BHR': 'bahrain',
    'EGY': 'egypt-arab-rep',
    'IRN': 'iran-islamic-rep',
    'JOR': 'jordan',
    'KWT': 'kuwait',
    'LBN': 'lebanon',
    'MAR': 'morocco',
    'OMN': 'oman',
    'QAT': 'qatar',
    'SAU': 'saudi-arabia',
    'TUN': 'tunisia',
    'ARE': 'united-arab-emirates',
    'PSE': 'west-bank-and-gaza',
    'YEM': 'yemen-rep',

    # Sub-Saharan Africa (35)
    'AGO': 'angola',
    'BEN': 'benin',
    'BFA': 'burkina-faso',
    'BDI': 'burundi',
    'CMR': 'cameroon',
    'CAF': 'central-african-republic',
    'TCD': 'chad',
    'COD': 'congo-dem-rep',
    'COG': 'congo-rep',
    'CIV': 'cote-divoire',
    'ERI': 'eritrea',
    'ETH': 'ethiopia',
    'GHA': 'ghana',
    'GIN': 'guinea',
    'KEN': 'kenya',
    'LBR': 'liberia',
    'MDG': 'madagascar',
    'MWI': 'malawi',
    'MLI': 'mali',
    'MRT': 'mauritania',
    'MOZ': 'mozambique',
    'NER': 'niger',
    'NGA': 'nigeria',
    'RWA': 'rwanda',
    'SEN': 'senegal',
    'SLE': 'sierra-leone',
    'SOM': 'somalia',
    'ZAF': 'south-africa',
    'SSD': 'south-sudan',
    'SDN': 'sudan',
    'TZA': 'tanzania',
    'TGO': 'togo',
    'UGA': 'uganda',
    'ZMB': 'zambia',
    'ZWE': 'zimbabwe',

    # East Asia & Pacific (13)
    'KHM': 'cambodia',
    'CHN': 'china',
    'IDN': 'indonesia',
    'LAO': 'lao-pdr',
    'MYS': 'malaysia',
    'MNG': 'mongolia',
    'MMR': 'myanmar',
    'PNG': 'papua-new-guinea',
    'PHL': 'philippines',
    'SGP': 'singapore',
    'SLB': 'solomon-islands',
    'THA': 'thailand',
    'VNM': 'vietnam',

    # Latin America & Caribbean (20)
    'ARG': 'argentina',
    'BOL': 'bolivia',
    'BRA': 'brazil',
    'CHL': 'chile',
    'COL': 'colombia',
    'CRI': 'costa-rica',
    'DOM': 'dominican-republic',
    'ECU': 'ecuador',
    'SLV': 'el-salvador',
    'GTM': 'guatemala',
    'HTI': 'haiti',
    'HND': 'honduras',
    'JAM': 'jamaica',
    'MEX': 'mexico',
    'NIC': 'nicaragua',
    'PAN': 'panama',
    'PRY': 'paraguay',
    'PER': 'peru',
    'URY': 'uruguay',
    'VEN': 'venezuela-rb',

    # OECD High Income (27)
    'AUS': 'australia',
    'AUT': 'austria',
    'BEL': 'belgium',
    'CAN': 'canada',
    'CZE': 'czech-republic',
    'DNK': 'denmark',
    'FIN': 'finland',
    'FRA': 'france',
    'DEU': 'germany',
    'GRC': 'greece',
    'HUN': 'hungary',
    'IRL': 'ireland',
    'ISR': 'israel',
    'ITA': 'italy',
    'JPN': 'japan',
    'KOR': 'korea-rep',
    'NLD': 'netherlands',
    'NZL': 'new-zealand',
    'NOR': 'norway',
    'POL': 'poland',
    'PRT': 'portugal',
    'ESP': 'spain',
    'SWE': 'sweden',
    'CHE': 'switzerland',
    'GBR': 'united-kingdom',
    'USA': 'united-states',
}

# All 140+ countries
ALL_COUNTRIES_ISO3 = list(COUNTRY_NAMES_RISE.keys())

# Original 15 MVP countries
MVP_COUNTRIES_ISO3 = ['BOL', 'BRA', 'KEN', 'IND', 'CHN', 'NGA', 'SEN', 'GHA', 'ZAF',
                       'ETH', 'COL', 'IDN', 'BGD', 'VNM', 'MAR']


class RISEIngester:
    """Scrape RISE indicators for all 140+ countries."""

    def __init__(self, output_dir: Path = Path("./backend/pipeline/legal/data/legal/raw"),
                 rate_limit_delay: float = 5.0):
        self.output_dir = Path(output_dir)
        self.output_dir.mkdir(parents=True, exist_ok=True)
        self.rate_limit_delay = rate_limit_delay
        self.base_url = "https://rise.esmap.org"
        logger.info(f"RISE ingester initialized. Output: {self.output_dir}")
        logger.info(f"Rate limit: {rate_limit_delay} seconds")

    async def fetch_all_countries(self, countries: List[str] = None) -> List[Dict]:
        """
        Fetch RISE data for multiple countries.

        Args:
            countries: List of ISO3 country codes (default: all 140+)

        Returns:
            List of country data dictionaries
        """
        if countries is None:
            countries = ALL_COUNTRIES_ISO3

        logger.info(f"Fetching RISE data for {len(countries)} countries...")
        logger.info(f"Estimated time: {len(countries) * self.rate_limit_delay / 60:.1f} minutes")

        all_data = []
        successful = 0
        failed = 0

        for i, iso3 in enumerate(countries, 1):
            try:
                logger.info(f"[{i}/{len(countries)}] Processing {iso3}...")
                data = await self._scrape_country(iso3)
                if data:
                    all_data.append(data)
                    successful += 1
                    logger.success(f"  ✓ {iso3}: {data.get('pillars', {}).get('overall_score', 'N/A')} overall score")
                else:
                    failed += 1
                    logger.warning(f"  ✗ {iso3}: No data returned")

                await asyncio.sleep(self.rate_limit_delay)
            except Exception as e:
                failed += 1
                logger.error(f"  ✗ {iso3}: Failed - {e}")

        logger.info("="*80)
        logger.info(f"RISE fetch complete: {successful} successful, {failed} failed")
        logger.info(f"Success rate: {successful/len(countries)*100:.1f}%")
        return all_data

    async def _scrape_country(self, iso3: str) -> Optional[Dict]:
        """
        Scrape RISE data for a single country.

        Args:
            iso3: ISO 3166-1 alpha-3 country code

        Returns:
            Dictionary with country RISE data
        """
        country_slug = COUNTRY_NAMES_RISE.get(iso3)
        if not country_slug:
            logger.error(f"No RISE country slug for {iso3}")
            return None

        url = f"{self.base_url}/country/{country_slug}"

        async with async_playwright() as p:
            browser = await p.chromium.launch(headless=True)
            page = await browser.new_page()

            try:
                await page.goto(url, wait_until="networkidle", timeout=60000)
                await asyncio.sleep(5)  # Wait for dynamic content

                # Extract pillar scores
                scores = await page.evaluate("""
                    () => {
                        const data = {};
                        const pageText = document.body.innerText;
                        data.raw_text = pageText.substring(0, 5000);
                        return data;
                    }
                """)

                # Parse scores from extracted text
                parsed_scores = self._parse_scores_from_text(scores.get('raw_text', ''))

                # Build country data
                country_data = {
                    'country_iso3': iso3,
                    'country_name': country_slug,
                    'source': 'rise',
                    'source_url': url,
                                      'scraped_at': datetime.now(timezone.utc).isoformat(),
                    'year': 2024,
                    'pillars': parsed_scores,
                    'raw_data': scores.get('raw_text', '')[:500]
                }

                await browser.close()
                return country_data

            except Exception as e:
                logger.error(f"    Scraping failed for {iso3}: {e}")
                await browser.close()
                return None

    def _parse_scores_from_text(self, text: str) -> Dict:
        """
        Parse pillar scores from raw page text.

        Isolates the score section between "Compare With"/"Overall" markers
        and "SDG7"/"Tracking Data" markers to avoid confusion with SDG7 data.
        """
        pillars = {
            'electricity_access': None,
            'clean_cooking': None,
            'renewable_energy': None,
            'energy_efficiency': None,
            'overall_score': None
        }

        if not text:
            return pillars

        try:
            lines = text.split('\n')

            # Find score section boundaries
            score_section_start = -1
            score_section_end = len(lines)

            for i, line in enumerate(lines):
                if 'Compare With' in line or 'Overall' in line:
                    score_section_start = i
                if 'SDG7' in line or 'Tracking Data' in line:
                    score_section_end = i
                    break

            if score_section_start == -1:
                score_section_start = 0

            # Extract score section only
            score_text = '\n'.join(lines[score_section_start:score_section_end])

            # Parse Overall Score
            overall_match = re.search(r'Overall[:\s]+(?:NA|(\d+))', score_text)
            if overall_match and overall_match.group(1):
                score = int(overall_match.group(1))
                if 0 <= score <= 100:
                    pillars['overall_score'] = score

            # Parse pillar scores
            ea_match = re.search(r'Electricity Access[:\s]+(?:NA|(\d+))', score_text)
            if ea_match and ea_match.group(1):
                score = int(ea_match.group(1))
                if 0 <= score <= 100:
                    pillars['electricity_access'] = score

            cc_match = re.search(r'Clean Cooking[:\s]+(?:NA|(\d+))', score_text)
            if cc_match and cc_match.group(1):
                score = int(cc_match.group(1))
                if 0 <= score <= 100:
                    pillars['clean_cooking'] = score

            re_match = re.search(r'Renewable Energy[:\s]+(?:NA|(\d+))', score_text)
            if re_match and re_match.group(1):
                score = int(re_match.group(1))
                if 0 <= score <= 100:
                    pillars['renewable_energy'] = score

            # Energy Efficiency often shows "Score" instead of number on main page
            ee_match = re.search(r'Energy Efficiency[:\s]+(?:NA|Score|(\d+))', score_text)
            if ee_match and ee_match.group(1):
                try:
                    score = int(ee_match.group(1))
                    if 0 <= score <= 100:
                        pillars['energy_efficiency'] = score
                except ValueError:
                    pass

        except Exception as e:
            logger.debug(f"Error parsing scores: {e}")

        return pillars

    def save_to_json(self, data: List[Dict], filename: str = "rise_indicators_140_countries.json"):
        """Save scraped data to JSON file."""
        output_path = self.output_dir / filename
        with open(output_path, 'w', encoding='utf-8') as f:
            json.dump(data, f, indent=2, ensure_ascii=False)
        logger.success(f"Data saved to: {output_path}")
        logger.info(f"Total countries: {len(data)}")

        # Statistics
        with_overall = sum(1 for d in data if d['pillars'].get('overall_score') is not None)
        with_renewable = sum(1 for d in data if d['pillars'].get('renewable_energy') is not None)
        logger.info(f"Countries with Overall Score: {with_overall}/{len(data)}")
        logger.info(f"Countries with Renewable Score: {with_renewable}/{len(data)}")


async def main():
    """Main execution function."""
    ingester = RISEIngester(rate_limit_delay=5.0)

    logger.info("RISE Scraper - Expanded to 140+ Countries")
    logger.info("="*80)

    # Fetch all countries
    data = await ingester.fetch_all_countries()

    # Save results
    if data:
        ingester.save_to_json(data)
    else:
        logger.error("No data collected!")


if __name__ == "__main__":
    # Configure logging
    logger.remove()
    logger.add(
        lambda msg: print(msg, end=''),
        format="<green>{time:HH:mm:ss}</green> | <level>{level: <8}</level> | <level>{message}</level>",
        level="INFO"
    )

    # Run scraper
    asyncio.run(main())
