using Godot;
using System;
using System.Collections.Generic;

public partial class Map : MarginContainer
{
	[Export] Vector2 MapSize;

	PlayerObject Player;
	[Export] Sprite2D PlayerIcon;

	Rect2 WorldBound;

	private BaseEventArea hoveredZone = null;
	private BaseEventArea playerZone = null;

	private class ZoneUI
	{
		public Node Root;
		public Polygon2D Fill;
		public Line2D Outline;
		public Label Label;
		public Vector2[] MapPoints;
		public Color BaseColor;
	}

	private Dictionary<BaseEventArea, ZoneUI> zoneMap = new();

	public override void _Ready()
	{
		ProcessMode = ProcessModeEnum.Always;

		var players = GetTree().GetNodesInGroup("PlayerObject");
		if (players.Count > 0)
			Player = players[0] as PlayerObject;

		WorldBound = GameManager.Instance.WorldBounds;

		PackedScene MapEventArea = GD.Load<PackedScene>("res://Scenes/UI/MapEventArea.tscn");

		foreach (BaseEventArea area in GetTree().GetNodesInGroup("EventArea"))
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
				Vector2 normalized = (worldPoint - WorldBound.Position) / WorldBound.Size;

				mapPoints[i] = new Vector2(
					normalized.X * MapSize.X,
					normalized.Y * MapSize.Y
				);
			}
			Color baseColor = GenerateZoneColor(area.GetInstanceId().GetHashCode());
			Color fillColor = baseColor;
			fillColor.A = 0.15f;
			fill.Color = fillColor;

			// Outline
			outline.Points = mapPoints;
			outline.Closed = true;
			outline.Width = 4;
			outline.DefaultColor = baseColor.Lightened(0.2f);

			// Label
			Vector2 center = Vector2.Zero;
			foreach (var p in mapPoints)
				center += p;

			center /= mapPoints.Length;

			label.Text = area.ZoneName;
			label.Position = center - label.Size / 2;
			label.AddThemeColorOverride("font_outline_color", Colors.Black);
			label.AddThemeConstantOverride("outline_size", 6);

			ui.ZIndex = 1;

			AddChild(ui);

			zoneMap[area] = new ZoneUI
			{
				Root = ui,
				Fill = fill,
				Outline = outline,
				Label = label,
				MapPoints = mapPoints,
				BaseColor = baseColor
			};
		}
	}

	public override void _Process(double delta)
	{
		if (Player == null) return;

		UpdatePlayerIcon();
		UpdateHover();
		UpdatePlayerZone();
	}

	private void UpdatePlayerIcon()
	{
		Vector2 normalized = (Player.GlobalPosition - WorldBound.Position) / WorldBound.Size;

		normalized.X = Mathf.Clamp(normalized.X, 0f, 1f);
		normalized.Y = Mathf.Clamp(normalized.Y, 0f, 1f);

		Vector2 mapPos = new Vector2(
			normalized.X * MapSize.X,
			normalized.Y * MapSize.Y
		);

		PlayerIcon.Position = mapPos - PlayerIcon.Texture.GetSize() / 2;
		PlayerIcon.Rotation = Player.Rotation;
	}


	private void UpdateHover()
	{
		hoveredZone = null;

		Vector2 mouse = GetGlobalMousePosition();

		foreach (var pair in zoneMap)
		{
			var area = pair.Key;
			var ui = pair.Value;

			bool inside = IsPointInPolygon(mouse, ui.MapPoints);

			if (inside)
			{
				hoveredZone = area;
				ApplyHover(ui, true);
			}
			else
			{
				ApplyHover(ui, false);
			}
		}
	}

	private void ApplyHover(ZoneUI ui, bool hovered)
	{
		if (hovered)
		{
			ui.Fill.Color = ui.BaseColor.Lightened(0.25f);
			ui.Outline.Width = 6;
			ui.Outline.DefaultColor = ui.BaseColor.Lightened(0.6f);
		}
		else
		{
			ui.Fill.Color = new Color(ui.BaseColor.R, ui.BaseColor.G, ui.BaseColor.B, 0.15f);
			ui.Outline.Width = 4;
			ui.Outline.DefaultColor = ui.BaseColor.Lightened(0.2f);
		}
	}


	private void UpdatePlayerZone()
	{
		playerZone = null;

		Vector2 playerPos = PlayerIcon.Position;

		foreach (var pair in zoneMap)
		{
			var area = pair.Key;
			var ui = pair.Value;

			if (IsPointInPolygon(playerPos, ui.MapPoints))
			{
				playerZone = area;
				ApplyPlayerZone(ui, true);
			}
			else
			{
				ApplyPlayerZone(ui, false);
			}
		}
	}

	private void ApplyPlayerZone(ZoneUI ui, bool active)
	{
		if (active)
		{
			ui.Outline.Width = 8;
			ui.Outline.DefaultColor = ui.BaseColor.Lightened(0.8f);
		}
		else
		{
			ui.Outline.Width = 4;
			ui.Outline.DefaultColor = ui.BaseColor.Lightened(0.2f);
		}
	}


	private Color GenerateZoneColor(int seed)
	{
		var rng = new Random(seed);

		float hue = (float)(rng.NextDouble() * 0.25 + 0.55);   // cool palette
		float sat = (float)(rng.NextDouble() * 0.25 + 0.55);
		float val = (float)(rng.NextDouble() * 0.15 + 0.75);

		return Color.FromHsv(hue, sat, val);
	}


	private bool IsPointInPolygon(Vector2 point, Vector2[] polygon)
	{
		bool inside = false;

		for (int i = 0, j = polygon.Length - 1; i < polygon.Length; j = i++)
		{
			if (((polygon[i].Y > point.Y) != (polygon[j].Y > point.Y)) &&
				(point.X < (polygon[j].X - polygon[i].X) *
				(point.Y - polygon[i].Y) /
				(polygon[j].Y - polygon[i].Y + 0.0001f) + polygon[i].X))
			{
				inside = !inside;
			}
		}

		return inside;
	}
}