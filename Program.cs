namespace CascadeSlot;

class Program
{
    static void Main()
    {
        Console.WriteLine("╔═══════════════════════════════════════════════════════════╗");
        Console.WriteLine("║           CASCADE SLOT - MONTE CARLO SIMULATOR           ║");
        Console.WriteLine("╚═══════════════════════════════════════════════════════════╝");
        
        // Create 7-symbol game configuration
        var config = GameConfig.Create7SymbolGame();
        config.PrintConfig();
        
        // Get simulation size
        Console.WriteLine("Select simulation size:");
        Console.WriteLine("  1. Quick (100K spins) - ~2 sec");
        Console.WriteLine("  2. Standard (1M spins) - ~15 sec");
        Console.WriteLine("  3. Full (10M spins) - ~2 min");
        Console.WriteLine("  4. Custom");
        Console.Write("\nChoice [2]: ");
        
        long numSpins = Console.ReadLine()?.Trim() switch
        {
            "1" => 100_000L,
            "3" => 10_000_000L,
            "4" => GetCustomSpins(),
            _ => 1_000_000L
        };
        
        // Run simulation
        Console.WriteLine($"\nRunning {numSpins:N0} spins...\n");
        var simulator = new Simulator(config, seed: 42);
        var stats = simulator.Run(numSpins, showProgress: true);
        
        // Print results
        Simulator.PrintStats(stats);
        
        // Demo single spin
        Console.WriteLine("═══════════════════════════════════════════════════════════");
        DemoSpin(config);
        
        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
    
    static long GetCustomSpins()
    {
        Console.Write("Enter number of spins: ");
        if (long.TryParse(Console.ReadLine(), out long n) && n > 0)
            return n;
        return 1_000_000L;
    }
    
    static void DemoSpin(GameConfig config)
    {
        Console.WriteLine("\n=== EXAMPLE SPIN ===\n");
        
        var engine = new SlotEngine(config, new Random(123));
        var result = engine.Spin();
        
        if (result.CascadeCount == 0)
        {
            Console.WriteLine("No wins on this spin.");
            return;
        }
        
        Console.WriteLine($"Total Cascades: {result.CascadeCount}");
        Console.WriteLine($"Total Win: {result.TotalWin:F4}x\n");
        
        foreach (var cascade in result.Cascades)
        {
            Console.WriteLine($"Cascade {cascade.Number} (Multiplier: {cascade.Multiplier}x)");
            foreach (var cluster in cascade.Clusters)
            {
                decimal pay = config.GetPayout(cluster.Symbol.Id, cluster.Positions.Count);
                Console.WriteLine($"  {cluster.Symbol.Id}: {cluster.Positions.Count} symbols = {pay:F2}x");
            }
            Console.WriteLine($"  Cascade Win: {cascade.Win:F4}x\n");
        }
    }
}
