using Godot;
using System;
using System.Collections.Generic;

public partial class AbilitySystem : Node2D
{
    [Export] public SkillsData[] CounterMeasures;

    public CounterMeasureState[] States { get; private set; }

    private Dictionary<SkillsData, CounterMeasureState> stateMap = new();

    private PlayerObject player;

    public override void _Ready()
    {
        player = GetParent<PlayerObject>();

        if (CounterMeasures == null) return;

        States = new CounterMeasureState[CounterMeasures.Length];

        for (int i = 0; i < CounterMeasures.Length; i++)
        {
            var data = CounterMeasures[i];
            if (data == null) continue;

            States[i] = GetOrCreateState(data);
        }
    }

    private CounterMeasureState GetOrCreateState(SkillsData data)
    {
        if (stateMap.TryGetValue(data, out var existing))
            return existing;

        var state = new CounterMeasureState(data);
        stateMap[data] = state;
        return state;
    }

    public void SetCounterMeasure(int index, SkillsData newData)
    {
        if (CounterMeasures == null || States == null) return;
        if (index < 0 || index >= CounterMeasures.Length) return;
        var currentData = CounterMeasures[index];
        int existingIndex = -1;
        for (int i = 0; i < CounterMeasures.Length; i++)
        {
            if (i != index && CounterMeasures[i] == newData)
            {
                existingIndex = i;
                break;
            }
        }

        if (existingIndex != -1)
        {
            CounterMeasures[existingIndex] = currentData;
            CounterMeasures[index] = newData;

            var temp = States[index];
            States[index] = States[existingIndex];
            States[existingIndex] = temp;

        }
        else
        {
            CounterMeasures[index] = newData;
            States[index] = newData != null ? GetOrCreateState(newData) : null;

        }

        PlayerEventBus.Instance.EmitCounterMeasureDataChanged();
    }

    public override void _Process(double delta)
    {
        foreach (var state in stateMap.Values)
        {
            state?.Tick((float)delta);
        }
    }

    public void Use(int index)
    {
        if (States == null || index < 0 || index >= States.Length)
            return;

        var state = States[index];
        if (state == null) return;

        if (!state.IsReady)
        {
            state.SkillsData.Ability.EmitStillOnCooldown();
            return;
        }

        // 🔥 SAFETY: ensure runtime stats exist
        state.Stats ??= new RuntimeAbility(state.SkillsData.Ability);

        // 🔥 USE MODIFIED STATS
        state.SkillsData.Ability.Activate(player, state.Stats);

        state.Trigger();
    }
}