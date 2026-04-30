using Godot;
public class DamageProcessor
{
    private float shield = 0f;
    private float shieldTimer = 0f;
    private float armor = 0f;
    public bool HasShield => shield > 0f;
    public void SetArmor(float value) => armor = value;

    public void ApplyShield(float amount, float duration)
    {
        shield = amount;
        shieldTimer = duration;
    }

    public float ProcessDamage(DamageData dmg)
    {
        float damage = dmg.Amount;
        damage *= dmg.CritMultiplier;

        if (shield > 0f && !dmg.IgnoreShield)
        {
            float absorbed = Mathf.Min(shield, damage);
            shield -= absorbed;
            damage -= absorbed;

       //     OnShieldHit?.Invoke(absorbed);

            if (shield <= 0f)
         //       OnShieldBreak?.Invoke();
            GD.Print(dmg.ToString(), shield , damage);
            if (damage <= 0f)
                return 0f;
        }

        // 🔥 Armor
        if (!dmg.IgnoreArmor)
        {
            float effectiveArmor = Mathf.Max(0f, armor - dmg.ArmorPenetration);
            damage -= effectiveArmor;
            damage = Mathf.Max(1f, damage);
        }

        return damage;
    }

    public void Update(float dt)
    {
        if (shieldTimer > 0f)
        {
            shieldTimer -= dt;

            if (shieldTimer <= 0f)
                shield = 0f;
        }
    }
}