using System.Collections.Generic;

public class Campaign
{
    public int CampaignID { get; set; }
    public string CampaignName { get; set; }
    public string Description { get; set; }
    public string Setting { get; set; }
    public List<CampaignMember> CampaignMembers { get; private set; }
    public List<Quest> Quests { get; private set; }

    public Campaign(int campID, string campname, string desc, string setting)
    {
        CampaignID = campID;
        CampaignName = campname;
        Description = desc;
        Setting = setting;
        CampaignMembers = new List<CampaignMember>();
        Quests = new List<Quest>();
    }

    public void AddMember(CampaignMember member)
    {
        CampaignMembers.Add(member);
    }

    public bool RemoveMember(CampaignMember member)
    {
        return CampaignMembers.Remove(member);
    }

    public void AddQuest(Quest quest)
    {
        Quests.Add(quest);
    }

    public bool RemoveQuest(Quest quest)
    {
        return Quests.Remove(quest);
    }

    public override string ToString()
    {
        return "Campaign ID: " + CampaignID + "\n"
        + "Campaign Name: " + CampaignName + "\n"
        + "Description: " + Description + "\n"
        + "Setting: " + Setting;
    }
}