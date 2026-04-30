using Godot;

public struct DamageData
{
    public float Amount;
    public Node Source;

    public DamageType Type;

    public bool IgnoreArmor;
    public bool IgnoreShield;

    public float CritMultiplier; // 1 = normal, 2 = crit
    public float ArmorPenetration; // flat or %

    public static DamageData Default(float amount)
    {
        return new DamageData
        {
            Amount = amount,
            CritMultiplier = 1f
        };
    }
}
public interface IDamageable
{
    public abstract void OnShouldDie();
    public abstract void OnTookDamage(float CurrentHeal, float MaxHealth);
    public abstract void OnApplyDamage(DamageData Damage);
}

public enum DamageType
{
    Normal,
    Fire,
    Explosion,
    Laser
}