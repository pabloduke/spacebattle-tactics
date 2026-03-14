using SFML.System;
using SpaceBattle.Entities;

namespace SpaceBattle.Grid;

public class GridCell
{
    public Vector2i Position { get; }
    public bool IsAsteroid { get; set; }
    public bool IsNebula { get; set; }
    public Ship? OccupyingShip { get; set; }

    public GridCell(Vector2i pos) => Position = pos;
}

public class BattleGrid
{
    public int Width { get; }
    public int Height { get; }
    private readonly GridCell[,] _cells;

    public BattleGrid(int width = 20, int height = 20)
    {
        Width = width;
        Height = height;
        _cells = new GridCell[width, height];
        for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
                _cells[x, y] = new GridCell(new Vector2i(x, y));
    }

    public GridCell GetCell(Vector2i pos) => _cells[pos.X, pos.Y];
    public GridCell GetCell(int x, int y) => _cells[x, y];

    public bool IsInBounds(Vector2i pos) =>
        pos.X >= 0 && pos.X < Width && pos.Y >= 0 && pos.Y < Height;

    public bool IsPassable(Vector2i pos) =>
        IsInBounds(pos) && !_cells[pos.X, pos.Y].IsAsteroid && _cells[pos.X, pos.Y].OccupyingShip is null;

    public Ship? GetShipAt(Vector2i pos) =>
        IsInBounds(pos) ? _cells[pos.X, pos.Y].OccupyingShip : null;

    public bool IsOccupied(Vector2i pos) =>
        IsInBounds(pos) && _cells[pos.X, pos.Y].OccupyingShip is not null;

    public void PlaceShip(Ship ship, Vector2i pos)
    {
        if (!IsInBounds(pos)) throw new ArgumentOutOfRangeException(nameof(pos));
        _cells[pos.X, pos.Y].OccupyingShip = ship;
        ship.GridPosition = pos;
    }

    public void MoveShip(Ship ship, Vector2i dest)
    {
        var old = ship.GridPosition;
        if (IsInBounds(old)) _cells[old.X, old.Y].OccupyingShip = null;
        _cells[dest.X, dest.Y].OccupyingShip = ship;
        ship.GridPosition = dest;
    }

    public void RemoveShip(Ship ship)
    {
        var pos = ship.GridPosition;
        if (IsInBounds(pos) && _cells[pos.X, pos.Y].OccupyingShip == ship)
            _cells[pos.X, pos.Y].OccupyingShip = null;
    }

    public IEnumerable<Ship> GetAllShips()
    {
        for (int x = 0; x < Width; x++)
            for (int y = 0; y < Height; y++)
                if (_cells[x, y].OccupyingShip is { } s)
                    yield return s;
    }

    public IEnumerable<Ship> GetShips(Team team) =>
        GetAllShips().Where(s => s.Owner == team);

    public int ManhattanDistance(Vector2i a, Vector2i b) =>
        Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y);

    public int ChebyshevDistance(Vector2i a, Vector2i b) =>
        Math.Max(Math.Abs(a.X - b.X), Math.Abs(a.Y - b.Y));
}
