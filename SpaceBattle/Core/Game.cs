using SFML.System;
using SpaceBattle.Input;
using SpaceBattle.Rendering;
using SpaceBattle.States;

namespace SpaceBattle.Core;

public class Game
{
    public Renderer Renderer { get; }
    private readonly Stack<IGameState> _stateStack = new();
    private readonly InputHandler _input;

    public IGameState? CurrentState => _stateStack.Count > 0 ? _stateStack.Peek() : null;

    public Game()
    {
        Renderer = new Renderer();
        _input = new InputHandler(this, Renderer);
    }

    public void Run()
    {
        PushState(new MainMenuState(this));

        var clock = new Clock();
        while (Renderer.Window.IsOpen)
        {
            float dt = clock.Restart().AsSeconds();
            Renderer.Window.DispatchEvents();

            CurrentState?.Update(dt);
            CurrentState?.Draw(Renderer);
        }
    }

    public void PushState(IGameState state)
    {
        state.Enter();
        _stateStack.Push(state);
    }

    public void PopState()
    {
        if (_stateStack.Count == 0) return;
        var top = _stateStack.Pop();
        top.Exit();
    }

    public void ChangeState(IGameState state)
    {
        while (_stateStack.Count > 0)
        {
            var s = _stateStack.Pop();
            s.Exit();
        }
        state.Enter();
        _stateStack.Push(state);
    }
}
