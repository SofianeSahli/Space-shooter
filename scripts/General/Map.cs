using Godot;
using System;

public partial class Map : CanvasLayer
{

	Vector2 MapSize;
	PlayerObject Player;
	Sprite2D PlayerIcon;
	MarginContainer MapContainer;
	//
	public override void _Ready()
	{
		ProcessMode = ProcessModeEnum.Always;
		ProcessMode = ProcessModeEnum.Always;
		PlayerIcon = GetNode<Sprite2D>("Control/MapContainer/PlayerIcon");
		var players = GetTree().GetNodesInGroup("PlayerObject");
		MapSize = GetNode<Control>("Control").Size;
		MapContainer = GetNode<MarginContainer>("Control/MapContainer");
		if (players.Count > 0)
		{
			Player = (players[0] as PlayerObject);
		}

		var zones = GetTree().GetNodesInGroup("EventArea");
		Rect2 worldBounds = GameManager.Instance.WorldBounds;
		PackedScene MapEventArea = GD.Load<PackedScene>("res://Scenes/UI/MapEventArea.tscn");
		foreach (BaseEventArea area in zones)
		{
			var ui = MapEventArea.Instantiate<Node2D>();

			var fill = ui.GetNode<Polygon2D>("Polygon2D");
			var outline = ui.GetNode<Line2D>("Outline");
			var label = ui.GetNode<Label>("Name");

			var collision = area.GetNode<CollisionPolygon2D>("CollisionShape2D");

			Vector2[] worldPoints = collision.Polygon;
			Vector2[] mapPoints = new Vector2[worldPoints.Length];

			for (int i = 0; i < worldPoints.Length; i++)
			{
				Vector2 worldPoint = collision.ToGlobal(worldPoints[i]);

				Vector2 normalized = (worldPoint - worldBounds.Position) / worldBounds.Size;

				mapPoints[i] = new Vector2(
					normalized.X * MapSize.X,
					(1f - normalized.Y) * MapSize.Y
				);
			}

			// 🎨 --- FILL (soft transparent) ---
			Color fillColor = area.Color;
			fillColor.A = 0.15f;

			fill.Polygon = mapPoints;
			fill.Color = fillColor;

			// 🔲 --- OUTLINE (strong + clean) ---
			outline.Points = mapPoints;
			outline.Closed = true;
			outline.Width = 3;

			Color outlineColor = area.Color;
			outlineColor.A = 0.9f;

			outline.DefaultColor = outlineColor;

			// ✨ --- OPTIONAL GLOW (fake) ---
			outline.Width = 4;
			outline.DefaultColor = outlineColor.Lightened(0.2f);

			// 🏷️ --- LABEL (better centering) ---
			Vector2 center = Vector2.Zero;
			foreach (var p in mapPoints)
				center += p;

			center /= mapPoints.Length;

			label.Text = area.ZoneName;
			label.HorizontalAlignment = HorizontalAlignment.Center;
			label.VerticalAlignment = VerticalAlignment.Center;

			label.Size = new Vector2(220, 60);
			label.Position = center - label.Size / 2;

			// ✨ nicer readability
			label.Modulate = Colors.White;
			label.AddThemeColorOverride("font_outline_color", Colors.Black);
			label.AddThemeConstantOverride("outline_size", 6);

			// 📌 layering (zones below player)
			ui.ZIndex = 1;

			MapContainer.AddChild(ui);
		}
	}
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Input(InputEvent @event)
	{

		if (Input.IsActionJustPressed("Map"))
		{
			ToggleMap();
		}
	}

	public override void _Process(double delta)
	{
		Rect2 worldBounds = GameManager.Instance.WorldBounds;

		Vector2 normalized = (Player.GlobalPosition - worldBounds.Position) / worldBounds.Size;

		Vector2 mapPos = new Vector2(
			normalized.X * MapSize.X,
			normalized.Y * MapSize.Y
		);

		PlayerIcon.Position = mapPos - PlayerIcon.Texture.GetSize() / 2;

		// rotation
		PlayerIcon.Rotation = Player.Rotation;
	}

	private void ToggleMap()
	{
		Visible = !Visible;
		GetTree().Paused = Visible;
	}
}
