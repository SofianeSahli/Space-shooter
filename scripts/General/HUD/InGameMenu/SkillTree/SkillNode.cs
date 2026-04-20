using Godot;

public partial class SkillNode : PanelContainer
{
    public SkillNodeData SkillNodeData;
    private SkillTreeManager tree;
    private SkillTreeUI ui;
    [Export]
    PanelContainer HoverablePanel;
    [Export]
    TextureButton Button;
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
        GD.Print(Tooltip);

        this.SkillNodeData = SkillNodeData;
        tree = manager;
        ui = treeUI;
        Label.Text = SkillNodeData.Skill.Name;
        Button.Pressed += Pressed;
        Button.TextureNormal = SkillNodeData.Skill.Icon;
        UpdateState();
        MouseEntered += OnHoverEnter;
        MouseExited += OnHoverExit;
    }

    public void Pressed()
    {
        SkillNodeData.IsUnlocked = tree.Unlock(SkillNodeData);
        ui.RefreshAll();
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

        Button.Disabled = !tree.CanUnlock(SkillNodeData);
        AddThemeStyleboxOverride("panel", style);
    }

    private void OnHoverEnter()
    {
        if (IsShowingToolTip)
            return;
        Tooltip.ShowTooltip(
           "dadza",
            GetGlobalMousePosition() + new Vector2(12, 12)
        );
        IsShowingToolTip = !IsShowingToolTip;
    }

    private void OnHoverExit()
    {
        IsShowingToolTip = !IsShowingToolTip;
        Tooltip.HideTooltip();
    }
}