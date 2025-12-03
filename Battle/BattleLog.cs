using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RPG.BattleSystem
{
    public class BattleLog
    {
        private static readonly Queue<string> _battleLogQueue = new Queue<string>();
        private const int maxEntry = 12;    

        public static void Add(string message)
        {
            if (_battleLogQueue.Count >= maxEntry)
            {
                _battleLogQueue.Dequeue();
            }
            _battleLogQueue.Enqueue(message);
        }

        public static void Show()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\n===== Battle Log =====");

            foreach (var entry in _battleLogQueue)
                Console.WriteLine(entry);

            Console.WriteLine("======================\n");
            Console.ResetColor();
        }

        public static void Clear() { _battleLogQueue.Clear(); }
    }
}
