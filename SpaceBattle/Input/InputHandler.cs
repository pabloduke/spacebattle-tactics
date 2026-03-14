using SFML.Window;
using SpaceBattle.Rendering;
using SpaceBattle.States;

namespace SpaceBattle.Input;

public class InputHandler
{
    private readonly Core.Game _game;
    private readonly Renderer _renderer;

    public InputHandler(Core.Game game, Renderer renderer)
    {
        _game = game;
        _renderer = renderer;

        _renderer.Window.Closed             += (_, _) => _renderer.Window.Close();
        _renderer.Window.MouseButtonPressed += OnMousePressed;
        _renderer.Window.KeyPressed         += OnKeyPressed;
    }

    private void OnMousePressed(object? sender, MouseButtonEventArgs e)
    {
        if (e.Button != Mouse.Button.Left) return;

        var state = _game.CurrentState;

        switch (state)
        {
            case MainMenuState menu:
                menu.StartBattle();
                break;

            case VictoryState victory:
                victory.PlayAgain();
                break;

            case PlayerTurnState player:
                HandlePlayerClick(player, e.Position.X, e.Position.Y);
                break;
        }
    }

    private void HandlePlayerClick(PlayerTurnState player, int screenX, int screenY)
    {
        // Check if click is in the UI panel (End Turn button)
        if (screenX >= Renderer.GridAreaW)
        {
            int panelX = screenX - Renderer.GridAreaW;
            if (_renderer.UiPanel.IsEndTurnButton(panelX, screenY))
            {
                player.EndTurn();
                return;
            }
            return;
        }

        var gridPos = _renderer.ScreenToGrid(screenX, screenY);
        if (gridPos.X < 0) return;

        player.HandleCellClick(gridPos);
    }

    private void OnKeyPressed(object? sender, KeyEventArgs e)
    {
        switch (e.Code)
        {
            case Keyboard.Key.Escape:
                if (_game.CurrentState is PlayerTurnState pt)
                    pt.Deselect();
                else
                    _renderer.Window.Close();
                break;

            case Keyboard.Key.E:
                if (_game.CurrentState is PlayerTurnState p)
                    p.EndTurn();
                break;
        }
    }
}
