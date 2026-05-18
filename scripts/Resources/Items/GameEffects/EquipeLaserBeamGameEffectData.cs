using Godot;

[GlobalClass]
public partial class EquipeLaserBeamGameEffectData : GameEffectData
{
    [Export] public AmmoData AmmoData;



    public override bool Apply(PlayerObject player)
    {
        return true;
    }
}

