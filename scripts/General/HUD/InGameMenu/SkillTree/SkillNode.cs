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
    public void Init(SkillNodeData SkillNodeData, SkillTreeManager manager, SkillTreeUI treeUI, ToolTip toolTip)
    {
        Tooltip = toolTip;
        this.SkillNodeData = SkillNodeData;
        tree = manager;
        ui = treeUI;

        Label.Text = SkillNodeData.Skill.Name;
        Button.Pressed += Pressed;
        Button.TextureNormal = SkillNodeData.Skill.Icon;
        UpdateState();
    }

    public void Pressed()
    {
        SkillNodeData.IsUnlocked = tree.Unlock(SkillNodeData);
        ui.RefreshAll();
    }

    public void UpdateState()
    {
        if (tree.IsUnlocked(SkillNodeData))
            Modulate = Colors.White;
        else if (tree.CanUnlock(SkillNodeData))
            Modulate = Colors.LightGray;
        else
            Modulate = Colors.DarkGray;
        GD.Print("unlockable", tree.CanUnlock(SkillNodeData));
        Button.Disabled = !tree.CanUnlock(SkillNodeData);

    }

    private void OnHoverEnter()
    {
        Tooltip.ShowTooltip(
            $"{SkillNodeData.Skill.Name}\nCooldown: {SkillNodeData.Skill.Ability.Cooldown}s\n{SkillNodeData.Skill.Description}",
            GetGlobalMousePosition() + new Vector2(12, 12)
        );
    }

    private void OnHoverExit()
    {
        Tooltip.HideTooltip();
    }
}