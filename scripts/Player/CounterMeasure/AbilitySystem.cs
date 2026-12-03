using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

public partial class AbilitySystem : Node2D
{
    [Export] public SkillsData[] CounterMeasures;

    public CounterMeasureState[] States { get; private set; }

    private Dictionary<SkillsData, CounterMeasureState> stateMap = new();
    private List<StatModifier> activeModifiers = new();

    private PlayerObject player;

    public override void _Ready()
    {
        player = GetParent<PlayerObject>();

        if (CounterMeasures == null)
            return;

        States = new CounterMeasureState[CounterMeasures.Length];

        for (int i = 0; i < CounterMeasures.Length; i++)
        {
            var data = CounterMeasures[i];
            if (data == null) continue;

            States[i] = GetOrCreateState(data);
        }

        PlayerEventBus.Instance.AbilityUnlocked += OnAbilityUnlocked;
    }

    private void OnAbilityUnlocked(SkillNodeData node)
    {
        if (node == null || node.Skill == null)
            return;

        var skillData = node.Skill;

        if (skillData.Type != SkillType.Active)
            return;

        GetOrCreateState(skillData);
    }

    private CounterMeasureState GetOrCreateState(SkillsData data)
    {
        if (stateMap.TryGetValue(data, out var existing))
            return existing;

        var state = new CounterMeasureState(data)
        {
            Stats = new RuntimeAbility(data.Ability)
        };

        // Apply already existing modifiers
        foreach (var mod in activeModifiers)
        {
            if (mod.UpdatableAbilityId != null &&
                mod.UpdatableAbilityId != data.Id)
                continue;

            state.Stats.ApplyModifier(mod);
        }

        stateMap[data] = state;
        return state;
    }

    public void SetCounterMeasure(int index, SkillsData newData)
    {
        if (CounterMeasures == null || States == null)
            return;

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
        if (state == null)
            return;

        if (!state.IsReady)
        {
            state.SkillsData.Ability.EmitStillOnCooldown();
            return;
        }

        state.SkillsData.Ability.Activate(player, state.Stats);
        state.Trigger();
    }

    public void ApplyModifier(StatModifier modifier)
    {
        if (modifier == null)
            return;

        // Create missing states first: a state created here replays activeModifiers,
        // so adding the new modifier before would apply it twice.
        if (CounterMeasures != null)
        {
            foreach (var skill in CounterMeasures)
            {
                if (skill == null) continue;
                GetOrCreateState(skill);
            }
        }

        activeModifiers.Add(modifier);

        foreach (var state in stateMap.Values)
        {
            if (state == null)
                continue;

            state.Stats ??= new RuntimeAbility(state.SkillsData.Ability);
            // Same rule as GetOrCreateState: a null id targets every ability
            if (modifier.UpdatableAbilityId != null &&
                state.SkillsData.Id != modifier.UpdatableAbilityId)
                continue;

            state.Stats.ApplyModifier(modifier);
        }
    }
}