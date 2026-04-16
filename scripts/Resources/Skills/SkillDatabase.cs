using Godot;
using System.Collections.Generic;

[GlobalClass]
public partial class SkillDatabase : Resource
{
    [Export] public SkillsData[] AllSkills;

    private Dictionary<string, SkillsData> skills = new();

    public void Build()
    {
        skills.Clear();

        foreach (var skill in AllSkills)
        {
            if (skill == null) continue;
            skills[skill.Id] = (SkillsData)skill.Duplicate(true);
        }
    }

    public SkillsData Get(string id)
    {
        return skills.TryGetValue(id, out var skill) ? skill : null;
    }
}