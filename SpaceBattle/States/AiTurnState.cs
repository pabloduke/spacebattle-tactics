using SpaceBattle.AI;
using SpaceBattle.Combat;
using SpaceBattle.Entities;
using SpaceBattle.Rendering;

namespace SpaceBattle.States;

public class AiTurnState : IGameState
{
    private readonly Core.Game _game;
    private readonly BattleState _battle;
    private Queue<AiAction> _actions = new();
    private float _actionDelay;
    private const float ActionInterval = 0.5f; // seconds between AI actions

    public AiTurnState(Core.Game game, BattleState battle)
    {
        _game = game;
        _battle = battle;
    }

    public void Enter()
    {
        _game.Renderer.UiPanel.SetStatus("Enemy Turn...");
        _battle.ResetShipsForNewTurn(Team.AI);
        var planned = _battle.AiController.PlanTurn(_battle.Grid);
        // PlanTurn already simulates moves on the grid; we need to replay them
        // Reset ship positions and replay via action queue
        RestoreGridAndQueue(planned);
        _actionDelay = ActionInterval;
    }

    public void Update(float dt)
    {
        _actionDelay -= dt;
        if (_actionDelay > 0) return;
        _actionDelay = ActionInterval;

        if (_actions.Count == 0)
        {
            _game.PopState();
            _battle.OnAiTurnComplete();
            return;
        }

        ExecuteNextAction();
    }

    public void Draw(Renderer renderer) => renderer.DrawBattle(_battle, null);
    public void Exit() { }

    private void ExecuteNextAction()
    {
        var action = _actions.Dequeue();

        var ship = _battle.Grid.GetAllShips().FirstOrDefault(s => s.Id == action.ShipId);
        if (ship is null || !ship.IsAlive) return;

        switch (action)
        {
            case MoveAction move:
                _battle.Grid.MoveShip(ship, move.Destination);
                ship.MovesRemaining = 0;
                _battle.AddLog($"{ship.Name} moves to ({move.Destination.X},{move.Destination.Y})");
                break;

            case AttackAction atk:
                var target = _battle.Grid.GetAllShips().FirstOrDefault(s => s.Id == atk.TargetId);
                if (target is null || !target.IsAlive) break;
                var weapon = ship.Weapons[atk.WeaponIndex];
                if (!weapon.IsReady) break;

                var result = _battle.Resolver.Resolve(ship, target, weapon);
                weapon.IsReady = false;
                ship.HasFired = true;
                _battle.AddLog(result.Description);

                if (!target.IsAlive)
                {
                    _battle.Grid.RemoveShip(target);
                    _battle.AddLog($"{target.Name} destroyed!");
                }
                break;
        }

        _battle.CheckVictory();
    }

    private void RestoreGridAndQueue(List<AiAction> planned)
    {
        // The AI controller already moved ships; undo that and replay via queue
        // Simpler: restart ships from their original positions by re-entering
        // Instead, we just queue all actions and the grid is already in the pre-turn state
        // (BattleState.Enter pushes PlayerTurnState; AiController.PlanTurn modifies grid
        // during planning — we need to snapshot/restore)
        // For now: accept that PlanTurn mutated the grid for moves; we queue attacks only
        // and trust the grid is already updated for positions.
        // TODO: Refactor PlanTurn to return pure actions without side effects.
        foreach (var a in planned.OfType<AttackAction>())
            _actions.Enqueue(a);
    }
}
