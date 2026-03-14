using SFML.System;

namespace SpaceBattle.Entities;

public enum Team { Player, AI }
public enum ShipFacing { N, NE, E, SE, S, SW, W, NW }
public enum DamageType { Energy, Kinetic }

public class Ship
{
    public Guid Id { get; } = Guid.NewGuid();
    public string Name { get; init; } = string.Empty;
    public ShipClass Class { get; init; }
    public Team Owner { get; init; }

    public Vector2i GridPosition { get; set; }
    public ShipFacing Facing { get; set; } = ShipFacing.E;

    public int MaxHull { get; init; }
    public int HullPoints { get; private set; }
    public int MaxShield { get; init; }
    public int ShieldPoints { get; private set; }

    public int MovementRange { get; init; }
    public int MovesRemaining { get; set; }
    public bool HasFired { get; set; }

    public List<Weapon> Weapons { get; init; } = new();

    public bool IsAlive => HullPoints > 0;
    public float HullPercent => MaxHull > 0 ? (float)HullPoints / MaxHull : 0f;
    public float ShieldPercent => MaxShield > 0 ? (float)ShieldPoints / MaxShield : 0f;

    public Ship(ShipClass shipClass, Team owner, string name)
    {
        Class = shipClass;
        Owner = owner;
        Name = name;

        (MaxHull, MaxShield, MovementRange) = shipClass switch
        {
            ShipClass.Frigate     => (30, 10, 3),
            ShipClass.Cruiser     => (60, 25, 2),
            ShipClass.Battleship  => (120, 50, 1),
            _                     => (30, 10, 3)
        };

        HullPoints = MaxHull;
        ShieldPoints = MaxShield;
        MovesRemaining = MovementRange;

        Weapons = shipClass switch
        {
            ShipClass.Frigate    => [new Weapon(WeaponType.Beam), new Weapon(WeaponType.Beam)],
            ShipClass.Cruiser    => [new Weapon(WeaponType.Beam), new Weapon(WeaponType.Missile), new Weapon(WeaponType.Beam)],
            ShipClass.Battleship => [new Weapon(WeaponType.Missile), new Weapon(WeaponType.Missile), new Weapon(WeaponType.Beam), new Weapon(WeaponType.PointDefense)],
            _                    => [new Weapon(WeaponType.Beam)]
        };
    }

    public void TakeDamage(int raw, DamageType type)
    {
        int dmg = raw;
        if (ShieldPoints > 0)
        {
            // Energy weapons partially bypass shields
            int shieldAbsorb = type == DamageType.Energy ? (int)(dmg * 0.7f) : dmg;
            shieldAbsorb = Math.Min(shieldAbsorb, ShieldPoints);
            ShieldPoints -= shieldAbsorb;
            dmg -= shieldAbsorb;
        }
        HullPoints = Math.Max(0, HullPoints - dmg);
    }

    public bool InterceptMissile()
    {
        var pd = Weapons.FirstOrDefault(w => w.Type == WeaponType.PointDefense && w.IsReady);
        if (pd is null) return false;
        pd.IsReady = false;
        return Random.Shared.Next(100) < 70; // 70% intercept chance
    }

    public void ResetForNewTurn()
    {
        MovesRemaining = MovementRange;
        HasFired = false;
        ShieldPoints = Math.Min(MaxShield, ShieldPoints + MaxShield / 5); // regen 20% per turn
        foreach (var w in Weapons) w.IsReady = true;
    }
}
