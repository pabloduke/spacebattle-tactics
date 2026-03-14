using SFML.System;
using SpaceBattle.Combat;
using SpaceBattle.Entities;
using SpaceBattle.Grid;

namespace SpaceBattle.AI;

public class ShipAI
{
    public MoveAction? DecideMove(Ship self, BattleGrid grid, ThreatMap threat)
    {
        var reachable = PathFinder.GetReachableCells(grid, self.GridPosition, self.MovesRemaining, self.Owner);
        // Also consider staying put
        reachable.Add(self.GridPosition);

        Vector2i best = self.GridPosition;
        float bestScore = float.NegativeInfinity;

        foreach (var cell in reachable)
        {
            float score = ScorePosition(self, cell, grid, threat);
            if (score > bestScore) { bestScore = score; best = cell; }
        }

        return best != self.GridPosition ? new MoveAction(self.Id, best) : null;
    }

    public List<AttackAction> DecideAttacks(Ship self, BattleGrid grid)
    {
        var actions = new List<AttackAction>();
        var targets = grid.GetShips(Team.Player)
            .Where(s => s.IsAlive)
            .OrderBy(s => s.HullPercent)
            .ThenBy(s => s.ShieldPercent)
            .ToList();

        for (int wi = 0; wi < self.Weapons.Count; wi++)
        {
            var weapon = self.Weapons[wi];
            if (!weapon.IsReady || weapon.Type == WeaponType.PointDefense) continue;

            foreach (var target in targets)
            {
                int dist = grid.ChebyshevDistance(self.GridPosition, target.GridPosition);
                if (dist < weapon.MinRange || dist > weapon.MaxRange) continue;
                if (!LineOfSight.HasLoS(grid, self.GridPosition, target.GridPosition)) continue;

                actions.Add(new AttackAction(self.Id, target.Id, wi));
                break; // one target per weapon
            }
        }

        return actions;
    }

    private float ScorePosition(Ship self, Vector2i pos, BattleGrid grid, ThreatMap threat)
    {
        float score = 0f;

        // Count enemy ships in weapon range from this position
        int weaponMaxRange = self.Weapons.Where(w => w.Type != WeaponType.PointDefense).Max(w => w.MaxRange);
        int weaponMinRange = self.Weapons.Where(w => w.Type != WeaponType.PointDefense).Min(w => w.MinRange);

        foreach (var enemy in grid.GetShips(Team.Player).Where(s => s.IsAlive))
        {
            int dist = grid.ChebyshevDistance(pos, enemy.GridPosition);
            if (dist >= weaponMinRange && dist <= weaponMaxRange)
                score += 10f * (1f - enemy.HullPercent); // bonus for almost-dead enemies
        }

        // Hurt ships should retreat (reduce threat penalty based on class aggression)
        float aggressionBias = self.Class switch
        {
            ShipClass.Frigate    => 2f,
            ShipClass.Battleship => -2f,
            _                    => 0f
        };

        score -= threat[pos] * self.HullPercent - aggressionBias;

        return score;
    }
}
