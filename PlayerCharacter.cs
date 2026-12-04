public class PlayerCharacter : CampaignMember
{
    public int? PlayerID { get; set; }

    public PlayerCharacter(int charID, int campID, string charname, int level, string desc, int? pID)
    : base(charID, campID, charname, level, desc)
    {
        CharacterType = "Player Character";
        PlayerID = pID;
    }

    public override string GetDetails()
    {
        return base.GetDetails() +
        "\nPlayer ID: " + PlayerID;
    }
}