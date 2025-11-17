namespace CascadeSlot;

/// <summary>
/// Represents a symbol type on the reels
/// </summary>
public class Symbol
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public required int Weight { get; init; }
    public required bool IsHighPay { get; init; }
    
    public override string ToString() => Id;
}

/// <summary>
/// Payout for a specific cluster size
/// </summary>
public record PayoutTier(int MinSize, decimal Payout);

/// <summary>
/// Complete game configuration
/// </summary>
public class GameConfig
{
    public int GridSize { get; init; } = 6;
    public int MinClusterSize { get; init; } = 5;
    public List<Symbol> Symbols { get; init; } = new();
    public Dictionary<string, List<PayoutTier>> Paytable { get; init; } = new();
    
    private int _totalWeight;
    
    public void Initialize()
    {
        _totalWeight = Symbols.Sum(s => s.Weight);
    }
    
    public Symbol GetRandomSymbol(Random rng)
    {
        int value = rng.Next(_totalWeight);
        int cumulative = 0;
        
        foreach (var symbol in Symbols)
        {
            cumulative += symbol.Weight;
            if (value < cumulative)
                return symbol;
        }
        
        return Symbols[^1];
    }
    
    public decimal GetPayout(string symbolId, int clusterSize)
    {
        if (!Paytable.TryGetValue(symbolId, out var tiers))
            return 0m;
        
        // Find highest tier that cluster qualifies for
        for (int i = tiers.Count - 1; i >= 0; i--)
        {
            if (clusterSize >= tiers[i].MinSize)
                return tiers[i].Payout;
        }
        
        return 0m;
    }
    
    /// <summary>
    /// Creates optimized 7-symbol configuration
    /// 3 high-pay, 4 low-pay symbols
    /// </summary>
    public static GameConfig Create7SymbolGame()
    {
        var config = new GameConfig
        {
            GridSize = 6,
            MinClusterSize = 5
        };
        
        // 6 symbols: 3 high-pay, 3 low-pay
        // Weights tuned for ~96% RTP
        config.Symbols.AddRange(new[]
        {
            new Symbol { Id = "H1", Name = "Diamond", Weight = 5, IsHighPay = true },
            new Symbol { Id = "H2", Name = "Ruby", Weight = 10, IsHighPay = true },
            new Symbol { Id = "H3", Name = "Emerald", Weight = 20, IsHighPay = true },
            new Symbol { Id = "L1", Name = "Gold", Weight = 20, IsHighPay = false },
            new Symbol { Id = "L2", Name = "Silver", Weight = 30, IsHighPay = false },
            new Symbol { Id = "L3", Name = "Bronze", Weight = 34, IsHighPay = false },
        });
        
        // Paytable with aggressive scaling for high volatility
        config.Paytable["H1"] = new List<PayoutTier>
        {
            new(20, 1000.0m),
            new(15, 500.0m),
            new(12, 100.0m),
            new(10, 50.0m),
            new(8, 10.0m),
            new(7, 5.0m),
            new(6, 2.5m),
            new(5, 1.2m)
        };
        
        config.Paytable["H2"] = new List<PayoutTier>
        {
            new(20, 500.0m),
            new(15, 250.0m),
            new(12, 100.0m),
            new(10, 50.0m),
            new(8, 8.0m),
            new(7, 4.0m),
            new(6, 2.0m),
            new(5, 1.0m)
        };
        
        config.Paytable["H3"] = new List<PayoutTier>
        {
            new(20, 300.0m),
            new(15, 100.0m),
            new(12, 50.0m),
            new(10, 15.0m),
            new(8, 6.0m),
            new(7, 3.0m),
            new(6, 2.0m),
            new(5, 1.0m)
        };
        
        config.Paytable["L1"] = new List<PayoutTier>
        {
            new(20, 80.0m),
            new(15, 30.0m),
            new(12, 12.0m),
            new(10, 5.0m),
            new(8, 2.5m),
            new(7, 2.0m),
            new(6, 1.0m),
            new(5, 0.5m)
        };
        
        config.Paytable["L2"] = new List<PayoutTier>
        {
            new(20, 60.0m),
            new(15, 25.0m),
            new(12, 10.0m),
            new(10, 4.0m),
            new(8, 2.0m),
            new(7, 1.0m),
            new(6, 0.6m),
            new(5, 0.5m)
        };
        
        config.Paytable["L3"] = new List<PayoutTier>
        {
            new(20, 50.0m),
            new(15, 20.0m),
            new(12, 8.0m),
            new(10, 3.0m),
            new(8, 1.5m),
            new(7, 0.8m),
            new(6, 0.6m),
            new(5, 0.5m)
        };
        
        config.Paytable["L4"] = new List<PayoutTier>
        {
            new(20, 40.0m),
            new(15, 15.0m),
            new(12, 6.0m),
            new(10, 2.5m),
            new(8, 1.2m),
            new(7, 0.8m),
            new(6, 0.6m),
            new(5, 0.5m)
        };
        
        config.Initialize();
        return config;
    }
    
    public void PrintConfig()
    {
        Console.WriteLine("\n=== GAME CONFIGURATION ===");
        Console.WriteLine($"Grid: {GridSize}×{GridSize}");
        Console.WriteLine($"Min Cluster: {MinClusterSize} symbols");
        Console.WriteLine($"Total Symbols: {Symbols.Count}");
        
        Console.WriteLine("\nSymbol Distribution:");
        int totalWeight = Symbols.Sum(s => s.Weight);
        foreach (var symbol in Symbols)
        {
            double prob = (double)symbol.Weight / totalWeight * 100;
            string type = symbol.IsHighPay ? "HIGH" : "LOW";
            Console.WriteLine($"  {symbol.Id} ({symbol.Name}): {prob:F2}% [{type}]");
        }
        
        Console.WriteLine("\nPaytable Sample (H1):");
        foreach (var tier in Paytable["H1"])
        {
            Console.WriteLine($"  {tier.MinSize}+ symbols = {tier.Payout}x");
        }
        Console.WriteLine();
    }
}
