using System.Diagnostics;

namespace CascadeSlot;

public class SimulationStats
{
    public long TotalSpins { get; set; }
    public decimal TotalWagered { get; set; }
    public decimal TotalReturned { get; set; }
    public decimal RTP => TotalWagered > 0 ? (TotalReturned / TotalWagered) * 100 : 0;
    
    public long WinningSpins { get; set; }
    public double HitFrequency => TotalSpins > 0 ? (double)WinningSpins / TotalSpins * 100 : 0;
    
    public decimal MaxWin { get; set; }
    public decimal TotalWinAmount { get; set; }
    public decimal AvgWin => WinningSpins > 0 ? TotalWinAmount / WinningSpins : 0;
    
    public Dictionary<int, long> CascadeDistribution { get; } = new();
    public Dictionary<int, long> MultiplierHits { get; } = new();
    public Dictionary<string, long> SymbolWins { get; } = new();
    
    public TimeSpan Duration { get; set; }
    public long SpinsPerSecond => Duration.TotalSeconds > 0 ? (long)(TotalSpins / Duration.TotalSeconds) : 0;
}

public class Simulator
{
    private readonly GameConfig _config;
    private readonly Random _rng;
    
    public Simulator(GameConfig config, int? seed = null)
    {
        _config = config;
        _rng = seed.HasValue ? new Random(seed.Value) : new Random();
    }
    
    public SimulationStats Run(long numSpins, bool showProgress = true)
    {
        var stats = new SimulationStats
        {
            TotalSpins = numSpins,
            TotalWagered = numSpins
        };
        
        var engine = new SlotEngine(_config, _rng);
        var sw = Stopwatch.StartNew();
        
        long progressInterval = Math.Max(1, numSpins / 100);
        
        for (long spin = 0; spin < numSpins; spin++)
        {
            var result = engine.Spin();
            
            stats.TotalReturned += result.TotalWin;
            
            // Track cascade distribution
            if (!stats.CascadeDistribution.ContainsKey(result.CascadeCount))
                stats.CascadeDistribution[result.CascadeCount] = 0;
            stats.CascadeDistribution[result.CascadeCount]++;
            
            if (result.TotalWin > 0)
            {
                stats.WinningSpins++;
                stats.TotalWinAmount += result.TotalWin;
                
                if (result.TotalWin > stats.MaxWin)
                    stats.MaxWin = result.TotalWin;
                
                // Track multiplier and symbol stats
                foreach (var cascade in result.Cascades)
                {
                    if (!stats.MultiplierHits.ContainsKey(cascade.Multiplier))
                        stats.MultiplierHits[cascade.Multiplier] = 0;
                    stats.MultiplierHits[cascade.Multiplier]++;
                    
                    foreach (var cluster in cascade.Clusters)
                    {
                        string id = cluster.Symbol.Id;
                        if (!stats.SymbolWins.ContainsKey(id))
                            stats.SymbolWins[id] = 0;
                        stats.SymbolWins[id]++;
                    }
                }
            }
            
            if (showProgress && (spin + 1) % progressInterval == 0)
            {
                double pct = (double)(spin + 1) / numSpins * 100;
                decimal currentRTP = (stats.TotalReturned / (spin + 1)) * 100;
                Console.Write($"\rProgress: {pct:F1}% | RTP: {currentRTP:F2}% | Spins: {spin + 1:N0}");
            }
        }
        
        sw.Stop();
        stats.Duration = sw.Elapsed;
        
        if (showProgress)
            Console.WriteLine();
        
        return stats;
    }
    
    public static void PrintStats(SimulationStats stats)
    {
        Console.WriteLine("\n╔═══════════════════════════════════════════════════════════╗");
        Console.WriteLine("║                  SIMULATION RESULTS                       ║");
        Console.WriteLine("╚═══════════════════════════════════════════════════════════╝");
        
        Console.WriteLine($"\nTotal Spins:        {stats.TotalSpins:N0}");
        Console.WriteLine($"Total Wagered:      {stats.TotalWagered:N2}");
        Console.WriteLine($"Total Returned:     {stats.TotalReturned:N2}");
        Console.WriteLine($"RTP:                {stats.RTP:F4}%");
        Console.WriteLine($"Hit Frequency:      {stats.HitFrequency:F2}%");
        Console.WriteLine($"Average Win:        {stats.AvgWin:F4}x");
        Console.WriteLine($"Max Win:            {stats.MaxWin:F2}x");
        Console.WriteLine($"Execution Time:     {stats.Duration:mm\\:ss\\.fff}");
        Console.WriteLine($"Speed:              {stats.SpinsPerSecond:N0} spins/sec");
        
        Console.WriteLine("\nCascade Distribution:");
        var maxBarLen = 50;
        var maxCount = stats.CascadeDistribution.Values.Max();
        foreach (var kvp in stats.CascadeDistribution.OrderBy(x => x.Key))
        {
            double pct = (double)kvp.Value / stats.TotalSpins * 100;
            int barLen = maxCount > 0 ? (int)(kvp.Value * maxBarLen / maxCount) : 0;
            string bar = new string('█', barLen);
            Console.WriteLine($"  {kvp.Key,2} cascades: {kvp.Value,12:N0} ({pct,6:F2}%) {bar}");
        }
        
        Console.WriteLine("\nMultiplier Hits:");
        var totalMults = stats.MultiplierHits.Values.Sum();
        foreach (var kvp in stats.MultiplierHits.OrderBy(x => x.Key))
        {
            double pct = totalMults > 0 ? (double)kvp.Value / totalMults * 100 : 0;
            Console.WriteLine($"  {kvp.Key,2}x: {kvp.Value,12:N0} ({pct,6:F2}%)");
        }
        
        Console.WriteLine("\nSymbol Contributions:");
        var totalSymWins = stats.SymbolWins.Values.Sum();
        foreach (var kvp in stats.SymbolWins.OrderBy(x => x.Key))
        {
            double pct = totalSymWins > 0 ? (double)kvp.Value / totalSymWins * 100 : 0;
            Console.WriteLine($"  {kvp.Key}: {kvp.Value,12:N0} ({pct,6:F2}%)");
        }
        
        Console.WriteLine();
    }
}
