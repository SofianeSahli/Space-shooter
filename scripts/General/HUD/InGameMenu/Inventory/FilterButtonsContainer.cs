using Godot;
using System;
using System.Collections.Generic;

public partial class FilterButtonsContainer : HBoxContainer
{
	[Signal]
	public delegate void FilterSelectedEventHandler(string filter);

	[ExportGroup("Buttons")]
	[Export] private Button All;
	[Export] private Button Weapon;
	[Export] private Button Ammo;
	[Export] private Button Consumable;
	[Export] private Button Junk;

	[ExportGroup("Styles")]
	[Export] private Color NormalColor = new(0.7f, 0.7f, 0.7f);
	[Export] private Color HoverColor = new(0.2f, 0.9f, 1f);
	[Export] private Color SelectedColor = new(0f, 1f, 1f);

	[Export] private Vector2 NormalScale = Vector2.One;
	[Export] private Vector2 HoverScale = new(1.05f, 1.05f);
	[Export] private Vector2 SelectedScale = new(1.1f, 1.1f);

	private readonly List<Button> Buttons = new();

	private Button SelectedButton;

	public override void _Ready()
	{
		Buttons.Add(All);
		Buttons.Add(Weapon);
		Buttons.Add(Ammo);
		Buttons.Add(Consumable);
		Buttons.Add(Junk);
		ConnectButton(All, "all");
		ConnectButton(Weapon, "weapon");
		ConnectButton(Ammo, "ammo");
		ConnectButton(Consumable, "consumable");
		ConnectButton(Junk, "junk");
		SelectButton(All);
	}

	private void ConnectButton(Button button, string filterName)
	{
		if (button == null)
			return;

		button.Pressed += () =>
		{
			SelectButton(button);

			EmitSignal(
				SignalName.FilterSelected,
				filterName
			);
		};

		button.MouseEntered += () =>
		{
			if (button == SelectedButton)
				return;

			button.Modulate = HoverColor;
			button.Scale = HoverScale;
		};

		button.MouseExited += () =>
		{
			if (button == SelectedButton)
				return;

			button.Modulate = NormalColor;
			button.Scale = NormalScale;
		};

		button.Modulate = NormalColor;
		button.Scale = NormalScale;
	}

	private void SelectButton(Button selected)
	{
		SelectedButton = selected;

		foreach (var button in Buttons)
		{
			if (button == null)
				continue;

			bool isSelected = button == selected;

			button.Modulate =
				isSelected
				? SelectedColor
				: NormalColor;

			button.Scale =
				isSelected
				? SelectedScale
				: NormalScale;
		}
	}
}