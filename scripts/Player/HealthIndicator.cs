using Godot;
using System;

public partial class HealthIndicator : Node
{
    [Export] public float MaxHealth = 100f;

    public float CurrentHealth { get; private set; }

    private bool isDead = false;
    [Signal] public delegate void DiedEventHandler();
    [Signal] public delegate void DamagedEventHandler(float currentHealth, float maxHealth);
    HSlider HealthBar;
    public override void _Ready()
    {
        CurrentHealth = MaxHealth;
        EmitSignal(SignalName.Damaged, CurrentHealth, MaxHealth);
        HealthBar = GetNodeOrNull<HSlider>("Control/HealthBar");

        if (HealthBar != null)
        {

            HealthBar.MaxValue = MaxHealth;
            HealthBar.Value = MaxHealth;
            HealthBar.MinValue = 0;
            HealthBar.Visible = false;
        }
    }

    // ✅ Apply damage (positive = damage, negative = heal optional)
    public void ApplyDamage(float amount)
    {
        if (isDead) return;
        CurrentHealth += amount;
        CurrentHealth = Mathf.Clamp(CurrentHealth, 0, MaxHealth);

        EmitSignal(SignalName.Damaged, CurrentHealth, MaxHealth);
        if (HealthBar != null)
        {
            HealthBar.Value += amount;
            HealthBar.Visible = CurrentHealth < MaxHealth;
        }
        if (CurrentHealth <= 0 && !isDead)
        {
            isDead = true;
            EmitSignal(SignalName.Died);
        }

    }

    // ✅ Optional healing method (cleaner API)
    public void Heal(float amount)
    {
        if (isDead) return;

        CurrentHealth += amount;
        CurrentHealth = Mathf.Clamp(CurrentHealth, 0, MaxHealth);

        EmitSignal(SignalName.Damaged, CurrentHealth, MaxHealth);
    }

    public void MaxHealthUpdated(float MaxHealth)
    {
        this.MaxHealth = MaxHealth;
        EmitSignal(SignalName.Damaged, CurrentHealth, MaxHealth);

    }
    
    public bool IsDead() => isDead;
}