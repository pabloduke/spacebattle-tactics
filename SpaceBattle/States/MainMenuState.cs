using SpaceBattle.Rendering;

namespace SpaceBattle.States;

public class MainMenuState : IGameState
{
    private readonly Core.Game _game;

    public MainMenuState(Core.Game game) => _game = game;

    public void Enter()  { }
    public void Update(float dt) { }
    public void Exit()   { }

    public void Draw(Renderer renderer)
    {
        renderer.DrawMainMenu();
    }

    public void StartBattle() => _game.ChangeState(new BattleState(_game));
}
