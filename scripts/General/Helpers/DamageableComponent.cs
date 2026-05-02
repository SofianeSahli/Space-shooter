using Godot;
using System;

public class DamageProcessor
{
    private float shield = 0f;
    private float shieldTimer = 0f;
    private float armor = 0f;

    public bool HasShield => shield > 0f;
    public float ShieldAmount => shield;
    public float ShieldTimeLeft => shieldTimer;

    // 🔥 EVENTS
    public Action<float> OnShieldHit;   // absorbed amount
    public Action OnShieldBreak;
    public Action<float> OnDamageTaken; // final damage applied (after mitigation)

    public void SetArmor(float value) => armor = value;

    public void ApplyShield(float amount, float duration)
    {
        shield = amount;
        shieldTimer = duration;
    }

    public float ProcessDamage(DamageData dmg)
    {
        float damage = dmg.Amount;

        // 🔥 Crit
        damage *= dmg.CritMultiplier;

        // 🔥 Shield
        if (shield > 0f && !dmg.IgnoreShield)
        {
            float absorbed = Mathf.Min(shield, damage);
            shield -= absorbed;
            damage -= absorbed;

            OnShieldHit?.Invoke(absorbed);

            if (shield <= 0f)
            {
                shield = 0f;
                OnShieldBreak?.Invoke();
            }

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

        // 🔥 Final damage event
        OnDamageTaken?.Invoke(damage);

        return damage;
    }

    public void Update(float dt)
    {
        if (shieldTimer > 0f)
        {
            shieldTimer -= dt;

            if (shieldTimer <= 0f)
            {
                shieldTimer = 0f;

                if (shield > 0f)
                {
                    shield = 0f;
                    OnShieldBreak?.Invoke(); // 🔥 expire = break
                }
            }
        }
    }
}