using System;

namespace RPG
{
    public static class BattleSystem
    {
        public static void Start(Player player, Enemy enemy)
        {
            if (player == null) throw new ArgumentNullException(nameof(player));
            if (enemy == null) enemy = EnemyFactory.GetRandomEnemy(player.Level);

            BattleLog.Clear();
            UserInterface.PrintHeader($"You encountered a {enemy.Name}! FIGHT!");

            // Main battle loop
            while (player.IsAlive && enemy.IsAlive)
            {
                try
                {
                    ShowRoundStatus(player, enemy);

                    // Player turn
                    bool turnEndsEarly = HandlePlayerTurn(player, enemy, out bool playerEscaped);
                    if (playerEscaped) return;
                    if (!player.IsAlive || !enemy.IsAlive) break;

                    // Enemy turn
                    UserInterface.PrintBattleMessage($"\n-- {enemy.Name}'s turn --");
                    enemy.EnemyAI(player);

                    if (enemy.Fled)
                    {
                        UserInterface.PrintLine($"{enemy.Name} ran away!", ConsoleColor.DarkYellow);
                        break;
                    }
                }
                catch (Exception ex)
                {
                    UserInterface.PrintLine($"Battle error: {ex.Message}", ConsoleColor.Red);
                    break;
                }
            }

            // Post battle
            if (player.IsAlive && !enemy.Fled && !enemy.IsAlive)
            {
                UserInterface.PrintSuccess($"\n🎉 {enemy.Name} has been defeated!");
                int expReward = 10 + enemy.Level * 5;
                UserInterface.PrintLine($"{player.Name} gains {expReward} XP!", ConsoleColor.Yellow);
                player.CurrentXP += expReward;

                UserInterface.PrintPrompt("Continue exploring? (y/n)");
                string continueChoice = Console.ReadLine()?.Trim().ToLower();
                if (continueChoice == "n") return;
            }
            else if (!player.IsAlive)
            {
                UserInterface.PrintLine($"\n💀 {player.Name} was defeated. Try again?", ConsoleColor.Red);
            }
            else if (enemy.Fled)
            {
                UserInterface.PrintLine($"\n{enemy.Name} fled the battle.", ConsoleColor.DarkYellow);
            }
        }

        private static void ShowRoundStatus(Player player, Enemy enemy)
        {
            UserInterface.PrintLine(
                $"\n{player.Name}: {player.CurrentHealth}/{player.MaxHealth} HP | {player.CurrentMana}/{player.MaxMana} Mana",
                ConsoleColor.Green);

            UserInterface.PrintLine(
                $"{enemy.Name}: {enemy.CurrentHealth}/{enemy.MaxHealth} HP",
                ConsoleColor.Red);
        }

        private static bool HandlePlayerTurn(Player player, Enemy enemy, out bool playerEscaped)
        {
            playerEscaped = false;

            UserInterface.PrintLine("\nChoose an action:", ConsoleColor.Cyan);
            UserInterface.PrintLine("1) Attack");
            UserInterface.PrintLine("2) Heal (5 Mana → 10 HP)");
            UserInterface.PrintLine("3) Block");
            UserInterface.PrintLine("4) Use Item");
            UserInterface.PrintLine("5) Escape");
            UserInterface.PrintLine("6) Display Stats");
            UserInterface.PrintLine("7) Show Battle Log");
            UserInterface.PrintPrompt("Your choice: ");

            string choice = Console.ReadLine()?.Trim() ?? string.Empty;
            Console.Clear();

            switch (choice)
            {
                case "1":
                    UserInterface.PrintBattleMessage($"{player.Name} attacks!");
                    BattleLog.Add($"{player.Name} attacked {enemy.Name}.");
                    player.Attack(enemy);
                    break;

                case "2":
                    int healed = AttemptHeal(player);
                    BattleLog.Add($"{player.Name} healed for {healed} HP.");
                    break;

                case "3":
                    UserInterface.PrintLine($"{player.Name} takes a defensive stance!", ConsoleColor.Gray);
                    BattleLog.Add($"{player.Name} is defending.");
                    player.Defend(enemy);
                    break;

                case "4":
                    UseItemInBattle(player);
                    break;

                case "5":
                    BattleLog.Add($"{player.Name} attempted to flee.");
                    if (player.Flee(enemy))
                    {
                        UserInterface.PrintLine($"{player.Name} successfully escaped!", ConsoleColor.DarkYellow);
                        playerEscaped = true;
                        return true;
                    }
                    UserInterface.PrintLine("Failed to flee!", ConsoleColor.Red);
                    break;

                case "6":
                    player.DisplayStats();
                    break;

                case "7":
                    BattleLog.Show();
                    break;

                default:
                    UserInterface.PrintLine("Invalid choice! Turn skipped.", ConsoleColor.DarkGray);
                    break;
            }

            return false;
        }

        private static int AttemptHeal(Player player)
        {
            const int manaCost = 5;
            const int healAmount = 10;

            if (player.CurrentMana < manaCost)
            {
                UserInterface.PrintLine("Not enough Mana!", ConsoleColor.DarkYellow);
                return 0;
            }

            player.CurrentMana -= manaCost;
            int before = player.CurrentHealth;
            player.CurrentHealth = Math.Min(player.MaxHealth, before + healAmount);
            int actualHealed = player.CurrentHealth - before;

            UserInterface.PrintSuccess($"{player.Name} heals for {actualHealed} HP!");
            return actualHealed;
        }

        private static void UseItemInBattle(Player player)
        {
            Item chosen = player.Inventory.SelectUsableItem();

            if (chosen == null)
            {
                UserInterface.PrintLine("No item selected.", ConsoleColor.DarkGray);
                return;
            }

            BattleLog.Add($"{player.Name} used {chosen.Name}.");
            player.Inventory.EquipOrUseItem(player, chosen);
        }
    }
}
