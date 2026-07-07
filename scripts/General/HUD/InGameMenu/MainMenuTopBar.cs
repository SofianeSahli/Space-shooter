using Godot;
using System;
public enum NavigationTab
{
	Map,
	SkillTree,
	Inventory,
	Character,
	Shop
}
public partial class MainMenuTopBar : PanelContainer
{
	[Signal] public delegate void MapPressedEventHandler();
	[Signal] public delegate void SkillTreePressedEventHandler();
	[Signal] public delegate void InventoryPressedEventHandler();
	[Signal] public delegate void CharacterPressedEventHandler();
	[Signal] public delegate void ShopPressedEventHandler();
	[Export] private NavbarButton MapButton;
	[Export] private NavbarButton SkillTreeButton;
	[Export] private NavbarButton InventoryButton;
	[Export] private NavbarButton CharacterButton;
	[Export] private NavbarButton ShopButton;
	[Export] private HSlider ExperienceSlider;
	[Export] private Label ExperienceLabel, LevelLabel, MoneyLabel;
	private NavigationTab _currentTab;

	public override void _Ready()
	{
		Bind(MapButton, NavigationTab.Map, SignalName.MapPressed);
		Bind(SkillTreeButton, NavigationTab.SkillTree, SignalName.SkillTreePressed);
		Bind(InventoryButton, NavigationTab.Inventory, SignalName.InventoryPressed);
		Bind(CharacterButton, NavigationTab.Character, SignalName.CharacterPressed);
		Bind(ShopButton, NavigationTab.Shop, SignalName.ShopPressed);
		SetActiveTab(NavigationTab.Map);
		PlayerEventBus.Instance.ExperienceUpdate += ExperienceUpdate;
		PlayerEventBus.Instance.CashUpdated += CashUpdated;
		CashUpdated();
	}

	private void Bind(NavbarButton button, NavigationTab tab, StringName signal)
	{
		if (button == null)
			return;

		button.ButtonPressed += () =>
		{
			SetActiveTab(tab);
			EmitSignal(signal);
		};
	}

	private void SetActiveTab(NavigationTab tab)
	{
		_currentTab = tab;
		MapButton.SetSelected(tab == NavigationTab.Map);
		SkillTreeButton.SetSelected(tab == NavigationTab.SkillTree);
		InventoryButton.SetSelected(tab == NavigationTab.Inventory);
		CharacterButton.SetSelected(tab == NavigationTab.Character);
		ShopButton.SetSelected(tab == NavigationTab.Shop);
	}
	public void ExperienceUpdate(float currentExperience, float xpToNextLevel, int currentLevel, int skillPoints)
	{
		if (!IsInstanceValid(ExperienceSlider)) return;

		ExperienceSlider.MaxValue = xpToNextLevel;
		ExperienceSlider.Value = currentExperience;

		if (IsInstanceValid(ExperienceLabel))
			ExperienceLabel.Text = $"{Mathf.Round(currentExperience)}/{Mathf.Round(xpToNextLevel)} XP";
		if (IsInstanceValid(LevelLabel))
			LevelLabel.Text = $"Level {currentLevel}";
	}

	private NavbarButton GetButton(NavigationTab tab)
	{
		return tab switch
		{
			NavigationTab.Map => MapButton,
			NavigationTab.SkillTree => SkillTreeButton,
			NavigationTab.Inventory => InventoryButton,
			NavigationTab.Character => CharacterButton,
			_ => null
		};
	}

	public void CashUpdated()
	{
		MoneyLabel.Text = $"{GameManager.Instance.Cash}";
	}

	public override void _ExitTree()
	{
		PlayerEventBus.Instance.ExperienceUpdate -= ExperienceUpdate;
		PlayerEventBus.Instance.CashUpdated -= CashUpdated;

	}


}

