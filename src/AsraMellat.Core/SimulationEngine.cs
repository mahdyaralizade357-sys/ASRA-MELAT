namespace AsraMellat.Core;

/// <summary>
/// Small deterministic daily simulation slice. This is a foundation, not a complete economy.
/// </summary>
public sealed class SimulationEngine
{
    public void AdvanceOneDay(WorldState world)
    {
        ArgumentNullException.ThrowIfNull(world);

        // A simple market-clearing price signal. Full production/consumption flows
        // will replace this prototype in the next economy milestone.
        foreach (var good in world.Goods.OrderBy(g => g.Id, StringComparer.Ordinal))
        {
            if (good.BasePrice <= 0m)
                throw new InvalidOperationException($"Good '{good.Id}' must have a positive base price.");

            var imbalance = good.Demand - good.Supply;
            var pressure = imbalance / Math.Max(1m, good.Supply + good.Demand);
            var change = Math.Clamp(pressure * 0.05m, -0.05m, 0.05m);
            good.Price = Math.Max(good.BasePrice * 0.1m, good.Price * (1m + change));
        }

        foreach (var country in world.Countries.OrderBy(c => c.Id, StringComparer.Ordinal))
        {
            var population = country.Provinces.SelectMany(p => p.Pops);
            decimal taxIncome = 0m;

            foreach (var pop in population.OrderBy(p => p.Id, StringComparer.Ordinal))
            {
                var employed = Math.Clamp(pop.EmploymentRate, 0m, 1m);
                var income = pop.Size * pop.DailyWage * employed;
                pop.Cash += income;
                taxIncome += income * Math.Clamp(country.TaxRate, 0m, 1m);

                var unmetNeeds = 1m - Math.Clamp(pop.NeedsFulfilled, 0m, 1m);
                pop.Militancy = Math.Clamp(pop.Militancy + unmetNeeds * 0.002m, 0m, 10m);
                pop.Militancy = Math.Clamp(pop.Militancy - 0.0005m, 0m, 10m);
            }

            country.Treasury += taxIncome;
        }

        world.Tick++;
    }
}
