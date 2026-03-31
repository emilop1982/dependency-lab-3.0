# SRO Index Methodology

## Overview
The **Social Reproduction Outcomes (SRO)** is a multidimensional index that evaluates **quality of life and human development** across structural conditions in Vietnam, Indonesia, and Malaysia.

## Purpose
The SRO measures the **quality of life of inhabitants** in terms of:
- **Material well-being** (health, food, water)
- **Transformative capacity** (infrastructure, energy, digital access)
- **Human capital** (education, innovation)
- **Social cohesion** (inequality, labor conditions)

These dimensions capture **structural conditions for human flourishing** beyond simple economic metrics.

---

## Calculation Method

### 1. Min-Max Normalization (Component Level)
**IMPORTANT**: Normalization is applied at the **indicator level**, not at the dimension level.

Each **individual indicator** within a dimension is normalized using:

```
normalized_indicator = (value - min) / (max - min)
```

Where:
- `min` = minimum value **for that specific indicator** across all countries and years
- `max` = maximum value **for that specific indicator** across all countries and years
- Range: [0, 1] where 0 = worst performance, 1 = best performance

**Example**:
- Indicator: Life Expectancy
  - Vietnam 2023: 74.6 years
  - Min (all countries/years): 55 years
  - Max (all countries/years): 80 years
  - Normalized: (74.6 - 55) / (80 - 55) = **0.784**

### 2. Dimension Indices
After normalizing **each indicator individually**, the dimension index is calculated as:

```
dimension_index = mean(normalized_indicators within that dimension)
```

**Example for L1 (Material Foundations)**:
- L1 has 128 indicators (health, food, water)
- Each indicator is normalized individually [0-1]
- L1_index = average of all 128 normalized indicators

### 3. Composite SRO Index

```
SRO_composite = (L1 + L2 + L3 + L4) / 4
```

**Note**: The SRO uses **4 core dimensions** to evaluate structural quality of life.

---

## Dimensions

1. **L1 - Material Foundations** (128 indicators)
   - Health systems, food sovereignty, water & sanitation
   - **Purpose**: Physical well-being and basic needs satisfaction

2. **L2 - Transformation Capacity** (73 indicators)
   - Energy infrastructure, transport, digital connectivity
   - **Purpose**: Infrastructure enabling social and economic transformation

3. **L3 - Human Capital** (76 indicators)
   - Education, innovation, demographics
   - **Purpose**: Knowledge, skills, and human development potential

4. **L4 - Social Cohesion** (52 indicators)
   - Inequality, labor markets, urbanization
   - **Purpose**: Social integration and distributive justice

**Total**: 329 indicators across 4 dimensions

## Data Sources
- World Bank World Development Indicators
- FAO Food Balance Sheets
- OECD Statistics
- National Statistical Offices

## Limitations
- Min-max normalization is sensitive to outliers
- Equal weighting assumes all dimensions are equally important
- Reference range limited to 3 countries (may not reflect global extremes)

## Generated: 2026-03-31

