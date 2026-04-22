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

        if (CounterMeasures != null && CounterMeasures.Length > 0)
        {
            States = new CounterMeasureState[CounterMeasures.Length];

            for (int i = 0; i < CounterMeasures.Length; i++)
            {
                var data = CounterMeasures[i];

                if (data == null) continue;

                if (!stateMap.TryGetValue(data, out var state))
                {
                    state = new CounterMeasureState(data);
                    stateMap[data] = state;
                }

                States[i] = state;
            }
        }
    }

    public void SetCounterMeasure(int index, SkillsData newData)
    {
        if (CounterMeasures == null)
            return;

        if (States == null || States.Length != CounterMeasures.Length)
            States = new CounterMeasureState[CounterMeasures.Length];

        if (index < 0 || index >= CounterMeasures.Length)
            return;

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
            if (currentData != newData)
            {
                CounterMeasures[index] = newData;

                if (newData != null)
                {
                    if (!stateMap.TryGetValue(newData, out var state))
                    {
                        state = new CounterMeasureState(newData);
                        stateMap[newData] = state;
                    }

                    States[index] = state;
                }
                else
                {
                    States[index] = null;
                }
            }
        }

        PlayerEventBus.Instance.EmitCounterMeasureDataChanged();
    }

    public override void _Process(double delta)
    {
        foreach (var state in stateMap.Values)
        {
            state.Tick((float)delta);
        }
    }

    public void Use(int index)
    {
        if (States == null || index < 0 || index >= States.Length)
            return;

        var state = States[index];

        if (state == null)
            return;

        if (!state.IsReady)
        {
            state.SkillsData.Ability.EmitStillOnCooldown();
            return;
        }

        state.SkillsData.Ability.Activate(player);
        state.Trigger();
    }
}