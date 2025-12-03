using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RPG
{
    using System;

    namespace RPG
    {
        /// <summary>
        /// Displays the main menu and handles player choices before gameplay begins.
        /// </summary>
        public class StartMenu
        {
            public void Show()
            {
                bool inMenu = true;

                while (inMenu)
                {
                    Console.Clear();
                    UserInterface.PrintHeader("⚔️  WELCOME TO SHADOW REALMS  ⚔️\n");
                    UserInterface.PrintLine("1) Start New Game");
                    UserInterface.PrintLine("2) How to Play");
                    UserInterface.PrintLine("3) Credits");
                    UserInterface.PrintLine("4) Exit");
                    UserInterface.PrintPrompt("Select an option");

                    string choice = Console.ReadLine()?.Trim() ?? string.Empty;
                    Console.Clear();

                    
                    switch (choice)
                    {
                        case "1":
                            StartNewGame();
                            break;

                        case "2":
                            ShowInstructions();
                            break;

                        case "3":
                            ShowCredits();
                            break;

                        case "4":
                            UserInterface.PrintLine("Farewell, traveler...", ConsoleColor.DarkYellow);
                            inMenu = false;
                            break;

                        default:
                            UserInterface.PrintLine("Invalid selection.", ConsoleColor.Red);
                            break;
                    }

                    if (inMenu)
                    {
                        UserInterface.PrintLine("\nPress any key to return to the menu...");
                        Console.ReadKey(true);
                    }
                }
            }

            private void StartNewGame()
            {
                Console.Clear();
                UserInterface.PrintHeader("Create Your Character");
                UserInterface.PrintPrompt("Enter your hero’s name\n");
                string name = Console.ReadLine()?.Trim() ?? "You should Enter a word or something you smug whore";

                if (string.IsNullOrWhiteSpace(name))
                    name = "Nameless Wanderer";

                Player player = new Player(name);

                UserInterface.PrintSuccess($"\nWelcome, {player.Name}! Your journey begins...");

                Exploration exploration = new Exploration(player);
                exploration.Begin();
            }

            private void ShowInstructions()
            {
                UserInterface.PrintHeader("📜 How to Play");
                UserInterface.PrintLine("• Explore the world to encounter enemies or find treasures.");
                UserInterface.PrintLine("• Rest to recover health, but beware — danger lurks everywhere.");
                UserInterface.PrintLine("• Win battles to earn XP and grow stronger.");
                UserInterface.PrintLine("• If your health reaches zero, your journey ends.");
            }

            private void ShowCredits()
            {
                UserInterface.PrintHeader("✨ Credits");
                UserInterface.PrintLine("A Hideo Kojima Game");
                UserInterface.PrintLine("Advisory: Github Copilot(Cleaning my Autistic ass codes & ChatGPT for helping me to undrestand structures of making this kind of game");
                UserInterface.PrintLine("Thanks for playing!");
            }
        }
    }

}
