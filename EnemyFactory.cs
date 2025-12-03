using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RPG.Enemies;
using System.Reflection;

namespace RPG
{
    public static class EnemyFactory
    {
        private static List<Func<Enemy>> enemyCreators = new List<Func<Enemy>>
        {
            () => new Goblin(),
            () => new Orc(),
            () => new Bandit(),
            () => new WarLock()
        };

        private static readonly Random rng = new Random();

        public static Enemy CreateEnemy(String type)
        {
            switch (type.ToLower())
            {
                case "goblin": return new Goblin();
                case "orc": return new Orc();
                case "warlock": return new WarLock();
                case "bandit": return new Bandit();
                default: return new Bandit(); // return specific subclass for consistency
            }
        }

        // Existing parameterless API preserved
        public static Enemy GetRandomEnemy()
            => GetRandomEnemy(1);

        // New overload used by Game.Start(player.Level)
        public static Enemy GetRandomEnemy(int playerLevel)
        {
            var createEnemy = enemyCreators[rng.Next(enemyCreators.Count)];
            var enemy = createEnemy();

            // Ensure at least level 1
            enemy.Level = Math.Max(1, playerLevel);

            // Simple scaling: ~15% stat increase per level above 1
            double scale = 1.0 + (enemy.Level - 1) * 0.15;

            // Capture base stats before applying scaling to avoid compounding effects
            int baseMaxHealth = enemy.MaxHealth;
            int baseStrength = enemy.Strength;
            int baseDefense = enemy.Defense;
            int baseMaxMana = enemy.MaxMana;
            int baseAgility = enemy.Agility;

            int newMaxHealth = Math.Max(1, (int)(baseMaxHealth * scale));

            // Try to set MaxHealth safely even if the property setter is not public.
            // Use reflection to find the setter dummy!!! or set it as the backing field of that thing
            void SetMaxHealthUsingReflection(Character c, int value)
            {
                var prop = typeof(Character).GetProperty("MaxHealth", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                var setMethod = prop?.GetSetMethod(true);

                if (setMethod != null)
                {
                    // Invoke setter even if it's non-public (GetSetMethod(true) returns non-public setter)
                    setMethod.Invoke(c, new object[] { value });
                    return;
                }

                // Fallback to backing field names commonly produced by compilers or used in code
                var field = c.GetType().GetField("_maxHealth", BindingFlags.Instance | BindingFlags.NonPublic)
                            ?? typeof(Character).GetField("_maxHealth", BindingFlags.Instance | BindingFlags.NonPublic)
                            ?? c.GetType().GetField("<MaxHealth>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic)
                            ?? typeof(Character).GetField("<MaxHealth>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic);

                if (field != null)
                {
                    field.SetValue(c, value);
                }
                // If neither setter nor backing field found, we silently skip to avoid compile error.
            }

            SetMaxHealthUsingReflection(enemy, newMaxHealth);
            enemy.CurrentHealth = newMaxHealth;

            enemy.Strength = Math.Max(1, (int)(baseStrength * scale));
            enemy.Defense = Math.Max(0, (int)(baseDefense * scale));
            enemy.MaxMana = Math.Max(0, (int)(baseMaxMana * scale));
            enemy.CurrentMana = enemy.MaxMana;
            enemy.Agility = Math.Max(0, (int)(baseAgility * scale));

            return enemy;
        }
    }
}
