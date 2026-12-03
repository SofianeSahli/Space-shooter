using System.Collections.Generic;
using Godot;

public partial class PlayerStats : Node
{
    // --- BASE ---
    public EngineData EngineData;

    // --- RUNTIME ---
    public float BoostEnergy;
    public float CooldownTimer;
    public float RechargeDelayTimer;
    public bool IsBoosting;

    public bool CanChargeAttack = false;
    // --- DERIVED STATS ---
    public float Speed;
    public float Acceleration;
    public float Friction;
    public float RotationSpeed;
    public float BoostMultiplier;
    public float MaxBoostEnergy;
    public float RechargeRate;
    public float DepletionRate;
    public float RechargeDelay;
    public float BoostAccelerationModifier;
    public float MaxHealth = 1000000f;
    public float FlatDamageBonus = 0f;
    public float DamageMultiplier = 1f;

    public float CritMultiplier { get; internal set; } = 1f;
    public float ArmorPenetration { get; internal set; } = 0f;

    private readonly List<RuntimeModifier> modifiers = new();

    public void Initialize(EngineData data)
    {
        EngineData = data;
        Recalculate();
        BoostEnergy = MaxBoostEnergy;
        PlayerEventBus.Instance.EmitMaxHealthChanged(MaxHealth);
    }

    public void Recalculate()
    {
        Speed = ApplyModifiers(
            EngineData.Speed,
            StatType.Speed
        );

        Acceleration = ApplyModifiers(
            EngineData.Acceleration,
            StatType.Acceleration
        );

        RotationSpeed = ApplyModifiers(
            EngineData.RotationSpeed,
            StatType.RotationSpeed
        );

        MaxHealth = ApplyModifiers(
            100f,
            StatType.MaxHealth
        );

        FlatDamageBonus = ApplyModifiers(
            0f,
            StatType.Damage
        );

        CanChargeAttack = HasModifier(
            StatType.EnableChargedShot
        );
        Friction = EngineData.Friction;
        BoostMultiplier = EngineData.BoostMultiplier;
        MaxBoostEnergy = EngineData.MaxBoostEnergy;
        RechargeRate = EngineData.RechargeRate;
        DepletionRate = EngineData.DepletionRate;
        RechargeDelay = EngineData.RechargeDelay;
        BoostAccelerationModifier = EngineData.BoostAccelerationModifier;
        PlayerEventBus.Instance.EmitPlayerStatsChanged();
        PlayerEventBus.Instance.EmitMaxHealthChanged(MaxHealth);
    }

    public void UpdateBoost(float dt, bool boostHeld)
    {
        if (CooldownTimer > 0)
        {
            CooldownTimer -= dt;
            IsBoosting = false;
            return;
        }

        if (boostHeld && BoostEnergy > 0f)
        {
            IsBoosting = true;
            BoostEnergy -= DepletionRate * dt;
            RechargeDelayTimer = RechargeDelay;

            if (BoostEnergy <= 0f)
            {
                BoostEnergy = 0f;
                IsBoosting = false;
                CooldownTimer = EngineData.BoostCooldown;
            }
        }
        else
        {
            IsBoosting = false;

            if (RechargeDelayTimer > 0f)
                RechargeDelayTimer -= dt;
            else
                BoostEnergy = Mathf.Min(
                    BoostEnergy + RechargeRate * dt,
                    MaxBoostEnergy
                );
        }
    }

    private float ApplyModifiers(
        float baseValue,
        StatType statType
    )
    {
        float flat = 0f;
        float percentAdd = 0f;
        float percentMult = 1f;

        foreach (var mod in modifiers)
        {
            if (mod.Modifier.Stat != statType)
                continue;

            switch (mod.Modifier.Type)
            {
                case ModifierType.Flat:
                    flat += mod.Modifier.Value;
                    break;

                case ModifierType.PercentAdd:
                    percentAdd += mod.Modifier.Value;
                    break;

                case ModifierType.PercentMult:
                    percentMult *= 1f + mod.Modifier.Value;
                    break;
            }
        }

        return (baseValue + flat) * (1f + percentAdd) * percentMult;
    }

    public void AddModifier(StatModifier mod)
    {
        if (mod == null)
            return;

        RuntimeModifier runtimeMod = new(mod);

        modifiers.Add(runtimeMod);
        if (mod.Duration > 0f)
        {
            Timer timer = new Timer();
            timer.WaitTime = mod.Duration;
            timer.OneShot = true;
            AddChild(timer);
            runtimeMod.Timer = timer;
            timer.Timeout += () =>
            {
                RemoveModifier(runtimeMod);
                timer.QueueFree();
            };
            timer.Start();
        }

        Recalculate();
    }

    private void RemoveModifier(RuntimeModifier runtimeMod)
    {
        modifiers.Remove(runtimeMod);

        Recalculate();
    }

    private bool HasModifier(StatType statType)
    {
        foreach (var mod in modifiers)
        {
            if (mod.Modifier.Stat == statType)
                return true;
        }

        return false;
    }



}