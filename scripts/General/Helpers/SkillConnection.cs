using Godot;
using System;
using System.Collections.Generic;

public static class SkillConnection
{
    public static void Update(
        Node2D root,
        Node2D lineRoot,
        List<Line2D> lines,
        Dictionary<SkillNodeData, SkillNode> nodes,
        Dictionary<SkillNodeData, List<SkillNodeData>> graph,
        System.Func<SkillNodeData, Color> colorFunc)
    {
        int index = 0;

        foreach (var pair in graph)
        {
            var to = pair.Key;

            foreach (var from in pair.Value)
            {
                if (!nodes.ContainsKey(to) || !nodes.ContainsKey(from))
                    continue;

                // 🔥 CREATE LINE IF MISSING
                if (index >= lines.Count)
                {
                    var newLine = new Line2D
                    {
                        Width = 2,
                        ZIndex = 1
                    };

                    lineRoot.AddChild(newLine);
                    lines.Add(newLine);
                }

                var line = lines[index++];

                Vector2 a = nodes[from].GlobalPosition;
                Vector2 b = nodes[to].GlobalPosition;

                Vector2 dir = (b - a).Normalized();

                float dist = a.DistanceTo(b);
                float shorten = Mathf.Clamp(dist * 0.15f, 20f, 60f);

                Vector2 start = a + dir * shorten;
                Vector2 end = b - dir * shorten;

                line.Points = new[]
                {
                lineRoot.ToLocal(start),
                lineRoot.ToLocal(end)
            };

                line.DefaultColor = colorFunc(to);
            }
        }

        // 🔥 CLEAN EXTRA LINES
        for (int i = index; i < lines.Count; i++)
            lines[i].QueueFree();

        if (index < lines.Count)
            lines.RemoveRange(index, lines.Count - index);
    }
}