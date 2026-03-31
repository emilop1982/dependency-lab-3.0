"""
============================================================================
RISE Excel Parser
============================================================================
Purpose: Parse RISE Excel files downloaded from rise.esmap.org
Date: 2026-03-30
Coverage: 140+ countries from official Excel files
============================================================================
"""

import pandas as pd
from pathlib import Path
import json
from loguru import logger
from typing import Dict, List, Optional
from datetime import datetime, timezone

# ISO3 country code mapping (for standardization)
COUNTRY_ISO3_MAP = {
    'Afghanistan': 'AFG', 'Albania': 'ALB', 'Algeria': 'DZA', 'Angola': 'AGO',
    'Argentina': 'ARG', 'Armenia': 'ARM', 'Australia': 'AUS', 'Austria': 'AUT',
    'Azerbaijan': 'AZE', 'Bahrain': 'BHR', 'Bangladesh': 'BGD', 'Belarus': 'BLR',
    'Belgium': 'BEL', 'Benin': 'BEN', 'Bolivia': 'BOL', 'Bosnia and Herzegovina': 'BIH',
    'Brazil': 'BRA', 'Bulgaria': 'BGR', 'Burkina Faso': 'BFA', 'Burundi': 'BDI',
    'Cambodia': 'KHM', 'Cameroon': 'CMR', 'Canada': 'CAN',
    'Central African Republic': 'CAF', 'Chad': 'TCD', 'Chile': 'CHL', 'China': 'CHN',
    'Colombia': 'COL', 'Congo, Dem. Rep.': 'COD', 'Congo, Rep.': 'COG',
    'Costa Rica': 'CRI', 'Croatia': 'HRV', "Côte d'Ivoire": 'CIV',
    'Czech Republic': 'CZE', 'Denmark': 'DNK', 'Dominican Republic': 'DOM',
    'Ecuador': 'ECU', 'Egypt, Arab Rep.': 'EGY', 'El Salvador': 'SLV',
    'Eritrea': 'ERI', 'Ethiopia': 'ETH', 'Finland': 'FIN', 'France': 'FRA',
    'Georgia': 'GEO', 'Germany': 'DEU', 'Ghana': 'GHA', 'Greece': 'GRC',
    'Guatemala': 'GTM', 'Guinea': 'GIN', 'Haiti': 'HTI', 'Honduras': 'HND',
    'Hungary': 'HUN', 'India': 'IND', 'Indonesia': 'IDN',
    'Iran, Islamic Rep.': 'IRN', 'Ireland': 'IRL', 'Israel': 'ISR', 'Italy': 'ITA',
    'Jamaica': 'JAM', 'Japan': 'JPN', 'Jordan': 'JOR', 'Kazakhstan': 'KAZ',
    'Kenya': 'KEN', 'Korea, Rep.': 'KOR', 'Kosovo': 'XKX', 'Kuwait': 'KWT',
    'Kyrgyz Republic': 'KGZ', 'Lao PDR': 'LAO', 'Lebanon': 'LBN', 'Liberia': 'LBR',
    'Madagascar': 'MDG', 'Malawi': 'MWI', 'Malaysia': 'MYS', 'Maldives': 'MDV',
    'Mali': 'MLI', 'Mauritania': 'MRT', 'Mexico': 'MEX', 'Moldova': 'MDA',
    'Mongolia': 'MNG', 'Montenegro': 'MNE', 'Morocco': 'MAR', 'Mozambique': 'MOZ',
    'Myanmar': 'MMR', 'Nepal': 'NPL', 'Netherlands': 'NLD',
    'New Zealand': 'NZL', 'Nicaragua': 'NIC', 'Niger': 'NER', 'Nigeria': 'NGA',
    'North Macedonia': 'MKD', 'Norway': 'NOR', 'Oman': 'OMN', 'Pakistan': 'PAK',
    'Panama': 'PAN', 'Papua New Guinea': 'PNG', 'Paraguay': 'PRY', 'Peru': 'PER',
    'Philippines': 'PHL', 'Poland': 'POL', 'Portugal': 'PRT', 'Qatar': 'QAT',
    'Romania': 'ROU', 'Russian Federation': 'RUS', 'Rwanda': 'RWA',
    'Saudi Arabia': 'SAU', 'Senegal': 'SEN', 'Serbia': 'SRB',
    'Sierra Leone': 'SLE', 'Singapore': 'SGP', 'Slovak Republic': 'SVK',
    'Solomon Islands': 'SLB', 'Somalia': 'SOM', 'South Africa': 'ZAF',
    'South Sudan': 'SSD', 'Spain': 'ESP', 'Sri Lanka': 'LKA', 'Sudan': 'SDN',
    'Sweden': 'SWE', 'Switzerland': 'CHE', 'Tajikistan': 'TJK', 'Tanzania': 'TZA',
    'Thailand': 'THA', 'Togo': 'TGO', 'Tunisia': 'TUN', 'Turkey': 'TUR',
    'Turkmenistan': 'TKM', 'Uganda': 'UGA', 'Ukraine': 'UKR',
    'United Arab Emirates': 'ARE', 'United Kingdom': 'GBR', 'United States': 'USA',
    'Uruguay': 'URY', 'Uzbekistan': 'UZB', 'Venezuela, RB': 'VEN', 'Vietnam': 'VNM',
    'West Bank and Gaza': 'PSE', 'Yemen, Rep.': 'YEM', 'Zambia': 'ZMB',
    'Zimbabwe': 'ZWE'
}


class RISEExcelParser:
    """Parse RISE Excel files to extract country scores."""

    def __init__(self, excel_dir: Path = Path("./backend/pipeline/legal/data/legal/raw/excel")):
        self.excel_dir = Path(excel_dir)
        self.files = {
            'electricity_access': self.excel_dir / 'electricity_access.xlsx',
            'clean_cooking': self.excel_dir / 'clean_cooking.xlsx',
            'renewable_energy': self.excel_dir / 'renewable_energy.xlsx',
            'energy_efficiency': self.excel_dir / 'energy_efficiency.xlsx'
        }
        logger.info(f"RISE Excel Parser initialized. Directory: {self.excel_dir}")

    def parse_all_pillars(self) -> Dict[str, Dict]:
        """
        Parse all 4 pillar Excel files.

        Returns:
            Dictionary mapping country_iso3 -> pillar scores
        """
        logger.info("Parsing all 4 RISE pillar Excel files...")

        country_data = {}

        for pillar_name, file_path in self.files.items():
            if not file_path.exists():
                logger.warning(f"File not found: {file_path}")
                continue

            logger.info(f"Processing {pillar_name}...")
            scores = self._parse_pillar_file(file_path, pillar_name)

            for country, score in scores.items():
                if country not in country_data:
                    country_data[country] = {'pillars': {}}
                country_data[country]['pillars'][pillar_name] = score

        # Calculate overall score (average of available pillars)
        for country, data in country_data.items():
            pillars = data['pillars']
            valid_scores = [s for s in pillars.values() if s is not None and s > 0]
            if valid_scores:
                data['pillars']['overall_score'] = round(sum(valid_scores) / len(valid_scores))
            else:
                data['pillars']['overall_score'] = None

        logger.success(f"Parsed data for {len(country_data)} countries")
        return country_data

    def _parse_pillar_file(self, file_path: Path, pillar_name: str) -> Dict[str, Optional[int]]:
        """
        Parse a single pillar Excel file.

        Returns:
            Dictionary mapping country_iso3 -> score
        """
        try:
            # Read Excel file (try different sheet names)
            df = None
            try:
                df = pd.read_excel(file_path, sheet_name='Scores')
            except:
                try:
                    df = pd.read_excel(file_path, sheet_name='Score')
                except:
                    df = pd.read_excel(file_path, sheet_name=0)  # First sheet

            if df is None:
                logger.error(f"Could not read {file_path}")
                return {}

            logger.debug(f"  Loaded {len(df)} rows, columns: {list(df.columns[:5])}")

            # Find country column (usually 'Country', 'Country Name', 'Economy')
            country_col = None
            for col in ['Country', 'Country Name', 'Economy', 'country']:
                if col in df.columns:
                    country_col = col
                    break

            if country_col is None:
                # Try first column
                country_col = df.columns[0]
                logger.warning(f"  Using first column as country: {country_col}")

            # Find score column (usually has '2024', 'Score', or last column)
            score_col = None
            for col in df.columns:
                if '2024' in str(col) or 'Score' in str(col) or 'RISE' in str(col):
                    score_col = col
                    break

            if score_col is None:
                # Use last column
                score_col = df.columns[-1]
                logger.warning(f"  Using last column as score: {score_col}")

            # Extract scores
            scores = {}
            for _, row in df.iterrows():
                country_name = str(row[country_col]).strip()

                # Get ISO3 code
                iso3 = COUNTRY_ISO3_MAP.get(country_name)
                if not iso3:
                    logger.debug(f"  Skipping unknown country: {country_name}")
                    continue

                # Get score
                score_val = row[score_col]
                try:
                    if pd.isna(score_val) or score_val == 'N/A' or score_val == '':
                        score = None
                    else:
                        score = int(float(score_val))
                        if score < 0 or score > 100:
                            score = None
                except:
                    score = None

                scores[iso3] = score

            logger.info(f"  Extracted {len(scores)} country scores")
            return scores

        except Exception as e:
            logger.error(f"Error parsing {file_path}: {e}")
            return {}

    def export_to_json(self, country_data: Dict, output_file: str = "rise_indicators_140_countries.json"):
        """Export parsed data to JSON format compatible with rise_loader.py"""
        output_path = self.excel_dir.parent / output_file

        # Convert to list format expected by loader
        indicators = []
        for iso3, data in country_data.items():
            indicator = {
                'country_iso3': iso3,
                'country_name': iso3.lower(),  # Placeholder
                'source': 'rise_excel',
                'source_url': 'https://rise.esmap.org/downloads',
                'scraped_at': datetime.now(timezone.utc).isoformat(),
                'year': 2024,
                'pillars': data['pillars']
            }
            indicators.append(indicator)

        with open(output_path, 'w', encoding='utf-8') as f:
            json.dump(indicators, f, indent=2, ensure_ascii=False)

        logger.success(f"Exported {len(indicators)} countries to {output_path}")

        # Statistics
        with_overall = sum(1 for i in indicators if i['pillars'].get('overall_score') is not None)
        with_renewable = sum(1 for i in indicators if i['pillars'].get('renewable_energy') is not None)
        logger.info(f"Countries with Overall Score: {with_overall}/{len(indicators)}")
        logger.info(f"Countries with Renewable Score: {with_renewable}/{len(indicators)}")

        return output_path


def main():
    """Main execution."""
    logger.info("RISE Excel Parser - Extract data from official RISE files")
    logger.info("="*80)

    parser = RISEExcelParser()
    country_data = parser.parse_all_pillars()

    if country_data:
        output_path = parser.export_to_json(country_data)
        logger.success(f"✓ Complete! Data saved to: {output_path}")
    else:
        logger.error("No data parsed!")


if __name__ == "__main__":
    # Configure logging
    logger.remove()
    logger.add(
        lambda msg: print(msg, end=''),
        format="<green>{time:HH:mm:ss}</green> | <level>{level: <8}</level> | <level>{message}</level>",
        level="INFO"
    )

    main()
