using System.Collections.Generic;
using Godot;
public class RuntimeAbility
{
    public CounterMeasureData Data;

    public StatContainer Damage;
    public StatContainer Cooldown;
    public StatContainer Duration;
    public StatContainer Distance;
    private HashSet<AbilityPassive> enabledPassives = new();

    public RuntimeAbility(CounterMeasureData data)
    {
        Data = data;

        Damage = new StatContainer(data.Damage);
        Cooldown = new StatContainer(data.Cooldown);
        Duration = new StatContainer(data.Duration);
        Distance = new StatContainer(data.Distance);
    }

    public void ApplyModifier(StatModifier mod)
    {
        if (mod.EnablePassive)
        {
            enabledPassives.Add(mod.Passive);
        }
        else
        {
            switch (mod.Stat)
            {
                case StatType.Damage:
                    Damage.AddModifier(mod);
                    break;

                case StatType.Cooldown:
                    Cooldown.AddModifier(mod);
                    break;

                case StatType.Duration:
                    Duration.AddModifier(mod);
                    break;

                case StatType.Range:
                    Distance.AddModifier(mod);
                    break;
            }
        }

    }

    public bool HasPassive(AbilityPassive passive)
    {
        return enabledPassives.Contains(passive);
    }
}