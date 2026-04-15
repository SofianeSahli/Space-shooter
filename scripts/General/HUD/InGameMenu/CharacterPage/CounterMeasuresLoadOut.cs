using Godot;
using System;

public partial class CounterMeasuresLoadOut : VBoxContainer
{

	[Export]
	Label NameLabel, DescriptionLabel, CooldownLabel;
	[Export] TextureRect Icon;
	CounterMeasureData CounterMeasureData;
	[Export]
	int Index;
	public override void _Ready()
	{
		PlayerEventBus.Instance.CounterMeasureDataChanged += OnCouterMeasureChanged;
	}

	private void OnCouterMeasureChanged(CounterMeasureData[] CounterMeasureData)
	{
		if (CounterMeasureData == null)
			return;

		if (Index < 0 || Index >= CounterMeasureData.Length)
			return;

		var data = CounterMeasureData[Index];
		if (data == null)
			return;

		this.CounterMeasureData = data;
		SetUpUi();

	}

	private void SetUpUi()
	{
		if (CounterMeasureData == null) return;
		NameLabel.Text = CounterMeasureData.Name;
		DescriptionLabel.Text = CounterMeasureData.Description;
		CooldownLabel.Text = CounterMeasureData.Cooldown.ToString() + "s";
		Icon.Texture = CounterMeasureData.Icon;
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		PlayerEventBus.Instance.CounterMeasureDataChanged -= OnCouterMeasureChanged;

	}

}
