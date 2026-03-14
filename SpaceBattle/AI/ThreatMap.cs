using SFML.System;
using SpaceBattle.Entities;
using SpaceBattle.Grid;

namespace SpaceBattle.AI;

public class ThreatMap
{
    private readonly float[,] _scores;
    private readonly int _width, _height;

    public ThreatMap(BattleGrid grid)
    {
        _width = grid.Width;
        _height = grid.Height;
        _scores = new float[_width, _height];
        Compute(grid);
    }

    public float this[Vector2i pos] => IsValid(pos) ? _scores[pos.X, pos.Y] : 0f;

    private bool IsValid(Vector2i p) => p.X >= 0 && p.X < _width && p.Y >= 0 && p.Y < _height;

    private void Compute(BattleGrid grid)
    {
        foreach (var playerShip in grid.GetShips(Team.Player))
        {
            if (!playerShip.IsAlive) continue;
            // Spread threat from each player ship with falloff
            for (int x = 0; x < _width; x++)
                for (int y = 0; y < _height; y++)
                {
                    int dist = grid.ChebyshevDistance(new Vector2i(x, y), playerShip.GridPosition);
                    float weaponRange = playerShip.Weapons.Max(w => w.MaxRange);
                    if (dist <= weaponRange)
                        _scores[x, y] += (weaponRange - dist + 1f) * (1f - playerShip.HullPercent * 0.5f);
                }
        }
    }
}
