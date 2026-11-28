using System.Collections.Generic;

public class CampaignManager
{
    public List<Campaign> Campaigns { get; private set; }
    public List<Player> Players { get; private set; }

    public CampaignManager()
    {
        Campaigns = new List<Campaign>();
        Players = new List<Player>();
    }

    public void CreateCampaign(Campaign campaign)
    {
        Campaigns.Add(campaign);
    }

    public bool DeleteCampaign(Campaign campaign)
    {
        return Campaigns.Remove(campaign);
    }

    public List<Campaign> GetCampaigns()
    {
        return Campaigns;
    }

    public void AddPlayer(Player player)
    {
        Players.Add(player);
    }

    public List<Player> GetPlayers()
    {
        return Players;
    }

    public bool AddCharacter(int campID, CampaignMember character)
    {
        foreach (Campaign campaign in Campaigns)
        {
            if(campaign.CampaignID == campID)
            {
                campaign.AddMember(character);
                return true;
            }
        }
        return false;
    }

    public bool AddQuest(int campID, Quest quest)
    {
        foreach (Campaign campaign in Campaigns)
        {
            if(campaign.CampaignID == campID)
            {
                campaign.AddQuest(quest);
                return true;
            }
        }
        return false;
    }

    public bool UpdateQuestStatus(int campID, int qID, string newStatus)
    {
        foreach (Campaign campaign in Campaigns)
        {
            if(campaign.CampaignID == campID)
            {
                foreach (Quest quest in campaign.Quests)
                {
                    if(quest.QuestID == qID)
                    {
                        return quest.UpdateStatus(newStatus);
                    }
                }
                return false;
            }
        }
        return false;
    }

    public bool UpdateCampaign(int campID, string newName, string newDescription, string newSetting)
    {
        foreach (Campaign campaign in Campaigns)
        {
            if(campaign.CampaignID == campID)
            {
                campaign.CampaignName = newName;
                campaign.Description = newDescription;
                campaign.Setting = newSetting;
                return true;
            }
        }
        return false;
    }
}