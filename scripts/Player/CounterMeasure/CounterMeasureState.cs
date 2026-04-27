using Godot;
using System;

public class CounterMeasureState
{
    public SkillsData SkillsData;
    public RuntimeAbility Stats;

    public float CooldownRemaining;

    [Signal]
    public delegate void StillOnCooldownEventHandler();

    public CounterMeasureState(SkillsData data)
    {
        SkillsData = data;

        if (data?.Ability != null)
        {
            Stats = new RuntimeAbility(data.Ability);
        }
    }

    public bool IsReady => CooldownRemaining <= 0f;

    public void Tick(float delta)
    {
        if (CooldownRemaining > 0f)
            CooldownRemaining -= delta;
    }

    public void Trigger()
    {
        if (Stats == null) return;
        CooldownRemaining = Stats.Cooldown.GetValue();
    }

    public float GetRatio()
    {
        if (Stats == null) return 0f;

        float maxCooldown = Stats.Cooldown.GetValue();

        if (maxCooldown <= 0f) return 0f;

        return Mathf.Clamp(CooldownRemaining / maxCooldown, 0f, 1f);
    }
}