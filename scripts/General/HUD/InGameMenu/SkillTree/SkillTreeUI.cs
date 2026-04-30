using Godot;
using System.Collections.Generic;
using System.Linq;

public partial class SkillTreeUI : Node2D
{
	private SkillTreeManager tree;

	[Export] private Camera2D Camera2D;
	[Export] private Node2D LinesRoot;

	[Export] public Godot.Collections.Array<SkillNodeData> SkillButtons;
	[Export] public ToolTip ToolTip;
	[Export] public PackedScene SkillNodeScene;

	[Export] private float DragSpeed = 1.8f;
	[Export] private float ZoomSpeed = 1.25f;

	private bool dragging = false;
	private Vector2 lastMousePos;

	private Dictionary<SkillNodeData, SkillNode> nodes = new();
	private Dictionary<SkillNodeData, List<SkillNodeData>> graph = new();
	private List<Line2D> lines = new();

	public static readonly Color Locked = new("#ff0000");
	public static readonly Color Available = new("#ffd966");
	public static readonly Color Unlocked = new("#00ff4d");


	public override void _Ready()
	{
		Camera2D.MakeCurrent();

		var player = GetTree().GetFirstNodeInGroup("PlayerObject") as PlayerObject;
		if (player == null)
		{
			return;
		}

		tree = player.GetNode<SkillTreeManager>("SkillTreeManager");

		SpawnNodes();
		graph = SkillGraph.Build(SkillButtons);

		SkillLayout.Radial(nodes, graph, 240);
		SkillConnection.Update(this, LinesRoot, lines, nodes, graph, GetLineColor);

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
				Vector2 before = Camera2D.GetGlobalMousePosition();

				if (mb.ButtonIndex == MouseButton.WheelUp)
					Camera2D.Zoom *= (1f / ZoomSpeed);

				if (mb.ButtonIndex == MouseButton.WheelDown)
					Camera2D.Zoom *= ZoomSpeed;

				Camera2D.Zoom = Camera2D.Zoom.Clamp(
					new Vector2(0.5f, 0.5f),
					new Vector2(2f, 2f)
				);

				Vector2 after = Camera2D.GetGlobalMousePosition();
				Camera2D.Position += (before - after);
			}
		}

		if (e is InputEventMouseMotion motion && dragging)
		{
			Vector2 delta = motion.Position - lastMousePos;

			Camera2D.Position -= delta * Camera2D.Zoom * DragSpeed;

			lastMousePos = motion.Position;

			SkillConnection.Update(this, LinesRoot, lines, nodes, graph, GetLineColor);
		}
	}


	private void SpawnNodes()
	{
		nodes.Clear();

		if (SkillButtons == null) return;

		foreach (var data in SkillButtons)
		{
			if (data == null) continue;

			var node = SkillNodeScene.Instantiate<SkillNode>();
			AddChild(node);

			node.Init(data, tree, this, ToolTip);

			nodes[data] = node;
		}
	}



	private Color GetLineColor(SkillNodeData node)
	{
		if (node.IsUnlocked)
			return Unlocked;

		if (tree.CanUnlock(node))
			return Available;

		return Locked;
	}



	public void RefreshAll()
	{
		foreach (var n in nodes.Values)
			n.UpdateState();

		SkillConnection.Update(this, LinesRoot, lines, nodes, graph, GetLineColor);
	}

}