using Godot;
using System;

public partial class CounterMeasuresLoadOut : VBoxContainer
{

	[Export]
	Label NameLabel, DescriptionLabel, CooldownLabel;
	[Export]
	private Texture2D DefaultIcon;
	[Export] TextureRect Icon;
	public SkillsData CounterMeasureData;
	[Export]
	int Index;

	public event Action<CounterMeasuresLoadOut, int> Clicked;
	public override void _Ready()
	{
		MouseFilter = Control.MouseFilterEnum.Stop;
		GuiInput += OnClickableGuiInput;
	}

	private void OnClickableGuiInput(InputEvent @event)
	{
		if (@event is InputEventMouseButton mb &&
			mb.Pressed &&
			mb.ButtonIndex == MouseButton.Left)
		{

			Clicked?.Invoke(this, Index);
		}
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
		Icon.Texture = DefaultIcon;
	}
	
	private void SetUpUi()
	{
		if (CounterMeasureData == null) return;
		NameLabel.Text = CounterMeasureData.Name;
		DescriptionLabel.Text = CounterMeasureData.Description;
		CooldownLabel.Text = CounterMeasureData.Ability.Cooldown.ToString() + "s";
		Icon.Texture = CounterMeasureData.Icon;
	}


}
