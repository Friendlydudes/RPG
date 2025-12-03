using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RPG.Enemies
{
    public class Goblin : Enemy
    {
        public Goblin() : base("Goblin")
        {
            MaxHealth = 60;
            CurrentHealth = MaxHealth;
            Strength = 4;
            Defense = 3;
            Agility = 6;
            Level = 1;
        }

        public override void EnemyAI(Character player)
        {
            if (CurrentHealth < 15)
                UserInterface.PrintLine($"{Name} panics and attacks wildly!", ConsoleColor.Yellow);

            base.Attack(player);
        }
    }
}

