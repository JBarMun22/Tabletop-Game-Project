using System;
using System.Data.SQLite;
using System.Collections.Generic;

public class DatabaseManager
{
    private SQLiteConnection connection;
    public DatabaseManager()
    {
        string connectionString = "Data Source=CampaignManager.db;";
        connection = new SQLiteConnection(connectionString);
        connection.Open();
    }

    public void CreateTables()
    {
        string createCampaignsTable = "CREATE TABLE IF NOT EXISTS Campaigns (\n" +
        " CampaignID INTEGER PRIMARY KEY\n"
        + " , CampaignName TEXT\n"
        + " , Description TEXT\n"
        + " , Setting TEXT\n"
        + ");";
        SQLiteCommand cmd = connection.CreateCommand();
        cmd.CommandText = createCampaignsTable;
        cmd.ExecuteNonQuery();

        string createPlayersTable = "CREATE TABLE IF NOT EXISTS Players (\n" +
        " PlayerID INTEGER PRIMARY KEY\n"
        + " , PlayerName TEXT\n"
        + ");";
        cmd.CommandText = createPlayersTable;
        cmd.ExecuteNonQuery();

        string createCharactersTable = "CREATE TABLE IF NOT EXISTS Characters (\n" +
        " CharacterID INTEGER PRIMARY KEY\n"
        + " , CampaignID INTEGER\n"
        + " , PlayerID INTEGER\n"
        + " , CharacterName TEXT\n"
        + " , CharacterType TEXT\n"
        + " , Level INTEGER\n"
        + " , Description TEXT\n"
        + " , Occupation TEXT\n"
        + " , Disposition TEXT\n"
        + ");";
        cmd.CommandText = createCharactersTable;
        cmd.ExecuteNonQuery();

        string createQuestsTable = "CREATE TABLE IF NOT EXISTS Quests (\n" +
        " QuestID INTEGER PRIMARY KEY\n"
        + " , CampaignID INTEGER\n"
        + " , Title TEXT\n"
        + " , Description TEXT\n"
        + " , Status TEXT\n"
        + ");";
        cmd.CommandText = createQuestsTable;
        cmd.ExecuteNonQuery();
        cmd.Dispose();
    }

    public void AddCampaign(Campaign campaign)
    {
        string insertCampaign = string.Format("INSERT INTO Campaigns (CampaignName, Description, Setting) VALUES ('{0}', '{1}', '{2}')",
            campaign.CampaignName, campaign.Description, campaign.Setting);
        SQLiteCommand cmd = connection.CreateCommand();
        cmd.CommandText = insertCampaign;
        cmd.ExecuteNonQuery();
        campaign.CampaignID = (int)connection.LastInsertRowId;
        cmd.Dispose();
    }

    public List<Campaign> GetCampaigns()
    {
        List<Campaign> campaigns = new List<Campaign>();
        string selectCampaigns = "SELECT * FROM Campaigns";
        SQLiteCommand cmd = connection.CreateCommand();
        cmd.CommandText = selectCampaigns;
        SQLiteDataReader rdr = cmd.ExecuteReader();
        while(rdr.Read())
        {
            Campaign campaign = new Campaign(
                rdr.GetString(1),
                rdr.GetString(2),
                rdr.GetString(3)
            );
            campaign.CampaignID = rdr.GetInt32(0);
            campaigns.Add(campaign);
        }
        cmd.Dispose();
        return campaigns;
    }

    public bool UpdateCampaign(Campaign campaign)
    {
        string updateCampaign = string.Format("UPDATE Campaigns SET CampaignName='{0}', Description='{1}', Setting='{2}' WHERE CampaignID={3}",
        campaign.CampaignName, campaign.Description, campaign.Setting, campaign.CampaignID);
        SQLiteCommand cmd = connection.CreateCommand();
        cmd.CommandText = updateCampaign;
        int rowsAffected = cmd.ExecuteNonQuery();
        cmd.Dispose();
        return rowsAffected > 0;
    }

    public bool DeleteCampaign(int campaignID)
    {
        string deleteCampaign = string.Format("DELETE FROM Campaigns WHERE CampaignID = {0}", campaignID);
        SQLiteCommand cmd = connection.CreateCommand();
        cmd.CommandText = deleteCampaign;
        int rowsAffected = cmd.ExecuteNonQuery();
        cmd.Dispose();
        return rowsAffected > 0;
    }

    public void AddPlayer(Player player)
    {
        string insertPlayer = string.Format("INSERT INTO Players (PlayerName) VALUES ('{0}')",
        player.PlayerName);
        SQLiteCommand cmd = connection.CreateCommand();
        cmd.CommandText = insertPlayer;
        cmd.ExecuteNonQuery();
        player.PlayerID = (int)connection.LastInsertRowId;
        cmd.Dispose();
    }

    public void AddCharacter(CampaignMember character)
    {
        int? playerID = null;
        string occupation = null;
        string disposition = null;
        if (character.CharacterType == "Player Character")
        {
            PlayerCharacter playerCharacter = (PlayerCharacter)character;
            playerID = playerCharacter.PlayerID;
        }
        else if (character.CharacterType == "NPC")
        {
            NPC npc = (NPC)character;
            occupation = npc.Occupation;
            disposition = npc.Disposition;
        }
        string occupationValue = occupation == null ? "NULL" : "'" + occupation + "'";
        string dispositionValue = disposition == null ? "NULL" : "'" + disposition + "'";
        string insertCharacter = string.Format("INSERT INTO Characters (CampaignID, PlayerID, CharacterName, CharacterType, Level, Description, Occupation, Disposition) VALUES ({0}, {1}, '{2}', '{3}', {4}, '{5}', {6}, {7})",
        character.CampaignID,
        playerID.HasValue ? playerID.ToString() : "NULL",
        character.CharacterName,
        character.CharacterType,
        character.Level,
        character.Description,
        occupationValue,
        dispositionValue);
        SQLiteCommand cmd = connection.CreateCommand();
        cmd.CommandText = insertCharacter;
        cmd.ExecuteNonQuery();
        character.CharacterID = (int)connection.LastInsertRowId;
        cmd.Dispose();
    }

    public void AddQuest(Quest quest)
    {
        string insertQuest = string.Format("INSERT INTO Quests (CampaignID, Title, Description, Status) VALUES ({0}, '{1}', '{2}', '{3}')",
        quest.CampaignID, quest.Title, quest.Description, quest.Status);
        SQLiteCommand cmd = connection.CreateCommand();
        cmd.CommandText = insertQuest;
        cmd.ExecuteNonQuery();
        quest.QuestID = (int)connection.LastInsertRowId;
        cmd.Dispose();
    }

    public bool UpdateQuestStatus(int campaignID, int questID, string newStatus)
    {
        string updateQuest = string.Format(
        "UPDATE Quests SET Status = '{0}' WHERE CampaignID = {1} AND QuestID = {2}",
        newStatus, campaignID, questID);

        SQLiteCommand cmd = connection.CreateCommand();
        cmd.CommandText = updateQuest;
        int rowsAffected = cmd.ExecuteNonQuery();
        cmd.Dispose();

        return rowsAffected > 0;
    }

    public void CloseConnection()
    {
        connection.Close();
    }
}