using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RPG.Enemies
{
    public class WarLock : Enemy
    {
        public WarLock() : base(nameof(WarLock))
        {
            MaxHealth = 60;
            CurrentHealth = MaxHealth;
            MaxMana = 80;
            CurrentMana = MaxMana;
            Strength = 4;
            Defense = 4;
            Agility = 5;
            Level = 2;
        }
        public override void EnemyAI(Character player)
        {
            //ADD MANA REGENERATION LATER
            if (player.CurrentHealth <= 50)
            {
                UserInterface.PrintBattleMessage("YOUR SOUL IS MINE HAHAHAHA!!!", ConsoleColor.Red);
            }
            base.MagicAttack(player, 20, 25);
        }
    }
}
