using Godot;
using System.Linq;

public partial class SkillsBar : HBoxContainer
{
    private SkillSlot[] slots;
    private AbilitySystem abilitySystem;

    public override void _Ready()
    {
        slots = GetChildren()
            .OfType<SkillSlot>()
            .ToArray();

        abilitySystem = GetTree()
            .GetFirstNodeInGroup("PlayerObject")?
            .GetNode<AbilitySystem>("AbilitySystem");

        CallDeferred(nameof(SetupSlots), []);
        PlayerEventBus.Instance.CounterMeasureLoadOutChanged += SetupSlots;
    }

    private void SetupSlots()
    {
        if (abilitySystem?.States == null)
            return;

        int count = Mathf.Min(slots.Length, abilitySystem.States.Length);

        for (int i = 0; i < count; i++)
        {


            slots[i].SetSkill(abilitySystem.States[i]);
        }
    }
    private void SetupSlots(SkillsData[] _)
    {
        SetupSlots();
    }
}