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
		LayoutRadialPoE(240);   // 👈 ADD THIS
		CreateConnections();
		RefreshAll();   // 👈 ADD THIS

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

				Vector2 fromCenter = fromNode.GlobalPosition;
				Vector2 toCenter = toNode.GlobalPosition;

				Vector2 dir = (toCenter - fromCenter).Normalized();

				float radius = 20f; // 👈 adjust based on your node visual size

				Vector2 from = fromCenter + dir * radius;
				Vector2 to = toCenter - dir * radius;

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
	private Dictionary<SkillNodeData, int> ComputeLevels()
	{
		var levels = new Dictionary<SkillNodeData, int>();
		var queue = new Queue<SkillNodeData>();

		// Step 1: roots (no requirements)
		foreach (var node in buttons.Keys)
		{
			if (node.Requirements == null || node.Requirements.Count == 0)
			{
				levels[node] = 0;
				queue.Enqueue(node);
			}
		}

		// Step 2: BFS
		while (queue.Count > 0)
		{
			var current = queue.Dequeue();
			int currentLevel = levels[current];

			foreach (var node in buttons.Keys)
			{
				if (node.Requirements == null) continue;

				if (node.Requirements.Contains(current))
				{
					int newLevel = currentLevel + 1;

					if (!levels.ContainsKey(node) || levels[node] < newLevel)
					{
						levels[node] = newLevel;
						queue.Enqueue(node);
					}
				}
			}
		}

		return levels;
	}

	public void LayoutRadialPoE(float radiusStep = 240f, int iterations = 6)
	{
		var nodes = buttons.Keys.ToList();

		// -----------------------------
		// STEP 1: INITIAL ANGLES
		// -----------------------------
		var angle = new Dictionary<SkillNodeData, float>();

		float step = Mathf.Tau / Mathf.Max(1, nodes.Count);

		for (int i = 0; i < nodes.Count; i++)
		{
			angle[nodes[i]] = i * step;
		}

		// -----------------------------
		// STEP 2: BUILD GRAPH (BIDIRECTIONAL)
		// -----------------------------
		var neighbors = new Dictionary<SkillNodeData, List<SkillNodeData>>();

		foreach (var node in nodes)
		{
			if (!neighbors.ContainsKey(node))
				neighbors[node] = new List<SkillNodeData>();

			if (node.Requirements == null) continue;

			foreach (var req in node.Requirements)
			{
				if (!neighbors.ContainsKey(req))
					neighbors[req] = new List<SkillNodeData>();

				neighbors[node].Add(req);
				neighbors[req].Add(node); // IMPORTANT for PoE-style layout
			}
		}

		// -----------------------------
		// STEP 3: ITERATIVE RELAXATION
		// -----------------------------
		for (int iter = 0; iter < iterations; iter++)
		{
			foreach (var node in nodes)
			{
				if (!neighbors.ContainsKey(node))
					continue;

				float sumX = 0;
				float sumY = 0;
				int count = 0;

				foreach (var n in neighbors[node])
				{
					if (!angle.ContainsKey(n)) continue;

					float a = angle[n];
					sumX += Mathf.Cos(a);
					sumY += Mathf.Sin(a);
					count++;
				}

				if (count == 0)
					continue;

				float avg = Mathf.Atan2(sumY, sumX);

				// smoothing (VERY IMPORTANT for stability)
				angle[node] = Mathf.LerpAngle(angle[node], avg, 0.35f);
			}
		}

		// -----------------------------
		// STEP 4: ASSIGN RADIAL POSITIONS
		// -----------------------------
		foreach (var node in nodes)
		{
			int depth = ComputeDepth(node); // PoE uses radial depth, not tree level

			float a = angle[node];

			Vector2 pos = new Vector2(
				Mathf.Cos(a),
				Mathf.Sin(a)
			) * (depth * radiusStep);

			buttons[node].Position = pos;
		}

		UpdateConnections();
	}
	private int ComputeDepth(SkillNodeData node)
	{
		var visited = new HashSet<SkillNodeData>();
		var queue = new Queue<(SkillNodeData node, int depth)>();

		queue.Enqueue((node, 0));

		int min = int.MaxValue;

		while (queue.Count > 0)
		{
			var (current, depth) = queue.Dequeue();

			if (visited.Contains(current))
				continue;

			visited.Add(current);

			if (current.Requirements == null || current.Requirements.Count == 0)
			{
				min = Mathf.Min(min, depth);
			}
			else
			{
				foreach (var req in current.Requirements)
				{
					queue.Enqueue((req, depth + 1));
				}
			}
		}

		return min == int.MaxValue ? 0 : min;
	}
	public void RefreshAll()
	{
		foreach (var btn in buttons.Values)
			btn.UpdateState();
		UpdateConnections();

	}
}
