# Cascade Slot Simulator

High-performance Monte Carlo simulator for cascade slot games.

## Features

- **7 Symbols**: 3 high-pay, 4 low-pay
- **6×6 Grid**: Cluster pays with 4-way connectivity
- **Cascades**: Multipliers 1x → 2x → 3x → 5x → 10x
- **Fast**: 50K+ spins/second
- **Clean Code**: Modern C# with records and nullable reference types

## Quick Start

```bash
dotnet run
```

Select simulation size and view results.

## Configuration

Edit `GameConfig.cs` to adjust:
- Grid size
- Symbol weights
- Paytable tiers
- Minimum cluster size

## Output

- RTP percentage
- Hit frequency
- Cascade distribution
- Multiplier usage
- Symbol contributions
- Performance metrics
