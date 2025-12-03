using System;
using System.Numerics;

namespace RPG
{
    public class Enemy : Character
    {
        Random enemyrnd = new Random();
        public Enemy(string name)
            : base(name, maxHealth: 80, strength: 4, defense: 2, mana: 20, agility: 8)
        {
            // MaxXP and Level handled by Character class
        }

        // Optional: unique enemy behavior
        public virtual void EnemyAI(Character target)
        {
            int roll = enemyrnd.Next(1, 101);

            if (CurrentHealth <= 50)
            {
                roll += 20;
            }

            if (roll <= 70)
            {
                Attack(target);
            }
            else if (roll <= 90)
            {
                UserInterface.PrintLine($"{Name} takes a defensive stance!", ConsoleColor.Gray);
                Defend(target); // <-- Enemy can now defend
            }
        }

        public override void TakeDamage(int damage)
        {
            int baseDamage = Math.Max(damage - EffectiveDefense, 1);

            if (IsDefending)
            {
                baseDamage /= 2;
                IsDefending = false;
                UserInterface.PrintLine($"{Name} blocks the attack! Damage reduced!", ConsoleColor.Cyan);
            }

            CurrentHealth -= baseDamage;
            UserInterface.PrintLine($"{Name} takes {baseDamage} damage! ({CurrentHealth}/{MaxHealth})");
        }

        // Optional: override LevelUp if enemies scale differently
        protected override void LevelUp()
        {
            base.LevelUp();
            // You can scale stats differently for enemies if desired
            MaxHealth += 10;
            Strength += 2;
            Defense += 1;
            CurrentHealth = MaxHealth;
        }

        
    }
}
