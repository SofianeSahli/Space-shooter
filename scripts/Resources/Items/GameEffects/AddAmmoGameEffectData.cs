using Godot;

[GlobalClass]
public partial class AddAmmoGameEffectData : GameEffectData
{
    [Export] public int AmmoAmount;
    [Export] public AmmoData AmmoData;
    public override bool Apply(PlayerObject Player)
    {
        Canon Canon = Player.GetNodeOrNull<Canon>("Canon");
        if (Canon.PrimaryLoadOut != null && Canon.PrimaryLoadOut.AmmoData != null
        && Canon.PrimaryLoadOut.AmmoData.Id == AmmoData.Id)
        {
            Canon.PrimaryLoadOut.Replenish(AmmoAmount);
            return true;
        }
        else if (Canon.SecondaryLoadOut != null && Canon.SecondaryLoadOut.AmmoData != null
        && Canon.SecondaryLoadOut.AmmoData.Id == AmmoData.Id)
        {
            Canon.SecondaryLoadOut.Replenish(AmmoAmount);
            return true;

        }
        return false;

    }
}