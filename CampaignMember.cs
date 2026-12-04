public abstract class CampaignMember
{
    public int CharacterID { get; set; }
    public int CampaignID { get; set; }
    public string CharacterName { get; set; }
    public int Level { get; set; }
    public string Description { get; set; }
    public string CharacterType { get; set; }

    public CampaignMember(int charID, int campID, string charname, int level, string desc)
    {
        CharacterID = charID;
        CampaignID = campID;
        CharacterName = charname;
        Level = level;
        Description = desc;
    }

    public virtual string GetDetails()
    {
        return "Character ID: " + CharacterID + "\n"
        + "Campaign ID: " + CampaignID + "\n"
        + "Character Name: " + CharacterName + "\n"
        + "Level: " + Level + "\n"
        + "Description: " + Description + "\n"
        + "Character Type: " + CharacterType;
    }

    public override string ToString()
    {
        return GetDetails();
    }
}