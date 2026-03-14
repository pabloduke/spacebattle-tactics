using SpaceBattle.Rendering;

namespace SpaceBattle.States;

public class VictoryState : IGameState
{
    private readonly Core.Game _game;
    public string Message { get; }

    public VictoryState(Core.Game game, string message)
    {
        _game = game;
        Message = message;
    }

    public void Enter()  { }
    public void Update(float dt) { }
    public void Exit()   { }

    public void Draw(Renderer renderer) => renderer.DrawVictory(this);

    public void PlayAgain() => _game.ChangeState(new BattleState(_game));
    public void MainMenu()  => _game.ChangeState(new MainMenuState(_game));
}
