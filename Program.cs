using System;
using System.Collections.Generic;

namespace Tabletop_RPG_Campaign_Manager_Project
{
    class Program
    {
        static void Main(string[] args)
        {
            CampaignManager manager = new CampaignManager();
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
                        Console.WriteLine("Create Campaign Selected.");
                        break;
                    
                    case "2": 
                        Console.WriteLine("View Campaigns Selected.");
                        break;

                    case "3": 
                        Console.WriteLine("Update Campaign Selected.");
                        break;
                    case "4":
                        Console.WriteLine("Delete Campaign selected.");
                        break;

                    case "5":
                        Console.WriteLine("Add Player selected.");
                        break;

                    case "6":
                        Console.WriteLine("Add Character selected.");
                        break;

                    case "7":
                        Console.WriteLine("Add Quest selected.");
                        break;

                    case "8":
                        Console.WriteLine("Update Quest Status selected.");
                        break;

                    case "9":
                        Console.WriteLine("Are you sure you want to exit Campaign Manager?");
                        string decision = Console.ReadLine();
                        if(decision == "yes")
                        {
                            running = false;
                            Console.WriteLine("Thank you for using the Campaign Manager!");
                            Console.WriteLine("Exiting Campaign Manager...");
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
