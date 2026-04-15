using Godot;
using System;
public class CounterMeasureState
{
    public CounterMeasureData CounterMeasureData;
    public float CooldownRemaining;
    [Signal]
    public delegate void StillOnCooldownEventHandler();

    public CounterMeasureState(CounterMeasureData data)
    {
        CounterMeasureData = data;
    }

    public bool IsReady => CooldownRemaining <= 0f;

    public void Tick(float delta)
    {
        if (CooldownRemaining > 0f)
            CooldownRemaining -= delta;
    }

    public void Trigger()
    {
        CooldownRemaining = CounterMeasureData.Cooldown;
    }

    public float GetRatio()
    {
        if (CounterMeasureData == null || CounterMeasureData.Cooldown <= 0f) return 0f;
        return Mathf.Clamp(CooldownRemaining / CounterMeasureData.Cooldown, 0f, 1f);
    }
}