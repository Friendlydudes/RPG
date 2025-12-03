using System;

namespace RPG
{
    public class Game
    {
        public Player Player { get; private set; }  // Property instead of private field
        private Enemy enemy;

        public void Start()
        {
            // Player creation
            UserInterface.PrintPrompt("What is your name");
            string playerName = Console.ReadLine();
            Player = new Player(playerName);

            // Optionally show intro or main menu here later
            UserInterface.PrintHeader($"Welcome, {Player.Name}! Your adventure begins...");

            // Start exploration system instead of direct battle
            Exploration exploration = new Exploration(Player);
            exploration.Begin();

            // Or if you want a first battle immediately, uncomment below:
            // enemy = EnemyFactory.GetRandomEnemy(Player.Level);
            // BattleSystem.Start(Player, enemy);
        }

        public void ShowMainMenu()
        {
            // Future: Add title screen, load game, etc.
        }

        public void Stop()
        {
            // Future cleanup (save data, release resources, etc.)
        }
    }
}
