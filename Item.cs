using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RPG
{
    public abstract class Item
    {
        public string Name { get;}
        public string Description { get;}

        public Item(string name, string description)
        {
            Name = name;
            Description = description;
        }
        public override string ToString()
        {
            return ($"Name: {Name} Description: {Description}");
        }
    }
    public class Consumable : Item
    {
        public int HealAmount { get; }
        public Consumable(string name, string description, int healAmount)
            : base(name, description)
        {
            HealAmount = healAmount;
        }
    }

    public class Weapons : Item
    {
        public int Damage { get; }
        public int StrengthBonus { get; }
        public Weapons(string name, string description, int damage, int strengthBonus)
            : base(name, description)
        {

            Damage = damage;
            StrengthBonus = strengthBonus;
        }
        public override string ToString()
        {
            if (StrengthBonus > 0)
            {
                return ($"Name: {Name} Damage: {Damage} StrengthBonus: {StrengthBonus}");
            }
            else
            { return ($"Damage: {Damage}"); }
        }
    }
    public class Armour : Item
    {
        public int Defense { get; }
        public int DefenseBonus { get; }
        public Armour(string name, string description, int defense, int defenseBonus)
            : base(name, description)
        {
            Defense = defense;
            DefenseBonus = defenseBonus;
        }
        public override string ToString()
        {
            if (DefenseBonus > 0)
                return $"{Name} (Defense: {Defense}, DEF+{DefenseBonus})";
            else
                return $"{Name} (Defense: {Defense})";
        }
    }
    public class UniqueItems : Item
    {
        public UniqueItems(string name, string description)
            : base(name, description)
        {
        }
    }
}
