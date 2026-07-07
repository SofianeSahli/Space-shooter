using Godot;
using System.Collections.Generic;

public partial class FilterButtonsContainer : HBoxContainer
{
    [Signal]
    public delegate void FilterSelectedEventHandler(string filter);

    [ExportGroup("Styles")]
    [Export] private Color NormalColor = new(0.7f, 0.7f, 0.7f);
    [Export] private Color HoverColor = new(0.2f, 0.9f, 1f);
    [Export] private Color SelectedColor = new(0f, 1f, 1f);

    [Export] private Vector2 NormalScale = Vector2.One;
    [Export] private Vector2 HoverScale = new(1.05f, 1.05f);
    [Export] private Vector2 SelectedScale = new(1.1f, 1.1f);

    private readonly List<Button> _buttons = new();
    private Button _selectedButton;

    public override void _Ready()
    {
        foreach (Node child in GetChildren())
        {
            if (child is Button button)
            {
                _buttons.Add(button);
                ConnectButton(button);
            }
        }

        if (_buttons.Count > 0)
            SelectButton(_buttons[0]);
    }

    private void ConnectButton(Button button)
    {
        string filterName = button.Text.ToLower();

        button.Pressed += () =>
        {
            SelectButton(button);
            EmitSignal(SignalName.FilterSelected, filterName);
        };

        button.MouseEntered += () =>
        {
            if (button == _selectedButton)
                return;

            button.Modulate = HoverColor;
            button.Scale = HoverScale;
        };

        button.MouseExited += () =>
        {
            if (button == _selectedButton)
                return;

            button.Modulate = NormalColor;
            button.Scale = NormalScale;
        };

        button.Modulate = NormalColor;
        button.Scale = NormalScale;
    }

    private void SelectButton(Button selected)
    {
        _selectedButton = selected;

        foreach (var button in _buttons)
        {
            bool isSelected = button == selected;

            button.Modulate = isSelected ? SelectedColor : NormalColor;
            button.Scale = isSelected ? SelectedScale : NormalScale;
        }
    }
}