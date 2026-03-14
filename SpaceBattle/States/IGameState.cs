using SpaceBattle.Rendering;

namespace SpaceBattle.States;

public interface IGameState
{
    void Enter();
    void Update(float dt);
    void Draw(Renderer renderer);
    void Exit();
}
