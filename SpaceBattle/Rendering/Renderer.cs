using SFML.Graphics;
using SFML.System;
using SFML.Window;
using SpaceBattle.States;

namespace SpaceBattle.Rendering;

public class Renderer : IDisposable
{
    public RenderWindow Window { get; }
    public UiPanel UiPanel { get; }

    private readonly GridRenderer _gridRenderer;
    private readonly ShipRenderer _shipRenderer;

    private readonly View _gridView;
    private readonly View _uiView;

    // Layout constants
    public const int WindowW = 1280, WindowH = 800;
    public const int GridAreaW = 960, GridAreaH = 800;
    public const int UiPanelW = 320;
    public const int CellSize = 48;   // GridAreaH / 20 = 40, but 48 gives some padding room for 16x16 grid

    private Font? _font;

    public Renderer()
    {
        Window = new RenderWindow(new VideoMode(new Vector2u((uint)WindowW, (uint)WindowH)), "Space Battle", Styles.Close, State.Windowed);
        Window.SetFramerateLimit(60);

        // Two views: grid on the left, UI panel on the right
        _gridView = new View(new FloatRect(new Vector2f(0, 0), new Vector2f(GridAreaW, GridAreaH)));
        _gridView.Viewport = new FloatRect(new Vector2f(0, 0), new Vector2f((float)GridAreaW / WindowW, 1f));

        _uiView = new View(new FloatRect(new Vector2f(0, 0), new Vector2f(UiPanelW, WindowH)));
        _uiView.Viewport = new FloatRect(new Vector2f((float)GridAreaW / WindowW, 0), new Vector2f((float)UiPanelW / WindowW, 1f));

        _font = LoadFont();
        _gridRenderer = new GridRenderer(CellSize, _font);
        _shipRenderer = new ShipRenderer(CellSize, _font);
        UiPanel = new UiPanel(UiPanelW, WindowH, _font);
    }

    private Font? LoadFont()
    {
        // Try system fonts, fall back gracefully
        string[] candidates = [
            "/usr/share/fonts/TTF/DejaVuSans.ttf",
            "/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf",
            "/usr/share/fonts/TTF/Arial.ttf",
            "/usr/share/fonts/liberation/LiberationSans-Regular.ttf",
            "/usr/share/fonts/truetype/liberation/LiberationSans-Regular.ttf"
        ];
        foreach (var path in candidates)
            if (File.Exists(path)) return new Font(path);
        return null;
    }

    public void DrawMainMenu()
    {
        Window.Clear(new Color(10, 10, 30));
        if (_font is not null)
        {
            DrawCenteredText("SPACE BATTLE", 48, new Color(200, 220, 255), WindowH / 2 - 60);
            DrawCenteredText("Click anywhere to start", 24, new Color(150, 150, 200), WindowH / 2 + 20);
            DrawCenteredText("ESC to quit", 18, new Color(100, 100, 150), WindowH / 2 + 70);
        }
        Window.Display();
    }

    public void DrawVictory(VictoryState state)
    {
        Window.Clear(new Color(10, 10, 30));
        if (_font is not null)
        {
            DrawCenteredText(state.Message, 36, new Color(255, 230, 100), WindowH / 2 - 60);
            DrawCenteredText("Click to play again  |  ESC for menu", 22, new Color(150, 180, 220), WindowH / 2 + 40);
        }
        Window.Display();
    }

    public void DrawBattle(States.BattleState battle, States.PlayerTurnState? playerState)
    {
        Window.Clear(new Color(5, 8, 20));

        // Grid area
        Window.SetView(_gridView);
        _gridRenderer.Draw(Window, battle.Grid, playerState);
        _shipRenderer.Draw(Window, battle.Grid);

        // UI panel
        Window.SetView(_uiView);
        UiPanel.Draw(Window, battle, playerState?.SelectedShip);

        Window.Display();
    }

    private void DrawCenteredText(string text, uint size, Color color, float y)
    {
        if (_font is null) return;
        using var t = new Text(_font, text, size);
        t.FillColor = color;
        var bounds = t.GetLocalBounds();
        t.Position = new Vector2f((WindowW - bounds.Width) / 2f, y);
        Window.SetView(Window.DefaultView);
        Window.Draw(t);
    }

    public Vector2i ScreenToGrid(int screenX, int screenY)
    {
        // screenX is relative to entire window; grid occupies left GridAreaW pixels
        if (screenX >= GridAreaW) return new Vector2i(-1, -1);
        return new Vector2i(screenX / CellSize, screenY / CellSize);
    }

    public void Dispose()
    {
        Window.Dispose();
        _font?.Dispose();
    }
}
