using System.Collections.Generic;
using System.Linq;

public class StatContainer
{
    private float baseValue;
    private readonly List<StatModifier> modifiers = new();

    public StatContainer(float baseValue)
    {
        this.baseValue = baseValue;
    }

    public void SetBaseValue(float value)
    {
        baseValue = value;
    }

    public void AddModifier(StatModifier mod)
    {
        modifiers.Add(mod);
    }

    public void RemoveModifier(StatModifier mod)
    {
        modifiers.Remove(mod);
    }

    public void RemoveBySource(SourcesIds source)
    {
        modifiers.RemoveAll(m => m.SourceId == source);
    }

    public float GetValue()
    {
        float final = baseValue;
        final += modifiers
            .Where(m => m.Type == ModifierType.Flat)
            .Sum(m => m.Value);
        float percentAdd = modifiers
            .Where(m => m.Type == ModifierType.PercentAdd)
            .Sum(m => m.Value);

        final *= (1 + percentAdd);
        foreach (var m in modifiers.Where(m => m.Type == ModifierType.PercentMult))
        {
            final *= m.Value;
        }

        return final;
    }
}