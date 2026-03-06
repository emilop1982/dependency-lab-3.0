# 04_documentation/ - Technical Documentation

---

## DOCUMENTS

### 01_METHODOLOGY_v1.5.md
**Description:** Complete SDI v1.5 methodology

**Contents:**
- Overview of SDI
- 6 dimensions explained
- PCA methodology
- Normalization procedures
- Interpretation guidelines
- Country coverage
- Top rankings

**Read first** to understand the project.

---

### 02_FORMULAS.md
**Description:** All formulas for dimensions and SDI

**Contents:**
- Normalization method (p5-p95)
- CD formula (Commercial Dependency)
- FD formula (Financial Dependency)
- PD formula (Productive Dependency)
- TD formula (Technological Dependency)
- ND formula (Network Dependency)
- DD formula (Distributive Dependency)
- PCA calculation
- Validation checks

**Use this** for technical implementation.

---

### 03_DATA_SOURCES.md
**Description:** Data sources and variable construction

**Contents:**
- OECD TiVA database
- World Bank WDI
- BACI trade data
- Derived variables
- Data processing steps
- Special cases (Korea, Malaysia, China)
- Data availability by country

**Consult this** for data provenance.

---

### 04_CRITICAL_FIXES.md
**Description:** Important fixes and breaking changes

**Contents:**
- CD formula fix (March 5, 2026) - **CRITICAL**
- Brazil ranking correction
- FD new formula (3 components)
- TD new formula (production vs exports)
- Malaysia FD completion
- Impact on rankings
- Migration guide

⚠️ **Read this** if using previous versions.

---

### 05_VERSION_HISTORY.md
**Description:** Complete history from v1.0 to v1.5

**Contents:**
- v1.0 → v1.2: Korea and Malaysia fixes
- v1.2 → v1.4: TD and PD reorganization
- v1.4 → v1.5: CD critical fix, FD formula, Malaysia added
- Breaking changes
- Migration guides
- Technical details by version

**Check this** for version comparisons.

---

## QUICK NAVIGATION

### I want to...

**...understand SDI methodology**
→ Read `01_METHODOLOGY_v1.5.md`

**...implement the formulas**
→ Read `02_FORMULAS.md`

**...know data sources**
→ Read `03_DATA_SOURCES.md`

**...understand what changed**
→ Read `05_VERSION_HISTORY.md` and `04_CRITICAL_FIXES.md`

**...fix a problem**
→ Check `04_CRITICAL_FIXES.md` first

---

## ARCHIVED DOCUMENTATION

Previous versions in:
```
99_archive/versions_1.0_to_1.4/documentation/
```

Includes:
- DRAFT papers
- Methodological notes
- TIVA completion procedures
- Old version specifications

---

## REFERENCES

### Main Citation

López, E. (2025). *Synthetic Dependency Index v1.5: A Multidimensional Measure of Structural Dependency*. Working Paper.

### Data Sources

- OECD (2023). Trade in Value Added (TiVA) Database
- World Bank (2024). World Development Indicators
- CEPII (2024). BACI International Trade Database

### Methodological References

- Baldwin & López-Gonzalez (2015). Supply-chain Trade
- OECD (2021). Measuring Trade in Value Added Methodology

---

## CONTRIBUTING

To add documentation:

1. Create `.md` file in `04_documentation/`
2. Follow existing format
3. Update this README
4. Cross-reference other docs

---

**Last Updated:** March 5, 2026
**Version:** 1.5
