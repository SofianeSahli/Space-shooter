using Godot;
using System;

public partial class SkillNode : Node2D
{
    public SkillNodeData SkillNodeData;
    private SkillTreeManager tree;
    private SkillTreeUI ui;

    [Export] public PanelContainer HoverablePanel;
    [Export] public TextureRect Icon;

    private ToolTip Tooltip;

    [Export] private StyleBoxTexture unlockedStyle;
    [Export] private StyleBoxTexture unlockableStyle;
    [Export] private StyleBoxTexture blockedStyle;

    [Export] private StyleBoxTexture unlockedStyleAbility;
    [Export] private StyleBoxTexture unlockableStyleAbility;
    [Export] private StyleBoxTexture blockedStyleAbility;

    private bool isShowingToolTip = false;
    private Tween tween;

    public void Init(SkillNodeData data, SkillTreeManager manager, SkillTreeUI treeUI, ToolTip toolTip)
    {
        SkillNodeData = data;
        tree = manager;
        ui = treeUI;
        Tooltip = toolTip;

        Icon.Texture = SkillNodeData.Skill.Icon;

        HoverablePanel.GuiInput += OnGuiInput;
        HoverablePanel.MouseEntered += OnHoverEnter;
        HoverablePanel.MouseExited += OnHoverExit;

        UpdateState();
    }

    private void OnGuiInput(InputEvent @event)
    {
        if (@event is InputEventMouseButton mb &&
            mb.Pressed &&
            mb.ButtonIndex == MouseButton.Left)
        {
            bool unlocked = tree.Unlock(SkillNodeData);
            SkillNodeData.IsUnlocked = unlocked;

            ui.RefreshAll();
            UpdateState();
        }
    }

    public void UpdateState()
    {
        StyleBoxTexture style;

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

        HoverablePanel.AddThemeStyleboxOverride("panel", style);
    }

    private void OnHoverEnter()
    {
        if (isShowingToolTip) return;

        isShowingToolTip = true;
        Tooltip.ShowTooltip(
            SkillNodeData.Skill.Name,
            SkillNodeData.Skill.Description
        );

        AnimateScale(new Vector2(1.08f, 1.08f));
    }

    private void OnHoverExit()
    {
        if (!isShowingToolTip) return;

        isShowingToolTip = false;
        Tooltip.HideTooltip();

        AnimateScale(Vector2.One);
    }

    private void AnimateScale(Vector2 targetScale)
    {
        if (tween != null && tween.IsRunning())
            tween.Kill();

        tween = CreateTween();
        tween.SetEase(Tween.EaseType.Out);
        tween.SetTrans(Tween.TransitionType.Cubic);

        tween.TweenProperty(this, "scale", targetScale, 0.25f);
    }
}