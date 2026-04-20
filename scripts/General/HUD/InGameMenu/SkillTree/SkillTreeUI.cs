using Godot;
using System.Collections.Generic;
using System.Linq;

public partial class SkillTreeUI : Node2D
{
	private SkillTreeManager tree;

	[Export] private Camera2D Camera2D;
	[Export] private Node2D LinesRoot; // 🔥 container for lines
	[Export] public Godot.Collections.Array<SkillButtonBinding> SkillButtons;
	[Export] public ToolTip ToolTip;

	private bool dragging = false;
	private Vector2 lastMousePos;

	private Dictionary<SkillNodeData, SkillNode> buttons = new();
	private List<Line2D> lines = new();
	public static readonly Color Locked = new Color("#ff0000");
	public static readonly Color Available = new Color("#ffd966");
	public static readonly Color Unlocked = new Color("#00ff4d");
	public override void _Ready()
	{
		Camera2D.MakeCurrent();

		var player = GetTree().GetFirstNodeInGroup("PlayerObject") as PlayerObject;
		if (player == null)
		{
			GD.PrintErr("Player not found in group 'PlayerObject'");
			return;
		}

		tree = player.GetNode<SkillTreeManager>("SkillTreeManager");
		BindButtons();
		CreateConnections();
		RefreshAll();
	}

	public override void _Input(InputEvent e)
	{
		if (e is InputEventMouseButton mb)
		{
			if (mb.ButtonIndex == MouseButton.Left)
			{
				dragging = mb.Pressed;
				lastMousePos = mb.Position;
			}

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
				Vector2 mouseAfter = Camera2D.GetGlobalMousePosition();
				Camera2D.Position += (mouseBefore - mouseAfter);
			}
		}

		// Drag movement
		if (e is InputEventMouseMotion motion && dragging)
		{
			Vector2 delta = motion.Position - lastMousePos;
			Camera2D.Position -= delta * Camera2D.Zoom;
			lastMousePos = motion.Position;
			UpdateConnections();

		}
	}

	private void BindButtons()
	{
		if (SkillButtons == null || SkillButtons.Any() == false)
			return;

		foreach (var binding in SkillButtons)
		{
			if (binding == null || binding.SkillNodeData == null)
				continue;

			var button = GetNodeOrNull<SkillNode>(binding.ButtonPath);
			if (button == null)
			{
				GD.PrintErr($"SkillNode not found at path: {binding.ButtonPath}");
				continue;
			}

			button.Init(binding.SkillNodeData, tree, this, ToolTip);
			buttons[binding.SkillNodeData] = button;
		}
	}

	private void CreateConnections()
	{
		foreach (var pair in buttons)
		{
			var nodeData = pair.Key;

			if (nodeData.Requirements == null)
				continue;

			foreach (var req in nodeData.Requirements)
			{
				if (!buttons.ContainsKey(req))
					continue;

				var line = new Line2D();
				line.Width = 2;
				line.DefaultColor = Locked;
				line.ZIndex = 1;
				LinesRoot.AddChild(line);
				lines.Add(line);
			}
		}
	}

	private void UpdateConnections()
	{
		int index = 0;

		foreach (var pair in buttons)
		{
			var nodeData = pair.Key;
			var toNode = pair.Value;

			if (nodeData.Requirements == null)
				continue;

			foreach (var req in nodeData.Requirements)
			{
				if (!buttons.ContainsKey(req))
					continue;

				if (index >= lines.Count)
					return;

				var fromNode = buttons[req];
				var line = lines[index];
				Vector2 fromCenter = fromNode.GlobalPosition + fromNode.Size / 2f;
				Vector2 toCenter = toNode.GlobalPosition + toNode.Size / 2f;
				Vector2 dir = (toCenter - fromCenter).Normalized();
				float fromRadius = Mathf.Min(fromNode.Size.X, fromNode.Size.Y) / 2f;
				float toRadius = Mathf.Min(toNode.Size.X, toNode.Size.Y) / 2f;
				Vector2 from = fromCenter + dir * fromRadius;
				Vector2 to = toCenter - dir * toRadius;
				from = LinesRoot.ToLocal(from);
				to = LinesRoot.ToLocal(to);
				line.Points = new Vector2[] { from, to };
				line.DefaultColor = GetLineColor(nodeData);
				index++;
			}
		}
	}
	Color GetLineColor(SkillNodeData state)
	{
		if (state.IsUnlocked)
		{
			return Unlocked;
		}
		else if (tree.CanUnlock(state))
		{
			return Available;
		}
		return Locked;
	}
	public void RefreshAll()
	{
		foreach (var btn in buttons.Values)
			btn.UpdateState();
		UpdateConnections();

	}
}
