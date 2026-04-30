using Godot;
using System.Collections.Generic;
using System.Linq;

public static class SkillLayout
{
	public static void Radial(
		Dictionary<SkillNodeData, SkillNode> nodes,
		Dictionary<SkillNodeData, List<SkillNodeData>> graph,
		float radiusStep,
		int iterations = 12)
	{
		var keys = nodes.Keys.ToList();
		var angle = new Dictionary<SkillNodeData, float>();
		float step = Mathf.Tau / Mathf.Max(1, keys.Count);

		for (int i = 0; i < keys.Count; i++)
			angle[keys[i]] = i * step;

		var neighbors = new Dictionary<SkillNodeData, List<SkillNodeData>>();

		foreach (var n in keys)
		{
			if (!neighbors.ContainsKey(n))
				neighbors[n] = new();

			if (n.Requirements == null) continue;

			foreach (var r in n.Requirements)
			{
				if (!neighbors.ContainsKey(r))
					neighbors[r] = new();

				neighbors[n].Add(r);
				neighbors[r].Add(n);
			}
		}

		for (int i = 0; i < iterations; i++)
		{
			foreach (var node in keys)
			{
				if (!neighbors.ContainsKey(node)) continue;

				float sx = 0, sy = 0;
				int count = 0;

				foreach (var n in neighbors[node])
				{
					if (!angle.ContainsKey(n)) continue;

					sx += Mathf.Cos(angle[n]);
					sy += Mathf.Sin(angle[n]);
					count++;
				}

				if (count == 0) continue;

				float avg = Mathf.Atan2(sy, sx);
				angle[node] = Mathf.LerpAngle(angle[node], avg, 0.35f);
			}
		}

		foreach (var node in keys)
		{
			int depth = ComputeDepth(node);
			float a = angle[node];

			nodes[node].Position = new Vector2(
				Mathf.Cos(a),
				Mathf.Sin(a)
			) * (depth * radiusStep);
		}


        for (int i = 0; i < 3; i++)
            ApplySeparation(nodes, 100f);  
    }

    private static void ApplySeparation(Dictionary<SkillNodeData, SkillNode> nodes, float minDistance = 100f)
    {
        var list = nodes.Keys.ToList();

        for (int i = 0; i < list.Count; i++)
        {
            for (int j = i + 1; j < list.Count; j++)
            {
                var nodeA = nodes[list[i]];
                var nodeB = nodes[list[j]];
                
                var a = nodeA.Position;
                var b = nodeB.Position;

                Vector2 delta = a - b;
                float dist = delta.Length();

                if (dist < minDistance && dist > 0.001f)
                {
                    Vector2 push = delta.Normalized() * (minDistance - dist) * 0.75f;  // Increased from 0.5f

                    nodeA.Position += push;
                    nodeB.Position -= push;
                }
			}
		}
	}

	private static int ComputeDepth(SkillNodeData node)
	{
		var visited = new HashSet<SkillNodeData>();
		var queue = new Queue<(SkillNodeData, int)>();

		queue.Enqueue((node, 0));

		int min = int.MaxValue;

		while (queue.Count > 0)
		{
			var (cur, depth) = queue.Dequeue();

			if (visited.Contains(cur))
				continue;

			visited.Add(cur);

			if (cur.Requirements == null || cur.Requirements.Count == 0)
				min = Mathf.Min(min, depth);
			else
				foreach (var r in cur.Requirements)
					queue.Enqueue((r, depth + 1));
		}

		return min == int.MaxValue ? 0 : min;
	}
}