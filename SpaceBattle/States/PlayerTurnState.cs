using SFML.System;
using SFML.Window;
using SpaceBattle.Combat;
using SpaceBattle.Entities;
using SpaceBattle.Grid;
using SpaceBattle.Rendering;

namespace SpaceBattle.States;

public class PlayerTurnState : IGameState
{
    private readonly Core.Game _game;
    private readonly BattleState _battle;

    public Ship? SelectedShip { get; private set; }
    public HashSet<Vector2i> MoveRange { get; private set; } = new();
    public HashSet<Vector2i> AttackRange { get; private set; } = new();
    public Phase CurrentPhase { get; private set; } = Phase.Free;

    public enum Phase { Free, ShipSelected, AttackMode }

    public PlayerTurnState(Core.Game game, BattleState battle)
    {
        _game = game;
        _battle = battle;
    }

    public void Enter()
    {
        _battle.ResetShipsForNewTurn(Team.Player);
        _game.Renderer.UiPanel.SetStatus("Player Turn — select a ship");
    }

    public void Update(float dt) { }

    public void Draw(Renderer renderer)
    {
        renderer.DrawBattle(_battle, this);
    }

    public void Exit() { }

    public void HandleCellClick(Vector2i cell)
    {
        switch (CurrentPhase)
        {
            case Phase.Free:
            case Phase.ShipSelected:
                TrySelectOrMove(cell);
                break;
            case Phase.AttackMode:
                TryAttack(cell);
                break;
        }
    }

    private void TrySelectOrMove(Vector2i cell)
    {
        var clickedShip = _battle.Grid.GetShipAt(cell);

        if (clickedShip is { Owner: Team.Player, IsAlive: true })
        {
            SelectShip(clickedShip);
            return;
        }

        if (SelectedShip is not null && MoveRange.Contains(cell))
        {
            _battle.Grid.MoveShip(SelectedShip, cell);
            SelectedShip.MovesRemaining = 0;
            ShowAttackRange();
            CurrentPhase = Phase.AttackMode;
            _game.Renderer.UiPanel.SetStatus($"{SelectedShip.Name} moved — click enemy to attack, or End Turn");
        }
    }

    private void TryAttack(Vector2i cell)
    {
        if (SelectedShip is null) return;
        var target = _battle.Grid.GetShipAt(cell);
        if (target is null || target.Owner == Team.Player || !target.IsAlive) return;
        if (!AttackRange.Contains(cell)) return;

        // Fire all ready weapons at target
        foreach (var weapon in SelectedShip.Weapons.Where(w => w.IsReady && w.Type != WeaponType.PointDefense))
        {
            int dist = _battle.Grid.ChebyshevDistance(SelectedShip.GridPosition, cell);
            if (dist < weapon.MinRange || dist > weapon.MaxRange) continue;

            var result = _battle.Resolver.Resolve(SelectedShip, target, weapon);
            weapon.IsReady = false;
            _battle.AddLog(result.Description);

            if (!target.IsAlive)
            {
                _battle.Grid.RemoveShip(target);
                _battle.AddLog($"{target.Name} destroyed!");
                break;
            }
        }

        SelectedShip.HasFired = true;
        Deselect();
        CheckAllActed();
    }

    private void SelectShip(Ship ship)
    {
        SelectedShip = ship;
        MoveRange = PathFinder.GetReachableCells(_battle.Grid, ship.GridPosition, ship.MovesRemaining, Team.Player);
        AttackRange = new HashSet<Vector2i>();
        CurrentPhase = Phase.ShipSelected;
        _game.Renderer.UiPanel.SetStatus($"{ship.Name} selected — click to move");
    }

    private void ShowAttackRange()
    {
        if (SelectedShip is null) return;
        AttackRange = new HashSet<Vector2i>();
        foreach (var weapon in SelectedShip.Weapons.Where(w => w.IsReady && w.Type != WeaponType.PointDefense))
        {
            var range = PathFinder.GetAttackRange(_battle.Grid, SelectedShip.GridPosition, weapon.MinRange, weapon.MaxRange);
            AttackRange.UnionWith(range);
        }
    }

    public void Deselect()
    {
        SelectedShip = null;
        MoveRange.Clear();
        AttackRange.Clear();
        CurrentPhase = Phase.Free;
        _game.Renderer.UiPanel.SetStatus("Player Turn — select a ship");
    }

    public void EndTurn()
    {
        Deselect();
        _game.PopState();
        _battle.OnPlayerTurnComplete();
    }

    private void CheckAllActed()
    {
        bool allActed = _battle.Grid.GetShips(Team.Player)
            .Where(s => s.IsAlive)
            .All(s => s.HasFired || s.MovesRemaining == 0);

        if (allActed)
            _game.Renderer.UiPanel.SetStatus("All ships acted — press End Turn");
    }
}
