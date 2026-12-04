public class NPC : CampaignMember
{
    public string Occupation { get; set; }
    public string Disposition { get; set; }

    public NPC(int charID, int campID, string charname, int level, string desc, string occup, string dispos)
    : base(charID, campID, charname, level, desc)
    {
        CharacterType = "NPC";
        Occupation = occup;
        Disposition = dispos;
    }

    public override string GetDetails()
    {
        return base.GetDetails() + 
        "\nOccupation: " + Occupation + "\n"
        + "Disposition: " + Disposition;
    }
}