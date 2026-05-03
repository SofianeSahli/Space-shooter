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

    public float CritMultiplier { get; internal set; } =1f;
    public float ArmorPenetration { get; internal set; } = 0f;


    public void Initialize(EngineData data)
    {
        EngineData = data;
        Recalculate();
        BoostEnergy = MaxBoostEnergy;
        PlayerEventBus.Instance.EmitMaxHealthChanged(MaxHealth);
    }

    public void Recalculate()
    {
        Speed = EngineData.Speed;
        Acceleration = EngineData.Acceleration;
        Friction = EngineData.Friction;
        RotationSpeed = EngineData.RotationSpeed;
        BoostMultiplier = EngineData.BoostMultiplier;
        BoostAccelerationModifier = EngineData.BoostAccelerationModifier;
        MaxBoostEnergy = EngineData.MaxBoostEnergy;
        RechargeRate = EngineData.RechargeRate;
        DepletionRate = EngineData.DepletionRate;
        RechargeDelay = EngineData.RechargeDelay;
        PlayerEventBus.Instance.EmitPlayerStatsChanged();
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
}