using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace RPG.Enemies
{
    public class Bandit : Enemy
    {
        public Bandit() : base(nameof(Bandit))
        {
            MaxHealth = 80;
            CurrentHealth = MaxHealth;
            Strength = 6;
            Defense = 4;
            Agility = 5;
            Level = 2;
        }
        public override void EnemyAI(Character player)
        {
            // When the health is below 30% the banditt will flee or at least try to
            if (CurrentHealth < MaxHealth * 0.3) // below 30% HP
            {
                if (Flee(player))
                {
                    UserInterface.PrintLine($"{Name} escaped into the shadows!", ConsoleColor.DarkGray);
                    return; // Ends its turn or removes from battle
                }
            }

            // Otherwise, attack
            Attack(player);
        }
    }
}
