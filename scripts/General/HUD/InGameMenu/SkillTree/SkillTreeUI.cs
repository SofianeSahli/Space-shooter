using Godot;
using System.Collections.Generic;

public partial class SkillTreeUI : Control
{

    private SkillTreeManager tree;

    [Export] private Camera2D Camera2D;
    [Export] public SkillButtonBinding[] SkillButtons;
    [Export] public ToolTip ToolTip; 
    private bool dragging = false;
    private Vector2 lastMousePos;

    private Dictionary<SkillsData, SkillNode> buttons = new();

    public override void _Ready()
    {
        Camera2D.MakeCurrent();

        var player = GetTree().GetFirstNodeInGroup("PlayerObject") as PlayerObject;

        if (player == null)
        {
            GD.PrintErr("Player not found in group 'PlayerObject'");
            return;
        }

        //   tree = player.GetNode<SkillTreeManager>("SkillTreeManager");

        BindButtons();
    }

    public override void _Input(InputEvent e)
    {
        // 👉 Mouse button handling (drag + zoom)
        if (e is InputEventMouseButton mb)
        {
            // Dragging
            if (mb.ButtonIndex == MouseButton.Left)
            {
                dragging = mb.Pressed;
                lastMousePos = mb.Position;
            }

            // Zoom
            if (mb.Pressed)
            {
                Vector2 mouseBefore = Camera2D.GetGlobalMousePosition();

                if (mb.ButtonIndex == MouseButton.WheelUp)
                    Camera2D.Zoom *= 0.9f;

                if (mb.ButtonIndex == MouseButton.WheelDown)
                    Camera2D.Zoom *= 1.1f;

                Camera2D.Zoom = Camera2D.Zoom.Clamp(
                    new Vector2(0.5f, 0.5f),
                    new Vector2(2f, 2f)
                );

                // 👉 Keep zoom centered on mouse (important polish)
                Vector2 mouseAfter = Camera2D.GetGlobalMousePosition();
                Camera2D.Position += (mouseBefore - mouseAfter);
            }
        }

        // 👉 Drag movement
        if (e is InputEventMouseMotion motion && dragging)
        {
            Vector2 delta = motion.Position - lastMousePos;

            Camera2D.Position -= delta * Camera2D.Zoom;

            lastMousePos = motion.Position;
        }
    }

    private void BindButtons()
    {
        if (SkillButtons == null || SkillButtons.Length == 0)
            return;
        foreach (var binding in SkillButtons)
        {
            var button = GetNode<SkillNode>(binding.ButtonPath);

            button.Init(binding.Skill, tree, this, ToolTip);

            buttons[binding.Skill] = button;
        }
    }

    public void RefreshAll()
    {
        foreach (var btn in buttons.Values)
            btn.UpdateState();
    }
}