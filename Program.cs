using System;
using System.Collections.Generic;

namespace Tabletop_RPG_Campaign_Manager_Project
{
    class Program
    {
        static void Main(string[] args)
        {
            CampaignManager manager = new CampaignManager();
            DatabaseManager dbManager = new DatabaseManager();
            dbManager.CreateTables();
            bool running = true;

            while(running)
            {
                Console.Clear();

                Console.WriteLine("======= Tabletop RPG Campaign Manager =======");
                Console.WriteLine("1. Create Campaign");
                Console.WriteLine("2. View Campaigns");
                Console.WriteLine("3. Update Campaign");
                Console.WriteLine("4. Delete Campaign");
                Console.WriteLine("5. Add Player");
                Console.WriteLine("6. Add Character");
                Console.WriteLine("7. Add Quest");
                Console.WriteLine("8. Update Quest Status");
                Console.WriteLine("9. Exit");

                Console.WriteLine("\nSelect an Option: ");
                string choice = Console.ReadLine();

                switch(choice)
                {
                    case "1": 
                        Console.WriteLine("Please enter the name of the Campaign: ");
                        string campaignName = Console.ReadLine();
                        Console.WriteLine("Please enter a description for the Campaign: ");
                        string campaignDescription = Console.ReadLine();
                        Console.WriteLine("Please enter the setting for the Campaign: ");
                        string campaignSetting = Console.ReadLine();
                        Campaign campaign = new Campaign(campaignName, campaignDescription, campaignSetting);
                        dbManager.AddCampaign(campaign);
                        manager.CreateCampaign(campaign);
                        Console.WriteLine("Campaign Created Successfully!");
                        Console.WriteLine("The campaign that you created is identified by the following ID: " + campaign.CampaignID);
                        Console.WriteLine("Press any key to return to the main menu...");
                        Console.ReadKey();
                        break;
                    
                    case "2": 
                        List<Campaign> campaigns = dbManager.GetCampaigns();
                        if(campaigns.Count == 0)
                        {
                            Console.WriteLine("No campaigns found.");
                        }
                        else
                        {
                            Console.WriteLine("List of Campaigns: ");
                            foreach (Campaign c in campaigns)
                            {
                                Console.WriteLine("Campaign ID: " + c.CampaignID
                                + "\nCampaign Name: " + c.CampaignName
                                + "\nCampaign Description: " + c.Description
                                + "\nCampaign Setting: " + c.Setting
                                + "\n-----------------------------------");
                            }
                        }
                        Console.WriteLine("Press any key to return to the main menu...");
                        Console.ReadKey();
                        break;

                    case "3": 
                        Console.WriteLine("Enter the campaign ID that you would like to update: ");
                        int campID = Convert.ToInt32(Console.ReadLine());
                        List<Campaign> campaignList = dbManager.GetCampaigns();
                        Campaign selectedCampaign = campaignList.Find(c => c.CampaignID == campID);
                        if (selectedCampaign == null)
                        {
                            Console.WriteLine("Campaign not found.");
                        }
                        else
                        {
                            Console.WriteLine("Please enter your new campaign's name: ");
                            string newName = Console.ReadLine();
                            Console.WriteLine("Please enter your new campaign's description: ");
                            string newDesc = Console.ReadLine();
                            Console.WriteLine("Please enter your new campaign's setting: ");
                            string newSett = Console.ReadLine();
                            selectedCampaign.CampaignName = newName;
                            selectedCampaign.Description = newDesc;
                            selectedCampaign.Setting = newSett;
                            bool updated = dbManager.UpdateCampaign(selectedCampaign);
                            if (updated)
                            {
                                Console.WriteLine("Campaign updated successfully!");
                            }
                            else
                            {
                                Console.WriteLine("Campaign could not be updated.");
                            }
                        }
                        Console.WriteLine("Press any key to return to the main menu...");
                        Console.ReadKey();
                        break;
                    case "4":
                        Console.WriteLine("Please enter the campaign you would like to delete: ");
                        int deleteID = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("Are you sure you want to delete this Campaign?");
                        string answer = Console.ReadLine();
                        if (answer == "y")
                        {
                            bool deleted = dbManager.DeleteCampaign(deleteID);
                            if (deleted)
                            {
                                Console.WriteLine("Campaign was successfully deleted!");
                            }
                            else
                            {
                                Console.WriteLine("Deletion unsuccessful...");
                            }
                        }
                        else if(answer == "n")
                        {
                            Console.WriteLine("Deletion canceled.");
                        }
                        else
                        {
                            Console.WriteLine("Invalid response. Deletion canceled. Please enter either 'y' or 'n'");
                        }
                        Console.WriteLine("Press any key to return to the main menu...");
                        Console.ReadKey();
                        break;

                    case "5":
                        Console.WriteLine("Please enter the name of the player: ");
                        string playerName = Console.ReadLine();
                        Player player = new Player(playerName);
                        dbManager.AddPlayer(player);
                        manager.AddPlayer(player);
                        Console.WriteLine("Player added successfully!");
                        Console.WriteLine("The added player can be identified with the ID: " + player.PlayerID);
                        Console.WriteLine("Press any key to return to the main menu...");
                        Console.ReadKey();
                        break;

                    case "6":
                        Console.WriteLine("What type of character would you like to create?");
                        Console.WriteLine("1. Player Character");
                        Console.WriteLine("2. NPC");
                        string characterChoice = Console.ReadLine();
                        Console.WriteLine("Enter the Campaign ID: ");
                        int campaignID = Convert.ToInt32(Console.ReadLine());

                        Console.WriteLine("Enter the character's name: ");
                        string charName = Console.ReadLine();

                        Console.WriteLine("Enter the character's level: ");
                        int level = Convert.ToInt32(Console.ReadLine());

                        Console.WriteLine("Enter a description of the character: ");
                        string description = Console.ReadLine();
                        if (characterChoice == "1")
                        {
                            Console.WriteLine("Enter the Player ID associated with this character: ");
                            int playerID = Convert.ToInt32(Console.ReadLine());
                            PlayerCharacter character = new PlayerCharacter(0, campaignID, charName, level, description, playerID);
                            dbManager.AddCharacter(character);
                            Console.WriteLine("Player Character {0} added successfully!", charName);
                        }
                        else if(characterChoice == "2")
                        {
                            Console.WriteLine("Enter the NPC's occupation: ");
                            string npcOccupation = Console.ReadLine();

                            Console.WriteLine("Enter the NPC's disposition: ");
                            string npcDisposition = Console.ReadLine();

                            NPC newNPC = new NPC(0, campaignID, charName, level, description, npcOccupation, npcDisposition);
                            dbManager.AddCharacter(newNPC);

                            Console.WriteLine("NPC {0} added successfully!", charName);
                        }
                        else
                        {
                            Console.WriteLine("Invalid option. Adding canceled.");
                        }
                        Console.WriteLine("Press any key to return to the main menu...");
                        Console.ReadKey();
                        break;

                    case "7":
                        Console.WriteLine("Enter Campaign ID: ");
                        int questCampaignID = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("Enter quest title: ");
                        string questTitle = Console.ReadLine();
                        Console.WriteLine("Enter the quest's description: ");
                        string questDescription = Console.ReadLine();

                        Console.WriteLine("Please enter the quest status: ");
                        Console.WriteLine("1. Not Started");
                        Console.WriteLine("2. In Progress");
                        Console.WriteLine("3. Completed");
                        Console.WriteLine("4. Failed");
                        string questChoice = Console.ReadLine();
                        string questStatus = "";

                        if (questChoice == "1")
                        {
                            questStatus = "Not Started";
                        }
                        else if (questChoice == "2")
                        {
                            questStatus = "In Progress";
                        }
                        else if (questChoice == "3")
                        {
                            questStatus = "Completed";
                        }
                        else if (questChoice == "4")
                        {
                            questStatus = "Failed";
                        }
                        else
                        {
                            Console.WriteLine("Invalid option. Adding canceled.");
                        }
                        if (questStatus != "")
                        {
                            Quest newQuest = new Quest(0, questCampaignID, questTitle, questDescription, questStatus);
                            dbManager.AddQuest(newQuest);
                            Console.WriteLine("Quest added successfully!");
                            Console.WriteLine("Quest ID: " + newQuest.QuestID);
                        }
                        Console.WriteLine("Press any key to return to the main menu...");
                        Console.ReadKey();
                        break;

                    case "8":
                        Console.WriteLine("Enter the campaign ID: ");
                        int updateCampaignID = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("Enter the quest ID: ");
                        int updateQuestID = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("Select a new quest status: ");
                        Console.WriteLine("1. Not Started");
                        Console.WriteLine("2. In Progress");
                        Console.WriteLine("3. Completed");
                        Console.WriteLine("4. Failed");
                        string updateChoice = Console.ReadLine();
                        string newQuestStatus = "";
                        if (updateChoice == "1")
                        {
                            newQuestStatus = "Not Started";
                        }
                        else if (updateChoice == "2")
                        {
                            newQuestStatus = "In Progress";
                        }
                        else if (updateChoice == "3")
                        {
                            newQuestStatus = "Completed";
                        }
                        else if (updateChoice == "4")
                        {
                            newQuestStatus = "Failed";
                        }
                        else
                        {
                            Console.WriteLine("Invalid option. Update canceled.");
                        }
                        if (newQuestStatus != "")
                        {
                            bool updated = dbManager.UpdateQuestStatus(updateCampaignID, updateQuestID, newQuestStatus);
                            if (updated)
                            {
                                Console.WriteLine("Quest status updated successfully!");
                            }
                            else
                            {
                                Console.WriteLine("Quest not found. No changes were made.");
                            }
                        }
                        Console.WriteLine("Press any key to return to the main menu...");
                        Console.ReadKey();
                        break;

                    case "9":
                        Console.WriteLine("Are you sure you want to exit Campaign Manager?");
                        string decision = Console.ReadLine();
                        if(decision == "yes")
                        {
                            running = false;
                            Console.Clear();
                            Console.WriteLine("Thank you for using the Campaign Manager!");
                            Console.WriteLine("Exiting Campaign Manager...");
                            dbManager.CloseConnection();
                            break;
                        }
                        else if(decision == "no")
                        {
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Invalid option. Please try again.");
                            break;
                        }

                    default:
                        Console.WriteLine("Invalid selection. Please try again.");
                        break;
                }
            }
        }
    }
}
