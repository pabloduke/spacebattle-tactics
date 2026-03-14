using SFML.Graphics;
using SFML.System;
using SpaceBattle.Entities;
using SpaceBattle.States;

namespace SpaceBattle.Rendering;

public class UiPanel
{
    private readonly int _width, _height;
    private readonly Font? _font;
    private string _statusText = string.Empty;

    public UiPanel(int width, int height, Font? font)
    {
        _width = width;
        _height = height;
        _font = font;
    }

    public void SetStatus(string msg) => _statusText = msg;

    public void Draw(IRenderTarget target, BattleState battle, Ship? selected)
    {
        // Panel background
        using var bg = new RectangleShape(new Vector2f(_width, _height));
        bg.FillColor = new Color(15, 20, 40);
        target.Draw(bg);

        // Separator
        using var line = new RectangleShape(new Vector2f(2, _height));
        line.FillColor = new Color(50, 70, 120);
        target.Draw(line);

        if (_font is null) return;

        float y = 12f;

        // Round counter
        DrawText(target, $"Round {battle.Round}", 20, new Color(200, 220, 255), 10, ref y, 8);

        // Status
        DrawText(target, _statusText, 14, new Color(180, 200, 230), 10, ref y, 6);

        y += 10;
        DrawDivider(target, ref y);

        // Selected ship info
        if (selected is not null)
        {
            DrawText(target, selected.Name, 18, new Color(120, 180, 255), 10, ref y, 6);
            DrawText(target, $"Class: {selected.Class}", 14, new Color(160, 180, 210), 10, ref y, 4);
            DrawStatBar(target, "Hull",   selected.HullPercent,   new Color(50, 200, 80),    10, ref y);
            DrawStatBar(target, "Shield", selected.ShieldPercent, new Color(80, 140, 255),   10, ref y);
            DrawText(target, $"Move: {selected.MovesRemaining}/{selected.MovementRange}", 13, new Color(160, 180, 210), 10, ref y, 4);
            y += 6;
            DrawText(target, "Weapons:", 14, new Color(200, 180, 140), 10, ref y, 4);
            foreach (var w in selected.Weapons)
            {
                string ready = w.IsReady ? "■" : "□";
                string label = $"{ready} {w.Type} ({w.MinRange}-{w.MaxRange}) {w.MinDamage}-{w.MaxDamage}dmg";
                DrawText(target, label, 12, w.IsReady ? new Color(180, 220, 180) : new Color(100, 100, 100), 14, ref y, 3);
            }
        }

        y += 10;
        DrawDivider(target, ref y);

        // Combat log
        DrawText(target, "Combat Log:", 14, new Color(200, 180, 140), 10, ref y, 4);
        foreach (var entry in battle.CombatLog)
            DrawText(target, entry, 11, new Color(160, 170, 190), 10, ref y, 2);

        // End Turn button at bottom
        float btnY = _height - 60f;
        using var btn = new RectangleShape(new Vector2f(_width - 20, 40));
        btn.FillColor = new Color(40, 80, 160);
        btn.Position = new Vector2f(10, btnY);
        target.Draw(btn);
        using var btnText = new Text(_font, "End Turn  [E]", 16);
        btnText.FillColor = Color.White;
        var bounds = btnText.GetLocalBounds();
        btnText.Position = new Vector2f((_width - bounds.Width) / 2f, btnY + 10);
        target.Draw(btnText);
    }

    private void DrawText(IRenderTarget target, string text, uint size, Color color, float x, ref float y, float spacing)
    {
        if (_font is null) return;
        using var t = new Text(_font, text, size);
        t.FillColor = color;
        t.Position = new Vector2f(x, y);
        target.Draw(t);
        y += size + spacing;
    }

    private void DrawDivider(IRenderTarget target, ref float y)
    {
        using var line = new RectangleShape(new Vector2f(_width - 20, 1));
        line.FillColor = new Color(50, 70, 120);
        line.Position = new Vector2f(10, y);
        target.Draw(line);
        y += 8;
    }

    private void DrawStatBar(IRenderTarget target, string label, float pct, Color barColor, float x, ref float y)
    {
        if (_font is null) return;
        float barW = _width - 20;
        using var bg = new RectangleShape(new Vector2f(barW, 10));
        bg.FillColor = new Color(30, 30, 50);
        bg.Position = new Vector2f(x, y);
        target.Draw(bg);

        using var fill = new RectangleShape(new Vector2f(barW * Math.Clamp(pct, 0, 1), 10));
        fill.FillColor = barColor;
        fill.Position = new Vector2f(x, y);
        target.Draw(fill);

        using var txt = new Text(_font, label, 10);
        txt.FillColor = Color.White;
        txt.Position = new Vector2f(x + 2, y - 1);
        target.Draw(txt);
        y += 14;
    }

    public bool IsEndTurnButton(int panelX, int panelY)
    {
        float btnY = _height - 60f;
        return panelX >= 10 && panelX <= _width - 10 && panelY >= btnY && panelY <= btnY + 40;
    }
}
