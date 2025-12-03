using System;

namespace RPG
{
    public class Character
    {
        public Inventory Inventory { get; private set; } = new Inventory();
        public string Name { get; set; }

        public bool IsDefending { get; set; } = false;

        private int _level;
        private int _maxHealth;
        private int _currentHealth;
        private int _maxMana;
        private int _currentMana;
        private int _currentXP;

        public Weapons EquippedWeapon { get; private set; }
        public Armour EquippedArmor { get; private set; }

        // ---------- BASE ATTRIBUTES ----------
        public int Strength { get; set; }
        public int Defense { get; set; }
        public int Agility { get; set; }

        // ---------- EFFECTIVE STATS ----------
        public int EffectiveStrength => Strength + (EquippedWeapon?.StrengthBonus ?? 0);
        public int EffectiveDefense => Defense + (EquippedArmor?.DefenseBonus ?? 0);

        // ---------- HEALTH / MANA ----------
        public int MaxHealth
        {
            get => _maxHealth;
            protected set => _maxHealth = value;
        }

        public int CurrentHealth
        {
            get => _currentHealth;
            set => _currentHealth = Math.Min(value, MaxHealth);
        }

        public int MaxMana
        {
            get => _maxMana;
            set => _maxMana = value;
        }

        public int CurrentMana
        {
            get => _currentMana;
            set => _currentMana = Math.Min(value, MaxMana);
        }

        // ---------- XP / LEVEL ----------
        public int MaxXP { get; private set; }

        public int CurrentXP
        {
            get => _currentXP;
            set
            {
                _currentXP = value;
                while (_currentXP >= MaxXP)
                {
                    _currentXP -= MaxXP;
                    LevelUp();
                }
            }
        }

        public int Level
        {
            get => _level;
            set
            {
                _level = value;

                // Auto-scaling
                MaxHealth = 100 + (_level - 1) * 20;
                Strength = 10 + (_level - 1) * 2;
                Defense = 5 + (_level - 1) * 1;
                MaxMana = 50 + (_level - 1) * 10;

                CurrentHealth = MaxHealth;
                CurrentMana = MaxMana;

                MaxXP = 100 * _level;
            }
        }

        public bool IsAlive => CurrentHealth > 0;
        public bool Fled { get; set; } = false;

        private static readonly Random _random = new Random();

        // ---------- CONSTRUCTOR ----------
        public Character(string name, int maxHealth, int strength, int defense, int mana, int agility, int level = 1)
        {
            Name = name;

            _level = level;
            MaxHealth = maxHealth;
            CurrentHealth = maxHealth;
            Strength = strength;
            Defense = defense;
            MaxMana = mana;
            CurrentMana = mana;
            Agility = agility;
            MaxXP = 100 * level;
        }

        // ---------- EQUIP / UNEQUIP ----------
        public virtual void EquipWeapon(Weapons weapon)
        {
            if (EquippedWeapon != null)
                Strength -= EquippedWeapon.StrengthBonus;

            EquippedWeapon = weapon;
            Strength += weapon.StrengthBonus;

            UserInterface.PrintSuccess($"{Name} equipped {weapon.Name}!");
        }

        public virtual void UnequipWeapon()
        {
            if (EquippedWeapon == null)
            {
                UserInterface.PrintLine("No weapon equipped.", ConsoleColor.DarkGray);
                return;
            }

            Strength -= EquippedWeapon.StrengthBonus;
            UserInterface.PrintSuccess($"{Name} unequipped {EquippedWeapon.Name}!");
            EquippedWeapon = null;
        }

        public virtual void EquipArmor(Armour armor)
        {
            if (EquippedArmor != null)
                Defense -= EquippedArmor.DefenseBonus;

            EquippedArmor = armor;
            Defense += armor.DefenseBonus;

            UserInterface.PrintSuccess($"{Name} equipped {armor.Name}!");
        }

        public virtual void UnequipArmor()
        {
            if (EquippedArmor == null)
            {
                UserInterface.PrintLine("No armor equipped.", ConsoleColor.DarkGray);
                return;
            }

            Defense -= EquippedArmor.DefenseBonus;
            UserInterface.PrintSuccess($"{Name} unequipped {EquippedArmor.Name}!");
            EquippedArmor = null;
        }

        // ---------- COMBAT ----------
        public virtual void TakeDamage(int damage)
        {
            int baseDamage = Math.Max(damage - EffectiveDefense, 1);

            if (IsDefending)
            {
                baseDamage /= 2; // Reduce damage by 50%
                IsDefending = false; // Only applies to one attack
                UserInterface.PrintLine($"{Name} blocks the attack! Damage reduced!", ConsoleColor.Cyan);
            }

            CurrentHealth -= baseDamage;
            UserInterface.PrintLine($"{Name} takes {baseDamage} damage! ({CurrentHealth}/{MaxHealth})");
        }

        public virtual void Attack(Character target)
        {
            int variance = _random.Next(0, 10);
            int rawDamage = EffectiveStrength + variance;


            target.TakeDamage(rawDamage);
        }

        public virtual bool Flee(Character target)
        {
            int chance = Agility - target.Agility + 50;
            int roll = _random.Next(1, 101);

            if (roll <= chance)
            {
                Fled = true;
                Console.WriteLine($"{Name} successfully fled!");
                return true;
            }

            Console.WriteLine($"{Name} failed to flee!");
            return false;
        }

        public virtual void MagicAttack(Character target, int manaCost, int dmg)
        {
            if (CurrentMana < manaCost)
            {
                Console.WriteLine($"{Name} lacks mana!");
                return;
            }

            CurrentMana -= manaCost;
            Console.WriteLine($"{Name} casts a spell!");
            target.TakeDamage(dmg);
        }

        public virtual void Defend(Character player)
        {
            IsDefending = true;
            UserInterface.PrintLine($"{Name} is in a defensive stance! Incoming damage will be reduced.", ConsoleColor.Gray);
        }

        protected virtual void LevelUp()
        {
            Level++; // auto-scales stats
            Console.WriteLine($"{Name} leveled up to {Level}!");
        }
    }
}
