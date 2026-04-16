using Godot;

public partial class SkillNode : PanelContainer
{
    public SkillsData Skill;
    private SkillTreeManager tree;
    private SkillTreeUI ui;
    [Export]
    PanelContainer HoverablePanel;
    [Export]
    TextureButton Button;
    [Export]
    Label Label;
    private ToolTip Tooltip;
    public void Init(SkillsData skill, SkillTreeManager manager, SkillTreeUI treeUI, ToolTip toolTip)
    {
        Tooltip = toolTip;
        Skill = skill;
        tree = manager;
        ui = treeUI;

        Label.Text = skill.Name;
        Button.Pressed += Pressed;
        UpdateState();
    }

    public void Pressed()
    {
        tree.Unlock(Skill);
        ui.RefreshAll();
    }

    public void UpdateState()
    {
        if (tree.IsUnlocked(Skill))
            Modulate = Colors.White;
        else if (tree.CanUnlock(Skill))
            Modulate = Colors.LightGray;
        else
            Modulate = Colors.DarkGray;

        Button.Disabled = !tree.CanUnlock(Skill);
    }

    private void OnHoverEnter()
    {
        Tooltip.ShowTooltip(
            $"{Skill.Name}\nCooldown: {Skill.Ability.Cooldown}s\n{Skill.Description}",
            GetGlobalMousePosition() + new Vector2(12, 12)
        );
    }

    private void OnHoverExit()
    {
        Tooltip.HideTooltip();
    }
}