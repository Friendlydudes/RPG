using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RPG.Battle.BattleSystem
{
    public class BattleActor
    {
        public Character Character { get; }
        public bool IsPlayer { get; }

        public BattleActor(Character character, bool IsPlayer)
        {
            Character = character;
            IsPlayer
        }
    }
}
