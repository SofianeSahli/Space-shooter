using Godot;
using System.Collections.Generic;

public partial class Radar : Panel
{
    [Export] public Node2D Player;
    [Export] public float RadarRadius = 150f;
    [Export] public float WorldRange = 2000f;

    [Export] public float SweepSpeed = 2.5f;
    [Export] public float SweepWidth = 1f;
    [Export] public float DetectionDuration = 1.0f;

    private ColorRect Background;
    private Control Compass;
    private ShaderMaterial RadarMaterial;

    private float SweepAngle = 0f;

    private readonly List<Node2D> targets = new();
    private readonly Dictionary<Node2D, float> detectionTimers = new();
    private readonly List<Node2D> tempKeys = new();

    private Vector2 cachedCenter;
    private float cachedRadius;

    private static readonly Color EnemyColor = new(1f, 0.3f, 0.3f);
    private static readonly Color DetectedColor = new(1f, 0.9f, 0.2f);

    public override void _Ready()
    {
        if (Player == null)
            Player = GetTree().GetFirstNodeInGroup("PlayerObject") as Node2D;

        Compass = GetNodeOrNull<Control>("Compass");
        Background = GetNode<ColorRect>("Radar");
        RadarMaterial = Background?.Material as ShaderMaterial;

        AddToGroup("Radar"); 
    }

    public override void _Process(double delta)
    {
        if (Player == null) return;

        float dt = (float)delta;

        // Cache values
        cachedCenter = Size / 2f;
        cachedRadius = Mathf.Min(Size.X, Size.Y) / 2f;

        // Rotate compass
        if (Compass != null)
        {
            Compass.PivotOffset = Compass.Size / 2f;
            Compass.Rotation = -Player.GlobalRotation;
        }

        // Sweep animation
        SweepAngle += SweepSpeed * dt;
        SweepAngle = Mathf.Wrap(SweepAngle, 0, Mathf.Tau);

        float finalAngle = SweepAngle - Player.GlobalRotation;

        if (RadarMaterial != null)
        {
            RadarMaterial.SetShaderParameter("sweep_angle", finalAngle);
            RadarMaterial.SetShaderParameter("sweep_width", SweepWidth);
        }

        // Update detection timers (no allocations)
        tempKeys.Clear();
        foreach (var k in detectionTimers.Keys)
            tempKeys.Add(k);

        foreach (var key in tempKeys)
        {
            detectionTimers[key] -= dt;

            if (detectionTimers[key] <= 0)
                detectionTimers.Remove(key);
        }

        QueueRedraw();
    }

    public override void _Draw()
    {
        if (Player == null) return;

        foreach (var target in targets)
        {
            if (target == null || !IsInstanceValid(target)) continue;

            Vector2 offset = target.GlobalPosition - Player.GlobalPosition;
            float distance = offset.Length();

            if (distance > WorldRange) continue;

            Vector2 dir = offset / distance;

            float safeRadius = cachedRadius * 0.9f;
            float scaledDist = Mathf.Min(distance, WorldRange);

            Vector2 radarPos = dir * (scaledDist / WorldRange) * safeRadius;
            radarPos = radarPos.Rotated(-Player.GlobalRotation);

            Vector2 finalPos = cachedCenter + radarPos;

            float relativeRotation = target.GlobalRotation - Player.GlobalRotation;

            float angleToTarget = Mathf.Atan2(offset.Y, offset.X);
            float diff = Mathf.AngleDifference(SweepAngle, angleToTarget);

            bool detectedNow = Mathf.Abs(diff) < 0.2f;

            if (detectedNow)
                detectionTimers[target] = DetectionDuration;

            bool detected = detectionTimers.ContainsKey(target);

            Color color = detected ? DetectedColor : EnemyColor;

            DrawTriangle(finalPos, relativeRotation, 6f, color);

            if (detected)
            {
                float t = detectionTimers[target] / DetectionDuration;

                float pulseSize = Mathf.Lerp(12f, 4f, 1f - t);
                Color pulseColor = new Color(1, 1, 0, t);

                DrawArc(finalPos, pulseSize, 0, Mathf.Tau, 16, pulseColor, 2);
            }
        }

        // Player center
        DrawTriangle(cachedCenter, 0f, 8f, Colors.Green);
    }

    private void DrawTriangle(Vector2 position, float rotation, float size, Color color)
    {
        Vector2[] points = new Vector2[]
        {
            new Vector2(0, -size),
            new Vector2(size * 0.6f, size),
            new Vector2(-size * 0.6f, size)
        };

        for (int i = 0; i < points.Length; i++)
            points[i] = points[i].Rotated(rotation) + position;

        DrawPolygon(points, new Color[] { color });
    }

    // 🔥 REGISTER / UNREGISTER SYSTEM (NO MORE GROUP SCAN)

    public void RegisterTarget(Node2D target)
    {
        if (!targets.Contains(target))
            targets.Add(target);
    }

    public void UnregisterTarget(Node2D target)
    {
        targets.Remove(target);
        detectionTimers.Remove(target);
    }
}