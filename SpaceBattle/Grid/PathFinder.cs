using SFML.System;
using SpaceBattle.Entities;

namespace SpaceBattle.Grid;

public static class PathFinder
{
    /// <summary>BFS flood-fill returning all cells reachable within <paramref name="range"/> steps.</summary>
    public static HashSet<Vector2i> GetReachableCells(BattleGrid grid, Vector2i origin, int range, Team moverTeam)
    {
        var reachable = new HashSet<Vector2i>();
        var visited = new Dictionary<Vector2i, int>(); // pos → cost
        var queue = new Queue<(Vector2i pos, int cost)>();
        queue.Enqueue((origin, 0));
        visited[origin] = 0;

        while (queue.Count > 0)
        {
            var (pos, cost) = queue.Dequeue();
            if (cost > 0) reachable.Add(pos);

            if (cost >= range) continue;

            foreach (var neighbor in GetNeighbors(grid, pos))
            {
                if (visited.TryGetValue(neighbor, out int prev) && prev <= cost + 1) continue;

                // Can pass through cells, but not land on occupied/asteroid
                var cell = grid.GetCell(neighbor);
                if (cell.IsAsteroid) continue;
                // If occupied by enemy, can't pass through either
                if (cell.OccupyingShip is { } occupant && occupant.Owner != moverTeam) continue;

                visited[neighbor] = cost + 1;
                queue.Enqueue((neighbor, cost + 1));
            }
        }

        // Remove origin itself — ship is already there
        reachable.Remove(origin);
        return reachable;
    }

    /// <summary>Returns cells in weapon range (Chebyshev distance) from <paramref name="origin"/>.</summary>
    public static HashSet<Vector2i> GetAttackRange(BattleGrid grid, Vector2i origin, int minRange, int maxRange)
    {
        var result = new HashSet<Vector2i>();
        for (int x = 0; x < grid.Width; x++)
            for (int y = 0; y < grid.Height; y++)
            {
                var pos = new Vector2i(x, y);
                int dist = grid.ChebyshevDistance(origin, pos);
                if (dist >= minRange && dist <= maxRange)
                    result.Add(pos);
            }
        return result;
    }

    private static IEnumerable<Vector2i> GetNeighbors(BattleGrid grid, Vector2i pos)
    {
        int[] dx = { -1, 0, 1, -1, 1, -1, 0, 1 };
        int[] dy = { -1, -1, -1, 0, 0, 1, 1, 1 };
        for (int i = 0; i < 8; i++)
        {
            var n = new Vector2i(pos.X + dx[i], pos.Y + dy[i]);
            if (grid.IsInBounds(n)) yield return n;
        }
    }
}
