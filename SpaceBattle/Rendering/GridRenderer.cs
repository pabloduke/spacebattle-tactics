using SFML.Graphics;
using SFML.System;
using SpaceBattle.Grid;
using SpaceBattle.States;

namespace SpaceBattle.Rendering;

public class GridRenderer
{
    private readonly int _cellSize;
    private readonly Font? _font;

    // Pre-built vertex array for the static grid lines
    private readonly VertexArray _gridLines;

    public GridRenderer(int cellSize, Font? font)
    {
        _cellSize = cellSize;
        _font = font;
        _gridLines = BuildGridLines();
    }

    private VertexArray BuildGridLines()
    {
        int cols = 20, rows = 20;
        var va = new VertexArray(PrimitiveType.Lines);
        var lineColor = new Color(40, 60, 80);

        for (int x = 0; x <= cols; x++)
        {
            va.Append(new Vertex(new Vector2f(x * _cellSize, 0), lineColor));
            va.Append(new Vertex(new Vector2f(x * _cellSize, rows * _cellSize), lineColor));
        }
        for (int y = 0; y <= rows; y++)
        {
            va.Append(new Vertex(new Vector2f(0, y * _cellSize), lineColor));
            va.Append(new Vertex(new Vector2f(cols * _cellSize, y * _cellSize), lineColor));
        }
        return va;
    }

    public void Draw(IRenderTarget target, BattleGrid grid, PlayerTurnState? playerState)
    {
        // Background
        using var bg = new RectangleShape(new Vector2f(grid.Width * _cellSize, grid.Height * _cellSize));
        bg.FillColor = new Color(8, 12, 28);
        target.Draw(bg);

        // Terrain (asteroids / nebulae)
        DrawTerrain(target, grid);

        // Movement range highlight (blue)
        if (playerState?.MoveRange is { Count: > 0 } moveRange)
            DrawHighlights(target, moveRange, new Color(50, 80, 200, 100));

        // Attack range highlight (red)
        if (playerState?.AttackRange is { Count: > 0 } atkRange)
            DrawHighlights(target, atkRange, new Color(200, 50, 50, 100));

        // Grid lines on top
        target.Draw(_gridLines);
    }

    private void DrawTerrain(IRenderTarget target, BattleGrid grid)
    {
        using var cell = new RectangleShape(new Vector2f(_cellSize - 1, _cellSize - 1));

        for (int x = 0; x < grid.Width; x++)
            for (int y = 0; y < grid.Height; y++)
            {
                var c = grid.GetCell(x, y);
                if (c.IsAsteroid)
                {
                    cell.FillColor = new Color(60, 50, 40);
                    cell.Position = new Vector2f(x * _cellSize + 1, y * _cellSize + 1);
                    target.Draw(cell);
                }
                else if (c.IsNebula)
                {
                    cell.FillColor = new Color(30, 20, 60, 180);
                    cell.Position = new Vector2f(x * _cellSize + 1, y * _cellSize + 1);
                    target.Draw(cell);
                }
            }
    }

    private void DrawHighlights(IRenderTarget target, IEnumerable<Vector2i> cells, Color color)
    {
        using var rect = new RectangleShape(new Vector2f(_cellSize - 1, _cellSize - 1));
        rect.FillColor = color;
        foreach (var pos in cells)
        {
            rect.Position = new Vector2f(pos.X * _cellSize + 1, pos.Y * _cellSize + 1);
            target.Draw(rect);
        }
    }
}
