using RPG.Battle;
using System;
using System.Numerics;

namespace RPG
{
    /// <summary>
    /// Handles the exploration loop where the player can explore, rest, view stats, or exit.
    /// </summary>
    public class Exploration
    {
        public Player Player { get; private set; }

        // Use a single shared Random instance to avoid repeated-seed issues.
        private static readonly Random _rand = new Random();

        public Exploration(Player explorer)
        {
            // Validate constructor input
            Player = explorer ?? throw new ArgumentNullException(nameof(explorer));
        }

        /// <summary>
        /// Main exploration loop. Presents a simple menu until the player exits or dies.
        /// </summary>
        public void Begin()
        {
            bool exploring = true;

            while (exploring && Player.IsAlive)
            {
                UserInterface.PrintLine("\nWhat would you like to do?", ConsoleColor.Cyan);
                UserInterface.PrintLine("1) Explore the area");
                UserInterface.PrintLine("2) Rest");
                UserInterface.PrintLine("3) View Stats");
                UserInterface.PrintLine("4) Exit to Main Menu");
                UserInterface.PrintLine("5) View Inventory");
                UserInterface.PrintPrompt("Your choice");

                // Guard against null input from Console.ReadLine
                string choice = Console.ReadLine()?.Trim() ?? string.Empty;
                Console.Clear();

                switch (choice)
                {
                    case "1":
                        ExploreArea();
                        break;
                    case "2":
                        Rest();
                        break;
                    case "3":
                        Player.DisplayStats();
                        break;
                    case "4":
                        exploring = false;
                        break;
                    case "5":
                        Console.Clear();
                        UserInterface.PrintHeader($"{Player.Name}'s Inventory");
                        Player.Inventory.ShowInventory();
                        UserInterface.PrintPrompt("Press Enter to return...");
                        Console.ReadLine();
                        break;
                    default:
                        UserInterface.PrintLine("Invalid choice.", ConsoleColor.DarkGray);
                        break;
                }
            }

            // If player died during exploration or combat
            if (!Player.IsAlive)
                UserInterface.PrintLine("\n💀 You collapse to the ground... Your adventure ends here.", ConsoleColor.Red);
        }

        /// <summary>
        /// Handles random exploration events — encountering enemies, finding treasure, or nothing at all.
        /// </summary>
        public void ExploreArea()
        {
            int eventRoll = _rand.Next(1, 13); // 1–12 inclusive

            if (eventRoll <= 6)
            {
                // Encounter enemy (scaled to player's level)
                Enemy spawn = EnemyFactory.GetRandomEnemy(Player.Level);
                UserInterface.PrintHeader($"A {spawn.Name} appears!");

                BattleSystem.Start(Player, spawn);
            }
            else if (eventRoll == 12)
            {
                UserInterface.PrintSuccess("You’ve found an old stash of gold!");
                // Future: Add inventory or currency system here
            }
            else
            {
                UserInterface.PrintHeader("You wander for a while, but nothing happens...");
            }
        }

        /// <summary>
        /// Resting restores 25% of the player’s max health (minimum 1 HP).
        /// </summary>
        public void Rest()
        {
            int restHealAmount = Math.Max(1, Player.MaxHealth / 4);
            Player.CurrentHealth = Math.Min(Player.CurrentHealth + restHealAmount, Player.MaxHealth);

            UserInterface.SlowPrint(
                $"You rest for a while. Though the nightmares remain, your body feels rejuvenated.\n" +
                $"You recovered {restHealAmount} HP!");
        }
    }
}
