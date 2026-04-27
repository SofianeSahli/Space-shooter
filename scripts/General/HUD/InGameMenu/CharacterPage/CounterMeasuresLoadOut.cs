using Godot;
using System;

public partial class CounterMeasuresLoadOut : PanelContainer
{

	[Export]
	Label NameLabel, DescriptionLabel;
	[Export]
	HBoxContainer CooldownBox, DamageBox, DurationBox, DistanceBox;

	[Export]
	private Texture2D DefaultIcon;
	public SkillsData CounterMeasureData;
	[Export]
	int Index;
	[Export]
	HoverablePanel ClickArea;
	public event Action<CounterMeasuresLoadOut, int> Clicked;
	public override void _Ready()
	{
		MouseFilter = Control.MouseFilterEnum.Stop;
		ClickArea.Clicked += OnClickableGuiInput;
	}

	private void OnClickableGuiInput(HoverablePanel panel)
	{

		Clicked?.Invoke(this, Index);

	}

	public void OnCouterMeasureChanged(CounterMeasureState[] CounterMeasureData)
	{
		if (CounterMeasureData == null)
		{
			ResetUI();
			return;
		}

		if (Index < 0 || Index >= CounterMeasureData.Length)
			return;

		var data = CounterMeasureData[Index];
		if (data == null)
		{
			ResetUI();
			return;
		}
		this.CounterMeasureData = data.SkillsData;
		SetUpUi();

	}

	private void ResetUI()
	{
		ClickArea.SetUpIcon(DefaultIcon);
	}

	private void SetUpUi()
	{
		if (CounterMeasureData == null) return;

		NameLabel.Text = CounterMeasureData.Name;
		DescriptionLabel.Text = CounterMeasureData.Description;

		var ability = CounterMeasureData.Ability;

		SetStatBox(CooldownBox, ability?.Cooldown, "s");
		SetStatBox(DamageBox, ability?.Damage, "");
		SetStatBox(DurationBox, ability?.Duration, "s");
		SetStatBox(DistanceBox, ability?.Distance, "");

		ClickArea.SetUpIcon(CounterMeasureData.Icon);
	}
	private void SetStatBox(HBoxContainer box, float? value, string suffix)
	{
		if (box == null) return;

		// find label inside the box
		var label = box.GetNodeOrNull<Label>("PropValue");
		if (label == null) return;

		if (value.HasValue && value.Value > 0f)
		{
			label.Text = value.Value.ToString("0.##") + suffix;
			box.Visible = true;
		}
		else
		{
			box.Visible = false;
		}
	}
}
