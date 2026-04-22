using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

public partial class LoadOutContainers : HBoxContainer
{
	[Export]
	private CounterMeasuresLoadOut[] LoadOutsContainers;
	HashSet<SkillNodeData> CounterMeasures;
	[Export] private PackedScene SkillPopover;
	SkillTreeManager SkillTreeManager;
	AbilitySystem AbilitySystem;
	public override void _Ready()
	{
		var player = GetTree()
		.GetFirstNodeInGroup("PlayerObject");
		if (player == null)
			return;
		SkillTreeManager = player.GetNode<SkillTreeManager>("SkillTreeManager");
		AbilitySystem = player.GetNode<AbilitySystem>("AbilitySystem");
		CounterMeasures = SkillTreeManager.UnlockedAbilities;
		foreach (var slot in LoadOutsContainers)
		{
			if (slot == null) continue;

			slot.Clicked += OnSlotClicked;
		}

		PlayerEventBus.Instance.AbilityUnlocked += UpdateAbiliesArray;
		PlayerEventBus.Instance.CounterMeasureLoadOutChanged += UpdateUi;
	}

	public void UpdateUi()
	{

		foreach (var container in LoadOutsContainers)
		{
			container.OnCouterMeasureChanged(AbilitySystem.States);
		}
	}

	public void UpdateAbiliesArray(SkillNodeData Skill)
	{
		this.CounterMeasures.Add(Skill);
	}

	private void OnSlotClicked(CounterMeasuresLoadOut slot, int index)
	{
		var pop = SkillPopover.Instantiate<SkillSelectionPopover>();
		AddChild(pop);

		Vector2 pos = GetGlobalMousePosition(); // 👈 exact click position

		pop.Open(CounterMeasures.ToList(), pos, (SkillsData skillsData) =>
		{
			AbilitySystem.SetCounterMeasure(index, skillsData);
		});
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		PlayerEventBus.Instance.AbilityUnlocked -= UpdateAbiliesArray;
		PlayerEventBus.Instance.CounterMeasureLoadOutChanged -= UpdateUi;
	}

}
