namespace CascadeSlot;

public record Cluster(Symbol Symbol, List<(int row, int col)> Positions);

public record CascadeResult(int Number, int Multiplier, List<Cluster> Clusters, decimal Win);

public record SpinResult(decimal TotalWin, int CascadeCount, List<CascadeResult> Cascades);

/// <summary>
/// High-performance slot engine with cascade mechanics
/// </summary>
public class SlotEngine
{
    private readonly GameConfig _config;
    private readonly Random _rng;
    private readonly Symbol?[,] _grid;
    
    // Multiplier progression: 1x → 2x → 3x → 5x → 10x
    private static readonly int[] Multipliers = { 1, 2, 3, 5, 10 };
    
    public SlotEngine(GameConfig config, Random? rng = null)
    {
        _config = config;
        _rng = rng ?? new Random();
        _grid = new Symbol?[config.GridSize, config.GridSize];
    }
    
    /// <summary>
    /// Execute a complete spin with all cascades
    /// </summary>
    public SpinResult Spin()
    {
        // Generate initial grid
        FillGrid();
        
        var cascades = new List<CascadeResult>();
        decimal totalWin = 0m;
        int cascadeNum = 0;
        
        while (true)
        {
            // Find winning clusters
            var clusters = FindClusters();
            
            if (clusters.Count == 0)
                break;
            
            // Calculate win with current multiplier
            int multiplier = GetMultiplier(cascadeNum);
            decimal cascadeWin = 0m;
            
            foreach (var cluster in clusters)
            {
                decimal payout = _config.GetPayout(cluster.Symbol.Id, cluster.Positions.Count);
                cascadeWin += payout;
            }
            
            cascadeWin *= multiplier;
            totalWin += cascadeWin;
            
            cascades.Add(new CascadeResult(cascadeNum + 1, multiplier, clusters, cascadeWin));
            
            // Remove winning symbols
            RemoveSymbols(clusters);
            
            // Apply gravity
            ApplyGravity();
            
            // Fill empty positions
            FillEmptySpaces();
            
            cascadeNum++;
            
            // Safety limit
            if (cascadeNum > 50)
                break;
        }
        
        return new SpinResult(totalWin, cascadeNum, cascades);
    }
    
    private void FillGrid()
    {
        for (int r = 0; r < _config.GridSize; r++)
        {
            for (int c = 0; c < _config.GridSize; c++)
            {
                _grid[r, c] = _config.GetRandomSymbol(_rng);
            }
        }
    }
    
    private void FillEmptySpaces()
    {
        for (int r = 0; r < _config.GridSize; r++)
        {
            for (int c = 0; c < _config.GridSize; c++)
            {
                if (_grid[r, c] == null)
                {
                    _grid[r, c] = _config.GetRandomSymbol(_rng);
                }
            }
        }
    }
    
    private List<Cluster> FindClusters()
    {
        var visited = new bool[_config.GridSize, _config.GridSize];
        var clusters = new List<Cluster>();
        
        for (int r = 0; r < _config.GridSize; r++)
        {
            for (int c = 0; c < _config.GridSize; c++)
            {
                if (!visited[r, c] && _grid[r, c] != null)
                {
                    var cluster = FloodFill(r, c, visited);
                    
                    if (cluster.Positions.Count >= _config.MinClusterSize)
                    {
                        clusters.Add(cluster);
                    }
                }
            }
        }
        
        return clusters;
    }
    
    private Cluster FloodFill(int startR, int startC, bool[,] visited)
    {
        var symbol = _grid[startR, startC]!;
        var positions = new List<(int, int)>();
        var stack = new Stack<(int r, int c)>();
        
        stack.Push((startR, startC));
        
        while (stack.Count > 0)
        {
            var (r, c) = stack.Pop();
            
            // Out of bounds or already visited
            if (r < 0 || r >= _config.GridSize || c < 0 || c >= _config.GridSize || visited[r, c])
                continue;
            
            // Different symbol or null
            if (_grid[r, c] == null || _grid[r, c]!.Id != symbol.Id)
                continue;
            
            visited[r, c] = true;
            positions.Add((r, c));
            
            // Check 4 directions (no diagonals)
            stack.Push((r - 1, c)); // Up
            stack.Push((r + 1, c)); // Down
            stack.Push((r, c - 1)); // Left
            stack.Push((r, c + 1)); // Right
        }
        
        return new Cluster(symbol, positions);
    }
    
    private void RemoveSymbols(List<Cluster> clusters)
    {
        foreach (var cluster in clusters)
        {
            foreach (var (r, c) in cluster.Positions)
            {
                _grid[r, c] = null;
            }
        }
    }
    
    private void ApplyGravity()
    {
        for (int c = 0; c < _config.GridSize; c++)
        {
            int writePos = _config.GridSize - 1;
            
            // Start from bottom, collect non-null symbols
            for (int r = _config.GridSize - 1; r >= 0; r--)
            {
                if (_grid[r, c] != null)
                {
                    if (r != writePos)
                    {
                        _grid[writePos, c] = _grid[r, c];
                        _grid[r, c] = null;
                    }
                    writePos--;
                }
            }
        }
    }
    
    private static int GetMultiplier(int cascadeNumber)
    {
        return cascadeNumber < Multipliers.Length 
            ? Multipliers[cascadeNumber] 
            : Multipliers[^1];
    }
}
