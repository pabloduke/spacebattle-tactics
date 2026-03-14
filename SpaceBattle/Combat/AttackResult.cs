using SpaceBattle.Entities;

namespace SpaceBattle.Combat;

public enum AttackOutcome { Hit, Miss, Intercepted, NoLoS }

public record AttackResult(
    Ship Attacker,
    Ship Target,
    Weapon Weapon,
    AttackOutcome Outcome,
    int Damage
)
{
    public string Description => Outcome switch
    {
        AttackOutcome.Hit         => $"{Attacker.Name} hits {Target.Name} for {Damage} dmg",
        AttackOutcome.Miss        => $"{Attacker.Name} misses {Target.Name}",
        AttackOutcome.Intercepted => $"{Target.Name} intercepts {Attacker.Name}'s missile",
        AttackOutcome.NoLoS       => $"{Attacker.Name} has no line of sight to {Target.Name}",
        _                         => "Unknown result"
    };
}
