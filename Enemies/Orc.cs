using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RPG.Enemies
{
    public class Orc : Enemy
    {
        public Orc() : base(nameof(Orc))
        {
            MaxHealth = 150;
            CurrentHealth = MaxHealth;
            Strength = 8;
            Defense = 7;
            Agility = 2;
            Level = 3;
        }

        public override void EnemyAI(Character player)
        {
            if (CurrentHealth < 70)
            {
                Strength += 1;
                UserInterface.PrintLine($"{Name} roars in anger and fights with renewed vigor!", ConsoleColor.Red);
            }
        }
    }
}
