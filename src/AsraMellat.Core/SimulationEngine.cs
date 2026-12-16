namespace AsraMellat.Core;

/// <summary>
/// Deterministic daily political-economy pipeline. This is an early playable simulation core,
/// not yet a complete Victoria-style economy (trade, migration and state-specific markets remain future work).
/// </summary>
public sealed class SimulationEngine
{
    public void AdvanceOneDay(WorldState world)
    {
        ArgumentNullException.ThrowIfNull(world);
        ValidateGoods(world);

        ResetMarketFlow(world);
        AssignEmployment(world);
        ProduceRgos(world);
        ProduceFactories(world);
        CalculateDemandAndPrices(world);
        PayIncomeCollectTaxesAndConsume(world);
        world.Tick++;
    }

    private static void ValidateGoods(WorldState world)
    {
        foreach (var good in world.Goods)
            if (good.BasePrice <= 0m)
                throw new InvalidOperationException($"Good '{good.Id}' must have a positive base price.");
    }

    private static void ResetMarketFlow(WorldState world)
    {
        foreach (var good in world.Goods)
        {
            good.Supply = 0m;
            good.Demand = 0m;
        }
    }

    private static void AssignEmployment(WorldState world)
    {
        foreach (var country in world.Countries.OrderBy(x => x.Id, StringComparer.Ordinal))
        foreach (var province in country.Provinces.OrderBy(x => x.Id, StringComparer.Ordinal))
        {
            foreach (var pop in province.Pops)
            {
                pop.EmploymentRate = Math.Clamp(pop.EmploymentRate, 0m, 1m);
                pop.EmployedCount = (int)decimal.Floor(pop.Size * pop.EmploymentRate);
            }

            foreach (var building in province.Buildings.OrderBy(x => x.Id, StringComparer.Ordinal))
            {
                var wanted = Math.Max(0, building.WorkersRequired * Math.Max(1, building.Level));
                var candidates = province.Pops
                    .Where(p => p.Type.Equals("craftsmen", StringComparison.OrdinalIgnoreCase)
                             || p.Type.Equals("clerks", StringComparison.OrdinalIgnoreCase)
                             || p.Type.Equals("laborers", StringComparison.OrdinalIgnoreCase))
                    .OrderBy(p => p.Type, StringComparer.Ordinal).ThenBy(p => p.Id, StringComparer.Ordinal);
                var remaining = wanted;
                building.WorkersEmployed = 0;
                foreach (var pop in candidates)
                {
                    var free = Math.Max(0, pop.Size - pop.EmployedCount);
                    var hired = Math.Min(free, remaining);
                    pop.EmployedCount += hired;
                    building.WorkersEmployed += hired;
                    remaining -= hired;
                    if (remaining == 0) break;
                }
            }

            foreach (var pop in province.Pops)
                pop.EmploymentRate = pop.Size <= 0 ? 0m : (decimal)pop.EmployedCount / pop.Size;
        }
    }

    private static void ProduceRgos(WorldState world)
    {
        foreach (var province in world.Countries.SelectMany(c => c.Provinces).OrderBy(p => p.Id, StringComparer.Ordinal))
        foreach (var (goodId, amount) in province.RgoOutputPerDay.OrderBy(x => x.Key, StringComparer.Ordinal))
            AddStock(world, goodId, Math.Max(0m, amount));
    }

    private static void ProduceFactories(WorldState world)
    {
        foreach (var building in world.Countries.SelectMany(c => c.Provinces)
                     .SelectMany(p => p.Buildings).OrderBy(b => b.Id, StringComparer.Ordinal))
        {
            if (string.IsNullOrWhiteSpace(building.OutputGood) || building.OutputPerDay <= 0m)
                continue;

            var maxOutput = building.OutputPerDay * Math.Max(1, building.Level);
            var staffing = building.WorkersRequired <= 0
                ? 1m
                : Math.Clamp((decimal)building.WorkersEmployed / (building.WorkersRequired * Math.Max(1, building.Level)), 0m, 1m);
            var output = maxOutput * staffing;
            var inputLimit = 1m;

            foreach (var (input, perOutput) in building.InputsPerOutput)
            {
                if (perOutput <= 0m) continue;
                inputLimit = Math.Min(inputLimit, world.MarketStockpiles.GetValueOrDefault(input) / (perOutput * output));
            }

            output *= Math.Clamp(inputLimit, 0m, 1m);
            if (output <= 0m) continue;

            foreach (var (input, perOutput) in building.InputsPerOutput)
                world.MarketStockpiles[input] = Math.Max(0m,
                    world.MarketStockpiles.GetValueOrDefault(input) - perOutput * output);
            AddStock(world, building.OutputGood, output);
        }
    }

    private static void CalculateDemandAndPrices(WorldState world)
    {
        foreach (var pop in world.Countries.SelectMany(c => c.Provinces).SelectMany(p => p.Pops))
        foreach (var need in pop.Needs.Life.Concat(pop.Needs.Everyday).Concat(pop.Needs.Luxury))
            if (world.Goods.FirstOrDefault(g => g.Id == need.Key) is { } good)
                good.Demand += Math.Max(0m, need.Value) * (pop.Size / 1000m);

        foreach (var good in world.Goods.OrderBy(g => g.Id, StringComparer.Ordinal))
        {
            good.Supply = world.MarketStockpiles.GetValueOrDefault(good.Id);
            var supply = Math.Max(1m, good.Supply);
            var demand = Math.Max(1m, good.Demand);
            var target = Math.Clamp(good.BasePrice * demand / supply, good.BasePrice * 0.5m, good.BasePrice * 5m);
            var previous = good.Price > 0m ? good.Price : good.BasePrice;
            var maxStep = Math.Max(0.01m, previous * 0.15m);
            good.Price = Math.Clamp(previous + Math.Clamp(target - previous, -maxStep, maxStep),
                good.BasePrice * 0.1m, good.BasePrice * 10m);
        }
    }

    private static void PayIncomeCollectTaxesAndConsume(WorldState world)
    {
        var prices = world.Goods.ToDictionary(g => g.Id, g => Math.Max(0.01m, g.Price), StringComparer.Ordinal);
        foreach (var country in world.Countries.OrderBy(c => c.Id, StringComparer.Ordinal))
        {
            decimal taxIncome = 0m;
            foreach (var pop in country.Provinces.OrderBy(p => p.Id, StringComparer.Ordinal)
                         .SelectMany(p => p.Pops).OrderBy(p => p.Id, StringComparer.Ordinal))
            {
                var employed = Math.Clamp(pop.EmploymentRate, 0m, 1m);
                var grossIncome = Math.Max(0, pop.Size) * Math.Max(0m, pop.DailyWage) * employed;
                var tax = grossIncome * Math.Clamp(country.TaxRate, 0m, 1m);
                pop.Cash = Math.Max(0m, pop.Cash + grossIncome - tax);
                taxIncome += tax;

                var life = BuyBasket(world, pop, pop.Needs.Life, prices);
                var everyday = BuyBasket(world, pop, pop.Needs.Everyday, prices);
                var luxury = BuyBasket(world, pop, pop.Needs.Luxury, prices);
                var totalRequired = life.required + everyday.required + luxury.required;
                pop.NeedsFulfilled = totalRequired <= 0m
                    ? 1m
                    : (life.satisfied + everyday.satisfied + luxury.satisfied) / totalRequired;

                var unmet = 1m - Math.Clamp(pop.NeedsFulfilled, 0m, 1m);
                pop.Militancy = Math.Clamp(pop.Militancy + unmet * 0.01m - 0.001m, 0m, 10m);
            }
            country.Treasury += taxIncome;
        }
    }

    private static (decimal required, decimal satisfied) BuyBasket(
        WorldState world, PopGroup pop, IReadOnlyDictionary<string, decimal> basket,
        IReadOnlyDictionary<string, decimal> prices)
    {
        decimal required = 0m, satisfied = 0m;
        foreach (var (goodId, perThousand) in basket.OrderBy(x => x.Key, StringComparer.Ordinal))
        {
            var amount = Math.Max(0m, perThousand) * (Math.Max(0, pop.Size) / 1000m);
            required += amount;
            var price = prices.GetValueOrDefault(goodId, 1m);
            var available = world.MarketStockpiles.GetValueOrDefault(goodId);
            var affordable = pop.Cash / price;
            var bought = Math.Min(amount, Math.Min(available, affordable));
            world.MarketStockpiles[goodId] = available - bought;
            pop.Cash = Math.Max(0m, pop.Cash - bought * price);
            satisfied += bought;
        }
        return (required, satisfied);
    }

    private static void AddStock(WorldState world, string goodId, decimal amount)
    {
        if (amount <= 0m) return;
        world.MarketStockpiles[goodId] = world.MarketStockpiles.GetValueOrDefault(goodId) + amount;
    }
}
