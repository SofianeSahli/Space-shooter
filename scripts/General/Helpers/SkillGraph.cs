using System.Collections.Generic;

public static class SkillGraph
{
	public static Dictionary<SkillNodeData, List<SkillNodeData>> Build(IEnumerable<SkillNodeData> nodes)
	{
		var map = new Dictionary<SkillNodeData, List<SkillNodeData>>();

		foreach (var node in nodes)
		{
			if (node == null) continue;

			if (!map.ContainsKey(node))
				map[node] = new();

			if (node.Requirements == null) continue;

			foreach (var req in node.Requirements)
			{
				if (req == null) continue;

				map[node].Add(req);

				if (!map.ContainsKey(req))
					map[req] = new();
			}
		}

		return map;
	}
}