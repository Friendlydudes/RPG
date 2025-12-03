using System;
using System.Collections.Generic;
using System.Linq;

namespace RPG
{
    public class Inventory
    {
        private Dictionary<Consumable, int> consumables = new Dictionary<Consumable, int>();
        private List<Weapons> weapons = new List<Weapons>();
        private List<Armour> armors = new List<Armour>();
        private HashSet<Item> uniqueItems = new HashSet<Item>();

        // -------------------
        // Add Methods
        // -------------------
        public void AddConsumable(Consumable c, int amount = 1)
        {
            if (consumables.ContainsKey(c))
                consumables[c] += amount;
            else
                consumables[c] = amount;
        }

        public void AddWeapon(Weapons w) => weapons.Add(w);
        public void AddArmour(Armour a) => armors.Add(a);
        public void AddUniqueItem(Item item) => uniqueItems.Add(item);

        // -------------------
        // Remove Methods
        // -------------------
        public bool RemoveConsumable(Consumable c, int amount = 1)
        {
            if (!consumables.ContainsKey(c)) return false;
            if (consumables[c] < amount) return false;

            consumables[c] -= amount;
            if (consumables[c] == 0) consumables.Remove(c);

            return true;
        }

        public bool RemoveWeapon(Weapons w) => weapons.Remove(w);
        public bool RemoveArmor(Armour a) => armors.Remove(a);
        public bool RemoveUniqueItem(Item i) => uniqueItems.Remove(i);

        // -------------------
        // Unified Item List
        // -------------------
        public List<Item> GetAllItems()
        {
            var all = new List<Item>();
            all.AddRange(weapons);
            all.AddRange(armors);
            all.AddRange(consumables.Keys);
            all.AddRange(uniqueItems);
            return all;
        }

        // -------------------
        // Display Inventory
        // -------------------
        public void ShowInventory()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n=== Inventory ===\n");
            Console.ResetColor();

            List<Item> all = GetAllItems();
            if (all.Count == 0)
            {
                UserInterface.PrintLine("Your inventory is empty.");
                return;
            }

            int index = 1;

            foreach (var item in all)
            {
                Console.Write($"{index}. ");   // FIXED

                if (item is Consumable c)
                {
                    UserInterface.PrintLine(
                        $"{c.Name} | Heals {c.HealAmount} | Qty: {consumables[c]}",
                        ConsoleColor.Cyan
                    );
                }
                else if (item is Weapons w)
                {
                    UserInterface.PrintLine(
                        $"{w.Name} | Damage {w.Damage} | STR Bonus {w.StrengthBonus}",
                        ConsoleColor.Green
                    );
                }
                else if (item is Armour a)
                {
                    UserInterface.PrintLine(
                        $"{a.Name} | Defense {a.Defense} | DEF Bonus {a.DefenseBonus}",
                        ConsoleColor.Blue
                    );
                }
                else
                {
                    UserInterface.PrintLine($"{item.Name} | {item.Description}", ConsoleColor.Magenta);
                }

                index++;
            }

            Console.WriteLine("\n=================\n");
        }

        // -------------------
        // Selection
        // -------------------
        public Item SelectItem()
        {
            List<Item> all = GetAllItems();
            if (all.Count == 0)
            {
                UserInterface.PrintLine("Your inventory is empty.");
                return null;
            }

            UserInterface.PrintPrompt("Select item number (0 to cancel): ");
            string input = Console.ReadLine();

            if (!int.TryParse(input, out int choice) || choice < 0 || choice > all.Count)
            {
                UserInterface.PrintLine("Invalid choice.");
                return null;
            }

            if (choice == 0)
                return null;

            return all[choice - 1];
        }

        // -------------------
        // Equip / Use
        // -------------------
        public void EquipOrUseItem(Character player, Item item)
        {
            if (item is Consumable c)
            {
                player.CurrentHealth = Math.Min(player.MaxHealth, player.CurrentHealth + c.HealAmount);
                RemoveConsumable(c);
                UserInterface.PrintLine($"{player.Name} used {c.Name} and healed {c.HealAmount} HP.");
            }
            else if (item is Weapons w)
            {
                // Return old weapon to inventory
                if (player.EquippedWeapon != null)
                    AddWeapon(player.EquippedWeapon);

                RemoveWeapon(w);
                player.EquipWeapon(w);
            }
            else if (item is Armour a)
            {
                if (player.EquippedArmor != null)
                    AddArmour(player.EquippedArmor);

                RemoveArmor(a);
                player.EquipArmor(a);
            }
            else
            {
                UserInterface.PrintLine("This item cannot be used.");
            }
        }

        // ------------------------
        // Selecting Usable Items
        // ------------------------
        // Fixed implementation — lists consumables from this inventory instance
        public Item SelectUsableItem()
        {
            var usable = consumables.Keys.ToList(); // only consumables are usable here

            if (usable.Count == 0)
            {
                UserInterface.PrintBattleMessage("You have no usable items!");
                return null;
            }

            for (int i = 0; i < usable.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {usable[i].Name} (Qty: {consumables[usable[i]]})");
            }

            Console.Write("> ");
            if (int.TryParse(Console.ReadLine(), out int choice))
            {
                if (choice >= 1 && choice <= usable.Count)
                    return usable[choice - 1];
            }

            return null;
        }

        // -------------------
        // Inspect
        // -------------------
        public void ItemInspect(Character player, Item item)
        {
            UserInterface.PrintHeader($"\nInspecting {item.Name}:\n", ConsoleColor.Yellow);
            UserInterface.PrintLine($"Description: {item.Description}");

            if (item is Consumable c)
            {
                UserInterface.PrintLine($"Type: Consumable");
                UserInterface.PrintLine($"Heals: {c.HealAmount} HP");
                UserInterface.PrintLine($"Quantity: {consumables[c]}");
            }
            else if (item is Weapons w)
            {
                UserInterface.PrintLine($"Type: Weapon");
                UserInterface.PrintLine($"Damage: {w.Damage}");
                UserInterface.PrintLine($"Strength Bonus: {w.StrengthBonus}");
            }
            else if (item is Armour a)
            {
                UserInterface.PrintLine($"Type: Armour");
                UserInterface.PrintLine($"Defense: {a.Defense}");
                UserInterface.PrintLine($"Defense Bonus: {a.DefenseBonus}");
            }
            else
            {
                UserInterface.PrintLine("Type: Unique Item");
            }
        }

        // -------------------
        // Drop Items
        // -------------------
        public void DropItem(Character player, Item item)
        {
            // Unequip first if equipped
            if (item is Weapons w && player.EquippedWeapon == w)
                player.UnequipWeapon();

            if (item is Armour a && player.EquippedArmor == a)
                player.UnequipArmor();

            bool removed =
                (item is Consumable c && RemoveConsumable(c))
                || (item is Weapons w2 && RemoveWeapon(w2))
                || (item is Armour a2 && RemoveArmor(a2))
                || (item is Item u && RemoveUniqueItem(u));

            if (removed)
                UserInterface.PrintLine($"{item.Name} dropped.");
            else
                UserInterface.PrintLine($"Could not drop {item.Name}.");
        }

        // -------------------
        // Action Menu
        // -------------------
        public void ItemAction(Character player, Item item)
        {
            UserInterface.PrintLine($"\nWhat do you want to do with {item.Name}?");
            UserInterface.PrintLine("1. Use/Equip");
            UserInterface.PrintLine("2. Drop");
            UserInterface.PrintLine("3. Inspect");
            UserInterface.PrintLine("4. Cancel");
            UserInterface.PrintPrompt("Choose an option: ");

            string input = Console.ReadLine();

            switch (input)
            {
                case "1":
                    EquipOrUseItem(player, item);
                    break;
                case "2":
                    DropItem(player, item);
                    break;
                case "3":
                    ItemInspect(player, item);
                    break;
                case "4":
                    UserInterface.PrintLine("Cancelled.");
                    break;
                default:
                    UserInterface.PrintLine("Invalid input.");
                    break;
            }
        }

        // -------------------
        // Open Inventory Loop
        // -------------------
        public void OpenInventory(Character player)
        {
            while (true)
            {
                ShowInventory();
                Item item = SelectItem();
                if (item == null)
                    break;

                ItemAction(player, item);
            }
        }
    }
}
