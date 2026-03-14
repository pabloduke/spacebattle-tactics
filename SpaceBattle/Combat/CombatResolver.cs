using SpaceBattle.Entities;
using SpaceBattle.Grid;

namespace SpaceBattle.Combat;

public class CombatResolver
{
    private readonly BattleGrid _grid;

    public CombatResolver(BattleGrid grid) => _grid = grid;

    public AttackResult Resolve(Ship attacker, Ship target, Weapon weapon)
    {
        if (!LineOfSight.HasLoS(_grid, attacker.GridPosition, target.GridPosition))
            return new AttackResult(attacker, target, weapon, AttackOutcome.NoLoS, 0);

        // Missile interception check
        if (weapon.Type == WeaponType.Missile && target.InterceptMissile())
            return new AttackResult(attacker, target, weapon, AttackOutcome.Intercepted, 0);

        // Nebula accuracy penalty
        int accuracy = weapon.Accuracy;
        if (_grid.IsInBounds(target.GridPosition) && _grid.GetCell(target.GridPosition).IsNebula)
            accuracy = Math.Max(10, accuracy - 25);

        bool hit = Random.Shared.Next(100) < accuracy;
        if (!hit)
            return new AttackResult(attacker, target, weapon, AttackOutcome.Miss, 0);

        int damage = Random.Shared.Next(weapon.MinDamage, weapon.MaxDamage + 1);
        target.TakeDamage(damage, weapon.DamageType);

        return new AttackResult(attacker, target, weapon, AttackOutcome.Hit, damage);
    }
}
