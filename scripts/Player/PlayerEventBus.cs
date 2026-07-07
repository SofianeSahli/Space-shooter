using Godot;
using System;
using Godot.Collections;
public partial class PlayerEventBus : Node
{

    [Signal] public delegate void ShootSignalEventHandler(float chargePercent);
    [Signal] public delegate void ChargeUpdatedEventHandler(float chargePercent);
    [Signal] public delegate void BoostChangedEventHandler(float value, bool isCoolingDown);
    [Signal] public delegate void SpeedChangedEventHandler(float speed);
    [Signal]
    public delegate void ExperienceUpdateEventHandler(
        float currentExperience,
        float xpToNextLevel,
        int currentLevel,
        int skillPoints
    );
    [Signal]
    public delegate void LevelUpEventHandler(int currentLevel);
    [Signal]
    public delegate void CurrentZoneChangedEventHandler(string currentZone);
    [Signal]
    public delegate void EngineChangedEventHandler(EngineData EngineData);
    [Signal]
    public delegate void PrimaryLoadOutChangedEventHandler(AmmoData ammoData);
    [Signal]
    public delegate void SecondaryLoadOutChangedEventHandler(AmmoData ammoData);

    [Signal]
    public delegate void MaxHealthChangedEventHandler(float MaxHealth);
    [Signal]
    public delegate void PlayerStatsChangedEventHandler();
    [Signal]
    public delegate void AbilityUnlockedEventHandler(SkillNodeData Ability);
    public static PlayerEventBus Instance { get; private set; }
    [Signal]
    public delegate void CounterMeasureLoadOutChangedEventHandler();
    [Signal]
    public delegate void InventoryChangedEventHandler();
    [Signal]
    public delegate void CashUpdatedEventHandler();
    public event Action<AmmosRuntime> PrimaryAmmoRuntimeChanged;
    public event Action<AmmosRuntime> SecondaryAmmoRuntimeChanged;
    [Signal]
    public delegate void ItemPickedEventHandler(int index, ItemData item, bool IsStacked);

    public override void _Ready()
    {
        Instance = this;
    }

    public void EmitShoot(float chargePercent)
    {
        EmitSignal(SignalName.ShootSignal, chargePercent);
    }

    public void EmitChargeUpdated(float chargePercent)
    {
        EmitSignal(SignalName.ChargeUpdated, chargePercent);
    }

    public void EmitBoostChanged(float value, bool isCoolingDown)
    {
        EmitSignal(SignalName.BoostChanged, value, isCoolingDown);
    }

    public void EmitSpeedChanged(float speed)
    {
        EmitSignal(SignalName.SpeedChanged, speed);
    }

    public void EmitExperienceUpdate(float currentXp, float xpToNext, int level, int skillPoints)
    {
        EmitSignal(SignalName.ExperienceUpdate, currentXp, xpToNext, level, skillPoints);
    }

    public void EmitLevelUp(int level)
    {
        EmitSignal(SignalName.LevelUp, level);
    }

    public void EmitZoneChanged(string zone)
    {
        EmitSignal(SignalName.CurrentZoneChanged, zone);
    }

    public void EmitEngineChanged(EngineData EngineData)
    {
        EmitSignal(SignalName.EngineChanged, EngineData);
    }

    public void EmitPrimaryLoadOutChanged(AmmoData AmmoData)
    {
        EmitSignal(SignalName.PrimaryLoadOutChanged, AmmoData);
    }

    public void EmitSecondaryLoadOutChanged(AmmoData AmmoData)
    {
        EmitSignal(SignalName.SecondaryLoadOutChanged, AmmoData);
    }

    public void EmitCounterMeasureDataChanged()
    {
        EmitSignal(SignalName.CounterMeasureLoadOutChanged);
    }

    public void EmitMaxHealthChanged(float MaxHealth)
    {
        EmitSignal(SignalName.MaxHealthChanged, MaxHealth);
    }

    public void EmitPlayerStatsChanged()
    {
        EmitSignal(SignalName.PlayerStatsChanged);
    }

    public void EmitAbilityUnlocked(SkillNodeData Ability)
    {
        EmitSignal(SignalName.AbilityUnlocked, Ability);

    }

    public void EmitPrimaryAmmoChanged(AmmosRuntime ammo)
    {
        PrimaryAmmoRuntimeChanged?.Invoke(ammo);
    }

    public void EmitSecondaryAmmoChanged(AmmosRuntime ammo)
    {
        SecondaryAmmoRuntimeChanged?.Invoke(ammo);
    }

    public void EmitInventoryChanged()
    {
        EmitSignal(SignalName.InventoryChanged);
    }

    public PlayerObject GetPlayerObject()
    {
        return GetTree()
           .GetFirstNodeInGroup("PlayerObject") as PlayerObject;
    }

    public void EmitItemPicked(int index, ItemData item, bool IsStacked)
    {
        EmitSignal(SignalName.ItemPicked, index, item, IsStacked);

    }

    public void EmitCashUpdated()
    {
        EmitSignal(SignalName.CashUpdated);
    }
}