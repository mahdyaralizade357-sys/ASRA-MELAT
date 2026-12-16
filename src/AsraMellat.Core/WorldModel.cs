namespace AsraMellat.Core;

/// <summary>A social group sharing occupation, wealth stratum and consumption needs.</summary>
public sealed class PopGroup
{
    public required string Id { get; init; }
    public required string Type { get; init; }
    public string Strata { get; set; } = "poor";
    public int Size { get; set; }
    public int EmployedCount { get; set; }
    public decimal Cash { get; set; }
    public decimal DailyWage { get; set; }
    public decimal EmploymentRate { get; set; } = 1m;
    public decimal Literacy { get; set; }
    public decimal Militancy { get; set; }
    public decimal Consciousness { get; set; }
    public decimal NeedsFulfilled { get; set; } = 1m;
    public NeedsBasket Needs { get; } = new();
}

public sealed class NeedsBasket
{
    public Dictionary<string, decimal> Life { get; } = new(StringComparer.Ordinal);
    public Dictionary<string, decimal> Everyday { get; } = new(StringComparer.Ordinal);
    public Dictionary<string, decimal> Luxury { get; } = new(StringComparer.Ordinal);
}

public sealed class Province
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public List<PopGroup> Pops { get; } = [];
    public List<ProductionBuilding> Buildings { get; } = [];
    public Dictionary<string, decimal> RgoOutputPerDay { get; } = new(StringComparer.Ordinal);
    public decimal Infrastructure { get; set; } = 1m;
}

public sealed class ProductionBuilding
{
    public required string Id { get; init; }
    public required string Type { get; init; }
    public int Level { get; set; } = 1;
    public decimal OutputPerDay { get; set; }
    public string OutputGood { get; set; } = "";
    public Dictionary<string, decimal> InputsPerOutput { get; } = new(StringComparer.Ordinal);
    public int WorkersRequired { get; set; } = 1000;
    public int WorkersEmployed { get; set; }
}

public sealed class Country
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public decimal Treasury { get; set; }
    public decimal TaxRate { get; set; } = 0.1m;
    public decimal EducationSpending { get; set; }
    public decimal MilitarySpending { get; set; }
    public decimal AdministrationSpending { get; set; }
    public List<Province> Provinces { get; } = [];
}

public sealed class Good
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public decimal BasePrice { get; init; }
    public decimal Price { get; set; }
    public decimal Supply { get; set; }
    public decimal Demand { get; set; }
}

public sealed class WorldState
{
    public int Tick { get; set; }
    public List<Country> Countries { get; } = [];
    public List<Good> Goods { get; } = [];
    /// <summary>Shared national-market prototype; per-country markets are planned next.</summary>
    public Dictionary<string, decimal> MarketStockpiles { get; } = new(StringComparer.Ordinal);
}
