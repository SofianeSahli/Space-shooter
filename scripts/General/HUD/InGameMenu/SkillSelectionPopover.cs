using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
public partial class SkillSelectionPopover : PopupPanel
{
	private Action<SkillsData> onSkillSelected;
	[Export]
	private VBoxContainer list;
	[Export] private PackedScene SkillItemScene;
	SkillTreeManager SkillTreeManager;


	public void Open(List<SkillNodeData> Skills, Vector2 globalPosition, Action<SkillsData> callback)
	{
		onSkillSelected = callback;

		// Safety check
		if (Skills == null || Skills.Count == 0)
		{
			GD.PrintErr("No skills available");
			//	return;
		}

		foreach (Node child in list.GetChildren())
			child.QueueFree();

		for (int i = 0; i < Skills.Count; i++)
		{
			int index = i;
			var skill = Skills[i].Skill;

			var item = SkillItemScene.Instantiate<SkillSelectionListItem>();
			list.AddChild(item);
			item.Setup(skill);
			
			item.Clicked += (SkillsData skill) =>
			{
				onSkillSelected?.Invoke(skill);
				Hide();
			};
		}

		Rect2I rect = new Rect2I((Vector2I)globalPosition, new Vector2I(1, 1));
		Popup(rect);
	}
}
