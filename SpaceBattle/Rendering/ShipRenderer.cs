using SFML.Graphics;
using SFML.System;
using SpaceBattle.Entities;
using SpaceBattle.Grid;

namespace SpaceBattle.Rendering;

public class ShipRenderer
{
    private readonly int _cellSize;
    private readonly Font? _font;

    public ShipRenderer(int cellSize, Font? font)
    {
        _cellSize = cellSize;
        _font = font;
    }

    public void Draw(IRenderTarget target, BattleGrid grid)
    {
        foreach (var ship in grid.GetAllShips())
        {
            if (!ship.IsAlive) continue;
            DrawShip(target, ship);
        }
    }

    private void DrawShip(IRenderTarget target, Ship ship)
    {
        float x = ship.GridPosition.X * _cellSize;
        float y = ship.GridPosition.Y * _cellSize;
        float size = _cellSize - 8;
        float cx = x + _cellSize / 2f;
        float cy = y + _cellSize / 2f;

        bool isPlayer = ship.Owner == Team.Player;

        // Ship body — triangle pointing in facing direction
        DrawShipBody(target, cx, cy, size, ship, isPlayer);

        // Shield ring
        if (ship.ShieldPoints > 0)
        {
            using var shield = new CircleShape(size / 2f + 3);
            shield.FillColor = Color.Transparent;
            shield.OutlineThickness = 2f;
            byte alpha = (byte)(80 + (int)(ship.ShieldPercent * 100));
            shield.OutlineColor = isPlayer ? new Color(80, 150, 255, alpha) : new Color(255, 80, 80, alpha);
            shield.Origin = new Vector2f(shield.Radius, shield.Radius);
            shield.Position = new Vector2f(cx, cy);
            target.Draw(shield);
        }

        // Hull bar (4px, below cell)
        float barW = (_cellSize - 4) * ship.HullPercent;
        using var hullBg = new RectangleShape(new Vector2f(_cellSize - 4, 3));
        hullBg.FillColor = new Color(60, 30, 30);
        hullBg.Position = new Vector2f(x + 2, y + _cellSize - 5);
        target.Draw(hullBg);

        using var hullBar = new RectangleShape(new Vector2f(barW, 3));
        hullBar.FillColor = HullColor(ship.HullPercent);
        hullBar.Position = new Vector2f(x + 2, y + _cellSize - 5);
        target.Draw(hullBar);

        // Name label (tiny)
        if (_font is not null)
        {
            using var label = new Text(_font, ship.Name[..Math.Min(3, ship.Name.Length)], 10);
            label.FillColor = isPlayer ? new Color(180, 210, 255) : new Color(255, 180, 180);
            label.Position = new Vector2f(x + 2, y + 1);
            target.Draw(label);
        }
    }

    private void DrawShipBody(IRenderTarget target, float cx, float cy, float size, Ship ship, bool isPlayer)
    {
        // Draw a simple shape based on ship class
        Color bodyColor = isPlayer
            ? (ship.HasFired ? new Color(40, 60, 100) : new Color(80, 140, 255))
            : (ship.HasFired ? new Color(100, 40, 40) : new Color(255, 80, 80));

        float half = size / 2f;

        using var body = ship.Class switch
        {
            ShipClass.Battleship => MakeShape(ShapeType.Pentagon, cx, cy, half, bodyColor),
            ShipClass.Cruiser    => MakeShape(ShapeType.Diamond, cx, cy, half, bodyColor),
            _                    => MakeShape(ShapeType.Triangle, cx, cy, half, bodyColor)
        };

        // Rotate based on facing
        body.Rotation = FacingAngle(ship.Facing);
        target.Draw(body);
    }

    private static Shape MakeShape(ShapeType type, float cx, float cy, float half, Color color)
    {
        Shape s = type switch
        {
            ShapeType.Pentagon => new CircleShape(half, 5),
            ShapeType.Diamond  => new CircleShape(half, 4),
            _                  => new CircleShape(half, 3)
        };
        s.FillColor = color;
        s.Origin = new Vector2f(half, half);
        s.Position = new Vector2f(cx, cy);
        return s;
    }

    private enum ShapeType { Triangle, Diamond, Pentagon }

    private static float FacingAngle(ShipFacing f) => f switch
    {
        ShipFacing.N  => 0f,
        ShipFacing.NE => 45f,
        ShipFacing.E  => 90f,
        ShipFacing.SE => 135f,
        ShipFacing.S  => 180f,
        ShipFacing.SW => 225f,
        ShipFacing.W  => 270f,
        ShipFacing.NW => 315f,
        _             => 0f
    };

    private static Color HullColor(float pct) => pct switch
    {
        > 0.6f => new Color(50, 200, 80),
        > 0.3f => new Color(230, 180, 30),
        _      => new Color(220, 50, 50)
    };
}
