namespace ResearchAutomation.Agents.Models.Network;

/// <summary>
/// Lall technological classification for HS6 products
/// Based on Lall (2000) taxonomy of technological sophistication
/// </summary>
public class LallClassification
{
    /// <summary>
    /// HS92 6-digit product code
    /// </summary>
    public string HS6Code { get; set; } = string.Empty;

    /// <summary>
    /// Product description
    /// </summary>
    public string ProductDescription { get; set; } = string.Empty;

    /// <summary>
    /// Lall main category
    /// </summary>
    public LallCategory Category { get; set; }

    /// <summary>
    /// Lall subcategory (more detailed)
    /// </summary>
    public string? Subcategory { get; set; }

    /// <summary>
    /// Technology intensity level (1-5, where 5 is highest)
    /// </summary>
    public int TechnologyLevel { get; set; }

    /// <summary>
    /// Whether this is a primary product
    /// </summary>
    public bool IsPrimary => Category == LallCategory.PrimaryProducts;

    /// <summary>
    /// Whether this is high-tech
    /// </summary>
    public bool IsHighTech => Category == LallCategory.HighTechnology;
}

/// <summary>
/// Lall's taxonomy of technological categories
/// </summary>
public enum LallCategory
{
    /// <summary>
    /// Primary Products (PP) - Agriculture, mining, oil
    /// HS codes typically: 01-27
    /// Technology level: 1
    /// </summary>
    PrimaryProducts = 1,

    /// <summary>
    /// Resource-Based Manufactures (RB) - Processed primary products
    /// HS codes typically: 28-49
    /// Technology level: 2
    /// </summary>
    ResourceBased = 2,

    /// <summary>
    /// Low Technology Manufactures (LT) - Textiles, footwear, toys
    /// HS codes typically: 50-67
    /// Technology level: 3
    /// </summary>
    LowTechnology = 3,

    /// <summary>
    /// Medium Technology Manufactures (MT) - Automotive, industrial machinery
    /// HS codes typically: 68-85
    /// Technology level: 4
    /// </summary>
    MediumTechnology = 4,

    /// <summary>
    /// High Technology Manufactures (HT) - Electronics, pharmaceuticals, aerospace
    /// HS codes typically: 84-90 (specific products)
    /// Technology level: 5
    /// </summary>
    HighTechnology = 5,

    /// <summary>
    /// Unclassified or mixed products
    /// </summary>
    Unclassified = 0
}

/// <summary>
/// Aggregated trade flows by technological category
/// </summary>
public class TradeByTechnology
{
    /// <summary>
    /// Year of trade data
    /// </summary>
    public int Year { get; set; }

    /// <summary>
    /// Exporter country ISO3
    /// </summary>
    public string ExporterISO3 { get; set; } = string.Empty;

    /// <summary>
    /// Importer country ISO3
    /// </summary>
    public string ImporterISO3 { get; set; } = string.Empty;

    /// <summary>
    /// Primary products trade value (USD)
    /// </summary>
    public double PrimaryValue { get; set; }

    /// <summary>
    /// Resource-based manufactures trade value (USD)
    /// </summary>
    public double ResourceBasedValue { get; set; }

    /// <summary>
    /// Low-tech manufactures trade value (USD)
    /// </summary>
    public double LowTechValue { get; set; }

    /// <summary>
    /// Medium-tech manufactures trade value (USD)
    /// </summary>
    public double MediumTechValue { get; set; }

    /// <summary>
    /// High-tech manufactures trade value (USD)
    /// </summary>
    public double HighTechValue { get; set; }

    /// <summary>
    /// Total trade value (USD)
    /// </summary>
    public double TotalValue => PrimaryValue + ResourceBasedValue + LowTechValue +
                                 MediumTechValue + HighTechValue;

    /// <summary>
    /// Share of high-tech in total trade (0-1)
    /// </summary>
    public double HighTechShare => TotalValue > 0 ? HighTechValue / TotalValue : 0;

    /// <summary>
    /// Average technology level (weighted by value)
    /// </summary>
    public double AverageTechLevel
    {
        get
        {
            if (TotalValue == 0) return 0;
            return (PrimaryValue * 1 + ResourceBasedValue * 2 + LowTechValue * 3 +
                    MediumTechValue * 4 + HighTechValue * 5) / TotalValue;
        }
    }

    /// <summary>
    /// Dominant category by value
    /// </summary>
    public LallCategory DominantCategory
    {
        get
        {
            var max = Math.Max(Math.Max(Math.Max(Math.Max(
                PrimaryValue, ResourceBasedValue), LowTechValue), MediumTechValue), HighTechValue);

            if (max == HighTechValue) return LallCategory.HighTechnology;
            if (max == MediumTechValue) return LallCategory.MediumTechnology;
            if (max == LowTechValue) return LallCategory.LowTechnology;
            if (max == ResourceBasedValue) return LallCategory.ResourceBased;
            return LallCategory.PrimaryProducts;
        }
    }
}

/// <summary>
/// Country's export profile by technology
/// </summary>
public class TechnologyExportProfile
{
    /// <summary>
    /// Country ISO3
    /// </summary>
    public string ISO3 { get; set; } = string.Empty;

    /// <summary>
    /// Year
    /// </summary>
    public int Year { get; set; }

    /// <summary>
    /// Share of primary products in exports (0-1)
    /// </summary>
    public double PrimaryShare { get; set; }

    /// <summary>
    /// Share of resource-based in exports (0-1)
    /// </summary>
    public double ResourceBasedShare { get; set; }

    /// <summary>
    /// Share of low-tech in exports (0-1)
    /// </summary>
    public double LowTechShare { get; set; }

    /// <summary>
    /// Share of medium-tech in exports (0-1)
    /// </summary>
    public double MediumTechShare { get; set; }

    /// <summary>
    /// Share of high-tech in exports (0-1)
    /// </summary>
    public double HighTechShare { get; set; }

    /// <summary>
    /// Technology sophistication index (weighted average, 1-5 scale)
    /// </summary>
    public double SophisticationIndex =>
        PrimaryShare * 1 + ResourceBasedShare * 2 + LowTechShare * 3 +
        MediumTechShare * 4 + HighTechShare * 5;

    /// <summary>
    /// Classification as primary exporter, manufacturer, or high-tech
    /// </summary>
    public string ExportClassification
    {
        get
        {
            if (PrimaryShare > 0.5) return "Primary Exporter";
            if (HighTechShare > 0.3) return "High-Tech Exporter";
            if (MediumTechShare > 0.4) return "Industrial Manufacturer";
            if (LowTechShare > 0.4) return "Low-Tech Manufacturer";
            return "Mixed Profile";
        }
    }
}
