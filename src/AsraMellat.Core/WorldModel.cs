namespace AsraMellat.Core;

public sealed class PopGroup
{
    public required string Id { get; init; }
    public required string Type { get; init; }
    public int Size { get; set; }
    public decimal Cash { get; set; }
    public decimal DailyWage { get; set; }
    public decimal EmploymentRate { get; set; } = 1m;
    public decimal Literacy { get; set; }
    public decimal Militancy { get; set; }
    public decimal Consciousness { get; set; }
    public decimal NeedsFulfilled { get; set; } = 1m;
}

public sealed class Province
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public List<PopGroup> Pops { get; } = [];
    public decimal Infrastructure { get; set; } = 1m;
}

public sealed class Country
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public decimal Treasury { get; set; }
    public decimal TaxRate { get; set; } = 0.1m;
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
}
