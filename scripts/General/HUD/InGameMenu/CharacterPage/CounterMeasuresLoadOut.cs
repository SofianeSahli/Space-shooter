using Godot;
using System;

public partial class CounterMeasuresLoadOut : PanelContainer
{

	[Export]
	Label NameLabel, DescriptionLabel, CooldownLabel;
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
		CooldownLabel.Text = CounterMeasureData.Ability.Cooldown.ToString() + "s";		
		ClickArea.SetUpIcon(CounterMeasureData.Icon);
	}


}
