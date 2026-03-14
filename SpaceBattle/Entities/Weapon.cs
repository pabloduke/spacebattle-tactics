namespace SpaceBattle.Entities;

public enum WeaponType { Beam, Missile, PointDefense }

public class Weapon
{
    public WeaponType Type { get; }
    public int MinDamage { get; }
    public int MaxDamage { get; }
    public int MinRange { get; }
    public int MaxRange { get; }
    public int Accuracy { get; }   // 0–100
    public DamageType DamageType { get; }
    public bool IsReady { get; set; } = true;

    public Weapon(WeaponType type)
    {
        Type = type;
        (MinDamage, MaxDamage, MinRange, MaxRange, Accuracy, DamageType) = type switch
        {
            WeaponType.Beam         => (5, 12, 1, 4, 85, DamageType.Energy),
            WeaponType.Missile      => (10, 20, 2, 7, 70, DamageType.Kinetic),
            WeaponType.PointDefense => (2, 5,  1, 2, 90, DamageType.Kinetic),
            _                       => (5, 10, 1, 4, 80, DamageType.Energy)
        };
    }
}
