"""
============================================================================
RISE Indicators Loader
============================================================================
Purpose: Load RISE indicators into PostgreSQL database
Date: 2026-03-30
============================================================================
"""

import json
import psycopg2
from pathlib import Path
from loguru import logger
from typing import List, Dict, Optional
import os
import getpass

class RISELoader:
    """Load RISE indicators into PostgreSQL."""

    def __init__(self, db_config: Optional[Dict] = None):
        """Initialize loader with database configuration."""
        default_user = getpass.getuser()

        self.db_config = db_config or {
            'host': os.getenv('POSTGRES_HOST', 'localhost'),
            'port': os.getenv('POSTGRES_PORT', '5432'),
            'database': os.getenv('POSTGRES_DB', 'efd_research'),
            'user': os.getenv('POSTGRES_USER', default_user),
            'password': os.getenv('POSTGRES_PASSWORD', '')
        }

        self.conn = None
        self.cursor = None
        logger.info(f"RISELoader initialized (DB: {self.db_config['database']})")

    def connect(self) -> bool:
        """Connect to PostgreSQL database."""
        try:
            self.conn = psycopg2.connect(**self.db_config)
            self.cursor = self.conn.cursor()
            logger.success(f"Connected to PostgreSQL: {self.db_config['database']}")
            return True
        except psycopg2.Error as e:
            logger.error(f"Failed to connect to PostgreSQL: {e}")
            return False

    def disconnect(self):
        """Close database connection."""
        if self.cursor:
            self.cursor.close()
        if self.conn:
            self.conn.close()
        logger.info("Disconnected from PostgreSQL")

    def validate_schema(self) -> bool:
        """Validate that rise_indicators table exists."""
        try:
            self.cursor.execute("""
                SELECT EXISTS (
                    SELECT FROM information_schema.tables
                    WHERE table_schema = 'public'
                    AND table_name = 'rise_indicators'
                );
            """)
            exists = self.cursor.fetchone()[0]

            if exists:
                logger.success("✓ rise_indicators table exists")
                return True
            else:
                logger.error("✗ rise_indicators table does NOT exist")
                logger.error("  → Please run migration 004_create_rise_indicators.sql first")
                return False
        except psycopg2.Error as e:
            logger.error(f"Failed to validate schema: {e}")
            return False

    def load_indicators(self, indicators: List[Dict]) -> Dict:
        """
        Load RISE indicators into database.

        Args:
            indicators: List of country indicator dictionaries

        Returns:
            Dict with statistics (inserted, updated, errors)
        """
        stats = {
            'total': len(indicators),
            'inserted': 0,
            'updated': 0,
            'errors': 0,
            'error_details': []
        }

        logger.info(f"Loading {len(indicators)} countries...")

        for indicator in indicators:
            try:
                country_iso3 = indicator['country_iso3']
                year = indicator['year']
                pillars = indicator.get('pillars', {})

                # Check if record exists
                self.cursor.execute(
                    "SELECT id FROM rise_indicators WHERE country_iso3 = %s AND year = %s",
                    (country_iso3, year)
                )
                existing = self.cursor.fetchone()

                if existing:
                    # Update existing record
                    self._update_indicator(indicator)
                    stats['updated'] += 1
                    logger.debug(f"  Updated {country_iso3} ({year})")
                else:
                    # Insert new record
                    self._insert_indicator(indicator)
                    stats['inserted'] += 1
                    logger.debug(f"  Inserted {country_iso3} ({year})")

                if (stats['inserted'] + stats['updated']) % 5 == 0:
                    logger.info(f"  Processed {stats['inserted'] + stats['updated']}/{stats['total']} countries")

            except psycopg2.Error as e:
                stats['errors'] += 1
                error_msg = f"Failed to load {indicator.get('country_iso3', 'UNKNOWN')}: {e}"
                stats['error_details'].append(error_msg)
                logger.error(f"  {error_msg}")
                self.conn.rollback()
                continue

        # Commit all changes
        try:
            self.conn.commit()
            logger.success(f"Load complete: {stats['inserted']} inserted, {stats['updated']} updated, {stats['errors']} errors")
        except psycopg2.Error as e:
            logger.error(f"Failed to commit: {e}")
            self.conn.rollback()

        return stats

    def _insert_indicator(self, indicator: Dict):
        """Insert a single RISE indicator into database."""
        pillars = indicator.get('pillars', {})

        values = {
            'country_iso3': indicator['country_iso3'],
            'country_name': indicator.get('country_name'),
            'year': indicator['year'],
            'data_year': 2023,  # RISE 2024 data collected through 2023
            'electricity_access_score': pillars.get('electricity_access'),
            'clean_cooking_score': pillars.get('clean_cooking'),
            'renewable_energy_score': pillars.get('renewable_energy'),
            'energy_efficiency_score': pillars.get('energy_efficiency'),
            'overall_score': pillars.get('overall_score'),
            'source': indicator.get('source', 'rise'),
            'source_url': indicator.get('source_url'),
            'scraped_at': indicator.get('scraped_at')
        }

        insert_query = """
            INSERT INTO rise_indicators (
                country_iso3, country_name, year, data_year,
                electricity_access_score, clean_cooking_score,
                renewable_energy_score, energy_efficiency_score, overall_score,
                source, source_url, scraped_at
            ) VALUES (
                %(country_iso3)s, %(country_name)s, %(year)s, %(data_year)s,
                %(electricity_access_score)s, %(clean_cooking_score)s,
                %(renewable_energy_score)s, %(energy_efficiency_score)s, %(overall_score)s,
                %(source)s, %(source_url)s, %(scraped_at)s
            )
        """

        self.cursor.execute(insert_query, values)

    def _update_indicator(self, indicator: Dict):
        """Update an existing RISE indicator in database."""
        pillars = indicator.get('pillars', {})

        values = {
            'country_iso3': indicator['country_iso3'],
            'year': indicator['year'],
            'country_name': indicator.get('country_name'),
            'data_year': 2023,
            'electricity_access_score': pillars.get('electricity_access'),
            'clean_cooking_score': pillars.get('clean_cooking'),
            'renewable_energy_score': pillars.get('renewable_energy'),
            'energy_efficiency_score': pillars.get('energy_efficiency'),
            'overall_score': pillars.get('overall_score'),
            'source': indicator.get('source', 'rise'),
            'source_url': indicator.get('source_url'),
            'scraped_at': indicator.get('scraped_at')
        }

        update_query = """
            UPDATE rise_indicators SET
                country_name = %(country_name)s,
                data_year = %(data_year)s,
                electricity_access_score = %(electricity_access_score)s,
                clean_cooking_score = %(clean_cooking_score)s,
                renewable_energy_score = %(renewable_energy_score)s,
                energy_efficiency_score = %(energy_efficiency_score)s,
                overall_score = %(overall_score)s,
                source = %(source)s,
                source_url = %(source_url)s,
                scraped_at = %(scraped_at)s
            WHERE country_iso3 = %(country_iso3)s AND year = %(year)s
        """

        self.cursor.execute(update_query, values)

    def get_table_stats(self) -> Dict:
        """Get statistics from rise_indicators table."""
        stats = {}

        try:
            # Total indicators
            self.cursor.execute("SELECT COUNT(*) FROM rise_indicators")
            stats['total_indicators'] = self.cursor.fetchone()[0]

            # By year
            self.cursor.execute("""
                SELECT year, COUNT(*) as count
                FROM rise_indicators
                GROUP BY year
                ORDER BY year DESC
            """)
            stats['by_year'] = dict(self.cursor.fetchall())

            # Average scores
            self.cursor.execute("""
                SELECT
                    ROUND(AVG(overall_score)) as avg_overall,
                    ROUND(AVG(electricity_access_score)) as avg_electricity,
                    ROUND(AVG(clean_cooking_score)) as avg_clean_cooking,
                    ROUND(AVG(renewable_energy_score)) as avg_renewable,
                    ROUND(AVG(energy_efficiency_score)) as avg_efficiency
                FROM rise_indicators
                WHERE year = (SELECT MAX(year) FROM rise_indicators)
            """)
            result = self.cursor.fetchone()
            stats['avg_scores'] = {
                'overall': result[0],
                'electricity': result[1],
                'clean_cooking': result[2],
                'renewable': result[3],
                'efficiency': result[4]
            }

            # Top countries by overall score
            self.cursor.execute("""
                SELECT country_iso3, overall_score
                FROM rise_indicators
                WHERE year = (SELECT MAX(year) FROM rise_indicators)
                  AND overall_score IS NOT NULL
                ORDER BY overall_score DESC
                LIMIT 10
            """)
            stats['top_countries'] = dict(self.cursor.fetchall())

            return stats

        except psycopg2.Error as e:
            logger.error(f"Failed to get table stats: {e}")
            return stats


def main():
    """Test the RISE loader."""
    # Load scraped data
    data_file = Path("data/legal/raw/rise_indicators.json")

    if not data_file.exists():
        logger.error(f"Data file not found: {data_file}")
        logger.error("  → Please run rise_ingester.py first")
        return

    logger.info(f"Loading data from {data_file}")
    with open(data_file, 'r', encoding='utf-8') as f:
        indicators = json.load(f)

    logger.info(f"Loaded {len(indicators)} country indicators")

    # Initialize loader
    loader = RISELoader()

    # Connect to database
    if not loader.connect():
        logger.error("Failed to connect to database. Exiting.")
        return

    # Validate schema
    if not loader.validate_schema():
        logger.error("Schema validation failed. Please run migrations first.")
        loader.disconnect()
        return

    # Load indicators
    print("\n" + "="*80)
    print("LOADING RISE INDICATORS TO POSTGRESQL")
    print("="*80)

    load_stats = loader.load_indicators(indicators)

    print("\n" + "="*80)
    print("LOAD STATISTICS")
    print("="*80)
    print(f"Total countries: {load_stats['total']}")
    print(f"Inserted: {load_stats['inserted']}")
    print(f"Updated: {load_stats['updated']}")
    print(f"Errors: {load_stats['errors']}")

    if load_stats['errors'] > 0:
        print(f"\nError details:")
        for error in load_stats['error_details'][:5]:
            print(f"  - {error}")

    # Get table statistics
    print("\n" + "="*80)
    print("DATABASE STATISTICS")
    print("="*80)

    db_stats = loader.get_table_stats()

    print(f"Total indicators in DB: {db_stats.get('total_indicators', 0)}")

    print(f"\nBy year:")
    for year, count in db_stats.get('by_year', {}).items():
        print(f"  {year}: {count} countries")

    print(f"\nAverage scores (latest year):")
    for pillar, avg in db_stats.get('avg_scores', {}).items():
        if avg:
            print(f"  {pillar}: {avg}/100")

    print(f"\nTop 10 countries by overall score:")
    for country, score in list(db_stats.get('top_countries', {}).items())[:10]:
        print(f"  {country}: {score}")

    print(f"\n✅ Load complete!")

    # Disconnect
    loader.disconnect()


if __name__ == "__main__":
    main()
