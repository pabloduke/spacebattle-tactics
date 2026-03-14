using SFML.System;
using SpaceBattle.Grid;

namespace SpaceBattle.Combat;

public static class LineOfSight
{
    /// <summary>Bresenham line walk. Returns true if no asteroids block the path.</summary>
    public static bool HasLoS(BattleGrid grid, Vector2i from, Vector2i to)
    {
        foreach (var cell in WalkLine(from, to))
        {
            if (cell == from || cell == to) continue;
            if (grid.IsInBounds(cell) && grid.GetCell(cell).IsAsteroid) return false;
        }
        return true;
    }

    public static IEnumerable<Vector2i> WalkLine(Vector2i from, Vector2i to)
    {
        int x0 = from.X, y0 = from.Y;
        int x1 = to.X, y1 = to.Y;
        int dx = Math.Abs(x1 - x0), dy = Math.Abs(y1 - y0);
        int sx = x0 < x1 ? 1 : -1, sy = y0 < y1 ? 1 : -1;
        int err = dx - dy;

        while (true)
        {
            yield return new Vector2i(x0, y0);
            if (x0 == x1 && y0 == y1) break;
            int e2 = 2 * err;
            if (e2 > -dy) { err -= dy; x0 += sx; }
            if (e2 < dx)  { err += dx; y0 += sy; }
        }
    }
}
