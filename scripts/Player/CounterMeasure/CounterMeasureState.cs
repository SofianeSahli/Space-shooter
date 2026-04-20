using Godot;
using System;
public class CounterMeasureState
{
    public SkillsData SkillsData;
    public float CooldownRemaining;
    [Signal]
    public delegate void StillOnCooldownEventHandler();

    public CounterMeasureState(SkillsData data)
    {
        SkillsData = data;
    }

    public bool IsReady => CooldownRemaining <= 0f;

    public void Tick(float delta)
    {
        if (CooldownRemaining > 0f)
            CooldownRemaining -= delta;
    }

    public void Trigger()
    {
        CooldownRemaining = SkillsData.Ability.Cooldown;
    }

    public float GetRatio()
    {
        if (SkillsData == null || SkillsData.Ability == null || SkillsData.Ability.Cooldown <= 0f) return 0f;
        return Mathf.Clamp(CooldownRemaining / SkillsData.Ability.Cooldown, 0f, 1f);
    }
}