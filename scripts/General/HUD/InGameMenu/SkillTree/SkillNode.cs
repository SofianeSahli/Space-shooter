using Godot;

public partial class SkillNode : Node2D
{
    public SkillNodeData SkillNodeData;
    private SkillTreeManager tree;
    private SkillTreeUI ui;
    [Export]
    public PanelContainer HoverablePanel;
    [Export]
    TextureRect Button;
    [Export]
    Label Label;
    private ToolTip Tooltip;
    [Export]
    private StyleBoxTexture unlockedStyle;
    [Export]
    private StyleBoxTexture unlockableStyle;
    [Export]
    private StyleBoxTexture blockedStyle;

    [Export]
    private StyleBoxTexture unlockedStyleAbility;
    [Export]
    private StyleBoxTexture unlockableStyleAbility;
    [Export]
    private StyleBoxTexture blockedStyleAbility;
    private bool IsShowingToolTip = false;
    public void Init(SkillNodeData SkillNodeData, SkillTreeManager manager, SkillTreeUI treeUI, ToolTip toolTip)
    {
        Tooltip = toolTip;
        this.SkillNodeData = SkillNodeData;
        tree = manager;
        ui = treeUI;
        Label.Text = SkillNodeData.Skill.Name;
        HoverablePanel.GuiInput += Pressed;

        Button.Texture = SkillNodeData.Skill.Icon;
        UpdateState();
        HoverablePanel.MouseEntered += OnHoverEnter;
        HoverablePanel.MouseExited += OnHoverExit;
    }

    public void Pressed(InputEvent @event)
    {
        if (@event is InputEventMouseButton mb &&
            mb.Pressed &&
            mb.ButtonIndex == MouseButton.Left)
        {
            SkillNodeData.IsUnlocked = tree.Unlock(SkillNodeData);
            ui.RefreshAll();
        }
    }

    public void UpdateState()
    {
        var style = unlockedStyle;
        if (tree.IsUnlocked(SkillNodeData))
        {
            Modulate = Colors.White;
            style = SkillNodeData.Skill.Ability != null ? unlockedStyleAbility : unlockedStyle;
        }
        else if (tree.CanUnlock(SkillNodeData))
        {
            Modulate = Colors.LightGray;
            style = SkillNodeData.Skill.Ability != null ? unlockableStyleAbility : unlockableStyle;
        }
        else
        {
            Modulate = Colors.DarkGray;
            style = SkillNodeData.Skill.Ability != null ? blockedStyleAbility : blockedStyle;

        }

        //Button.Disabled = !tree.CanUnlock(SkillNodeData);
        HoverablePanel.AddThemeStyleboxOverride("panel", style);
    }
    public override void _Process(double delta)
    {
        if (IsShowingToolTip)
        {
            Tooltip.Position = GetGlobalMousePosition();
        }
    }
    private void OnHoverEnter()
    {
        if (IsShowingToolTip)
            return;

        Vector2 pos = GetGlobalMousePosition();
        Vector2 screen = GetViewportRect().Size;

        if (pos.X + Tooltip.Size.X > screen.X)
            pos.X -= Tooltip.Size.X;

        if (pos.Y + Tooltip.Size.Y > screen.Y)
            pos.Y -= Tooltip.Size.Y;
        IsShowingToolTip = true;
        Tooltip.ShowTooltip(SkillNodeData.Skill.Description, pos);

    }
    private void OnHoverExit()
    {
        if (!IsShowingToolTip)
            return;

        Tooltip.HideTooltip();
        IsShowingToolTip = false;
    }
}