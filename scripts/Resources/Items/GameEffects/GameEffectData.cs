using Godot;

[GlobalClass]

public abstract partial class GameEffectData : Resource
{
    public abstract bool Apply(PlayerObject player);
}

