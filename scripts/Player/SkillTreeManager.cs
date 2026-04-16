using Godot;
using System.Collections.Generic;

public partial class SkillTreeManager : Node2D
{
    [Export] private SkillDatabase SkillDatabase;

    private HashSet<string> unlocked = new();

    public override void _Ready()
    {
        // ensure database is ready
        SkillDatabase?.Build();
    }

    public bool IsUnlocked(string id)
    {
        return unlocked.Contains(id);
    }

    public bool IsUnlocked(SkillsData skill)
    {
        return skill != null && unlocked.Contains(skill.Id);
    }

    public bool CanUnlock(SkillsData skill)
    {
        if (skill == null)
            return false;

        if (unlocked.Contains(skill.Id))
            return false;

        if (skill.Requirements != null)
        {
            foreach (var req in skill.Requirements)
            {
                if (req == null)
                    continue;

                if (!unlocked.Contains(req.Id))
                    return false;
            }
        }

        return true;
    }

    public bool Unlock(SkillsData skill)
    {
        if (!CanUnlock(skill))
            return false;

        unlocked.Add(skill.Id);

        GD.Print("Unlocked: " + skill.Name);

        return true;
    }
}