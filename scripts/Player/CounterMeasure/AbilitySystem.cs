using Godot;
using System;
using System.Collections.Generic;

public partial class AbilitySystem : Node2D
{
    [Export] public CounterMeasureData[] CounterMeasures;

    public CounterMeasureState[] States { get; private set; }

    private Dictionary<CounterMeasureData, CounterMeasureState> stateMap = new();

    private PlayerObject player;

    public override void _Ready()
    {
        player = GetParent<PlayerObject>();

        if (CounterMeasures == null || CounterMeasures.Length == 0)
            return;

        States = new CounterMeasureState[CounterMeasures.Length];

        for (int i = 0; i < CounterMeasures.Length; i++)
        {
            var data = CounterMeasures[i];

            if (data == null)
                continue;

            // 🔥 SHARE STATE BY DATA
            if (!stateMap.TryGetValue(data, out var state))
            {
                state = new CounterMeasureState(data);
                stateMap[data] = state;
            }

            States[i] = state;
        }

        PlayerEventBus.Instance.EmitCounterMeasureDataChanged(CounterMeasures);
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
            state.CounterMeasureData.EmitStillOnCooldown();
            return;
        }

        state.CounterMeasureData.Activate(player);
        state.Trigger();
    }
}