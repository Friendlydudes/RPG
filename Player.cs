using System;

namespace RPG
{
    public class Player : Character
    {
        // Constructor
        public Player(string name)
            : base(name, maxHealth: 100, strength: 8, defense: 15, mana: 20, agility: 8)
        {
            // Player uses Character.Inventory — do NOT redeclare

            // Starting items
            Inventory.AddWeapon(new Weapons("Wooden Sword", "A sword made of old bark", damage: 2, strengthBonus: 2));
            Inventory.AddArmour(new Armour("Rag Armour", "Pieces of cloth sewn together", defense: 2, defenseBonus: 2));
            Inventory.AddConsumable(new Consumable("Lunch Bag", "Packed with healthy food", healAmount: 50));
        }

        // ---------------------------------------------------
        // LEVEL UP (only thing Player overrides)
        // ---------------------------------------------------
        protected override void LevelUp()
        {
            base.LevelUp(); // Calls Character’s scaling logic

            UserInterface.PrintSuccess($"\n🎉 {Name} reached Level {Level}!");
            UserInterface.PrintLine("Choose a stat to improve:", ConsoleColor.Cyan);
            UserInterface.PrintLine("1) Strength");
            UserInterface.PrintLine("2) Defense");
            UserInterface.PrintLine("3) Agility");
            UserInterface.PrintPrompt("Your choice");

            string input = Console.ReadLine();

            switch (input)
            {
                case "1":
                    Strength++;
                    UserInterface.PrintSuccess("Strength increased!");
                    break;

                case "2":
                    Defense++;
                    UserInterface.PrintSuccess("Defense increased!");
                    break;

                case "3":
                    Agility++;
                    UserInterface.PrintSuccess("Agility increased!");
                    break;

                default:
                    UserInterface.PrintLine("Invalid choice. Skill point lost.", ConsoleColor.DarkGray);
                    break;
            }
        }

        // ---------------------------------------------------
        // (Optional) Player-specific stats UI
        // ---------------------------------------------------
        public void DisplayStats()
        {
            UserInterface.PrintHeader($"{Name}'s Stats");

            UserInterface.PrintLine($"Level: {Level}");
            UserInterface.PrintLine($"XP: {CurrentXP}/{MaxXP}");
            UserInterface.PrintLine($"Health: {CurrentHealth}/{MaxHealth}");
            UserInterface.PrintLine($"Mana: {CurrentMana}/{MaxMana}");
            UserInterface.PrintLine($"Strength: {Strength}");
            UserInterface.PrintLine($"Defense: {Defense}");
            UserInterface.PrintLine($"Agility: {Agility}");

            if (EquippedWeapon != null)
                UserInterface.PrintLine($"Weapon: {EquippedWeapon.Name} (+{EquippedWeapon.StrengthBonus} STR)", ConsoleColor.Green);
            else
                UserInterface.PrintLine("Weapon: None", ConsoleColor.DarkGray);

            if (EquippedArmor != null)
                UserInterface.PrintLine($"Armor: {EquippedArmor.Name} (+{EquippedArmor.DefenseBonus} DEF)", ConsoleColor.Cyan);
            else
                UserInterface.PrintLine("Armor: None", ConsoleColor.DarkGray);

            UserInterface.PrintLine("==============================\n");
        }
    }
}
