using SpaceBattle.Entities;
using SpaceBattle.Grid;

namespace SpaceBattle.AI;

public class AiController
{
    private readonly ShipAI _shipAI = new();

    public List<AiAction> PlanTurn(BattleGrid grid)
    {
        var actions = new List<AiAction>();
        var threatMap = new ThreatMap(grid);

        // Order: frigates first (fast attackers), then others
        var aiShips = grid.GetShips(Team.AI)
            .Where(s => s.IsAlive)
            .OrderBy(s => s.Class == ShipClass.Frigate ? 0 : s.Class == ShipClass.Cruiser ? 1 : 2)
            .ToList();

        foreach (var ship in aiShips)
        {
            var moveAction = _shipAI.DecideMove(ship, grid, threatMap);
            if (moveAction is not null)
            {
                actions.Add(moveAction);
                // Simulate the move so subsequent ships see updated positions
                grid.MoveShip(ship, moveAction.Destination);
                ship.MovesRemaining = 0;
            }
        }

        // Now plan attacks (after all moves are resolved)
        foreach (var ship in aiShips)
        {
            var attackActions = _shipAI.DecideAttacks(ship, grid);
            actions.AddRange(attackActions);
        }

        return actions;
    }
}
