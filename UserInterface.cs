using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace RPG
{
    public class UserInterface
    {
        public static void PrintLine(string text, ConsoleColor Colour = ConsoleColor.White)
        {
            Console.ForegroundColor = Colour;
            Console.WriteLine(text);
            Console.ResetColor();
        }
        public static void PrintPrompt(string text)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write(text);
            Console.ResetColor();
        }
        public static void PrintHeader(string text, ConsoleColor Colour = ConsoleColor.White)
        {
            Console.ForegroundColor = Colour;
            Console.Write(text);
            Console.ResetColor();
        }
        public static void PrintBattleMessage(string text, ConsoleColor Colour = ConsoleColor.White)
        {
            Console.ForegroundColor = Colour;
            Console.Write(text);
            Console.ResetColor();
        }
        public static void PrintSuccess(string text)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write(text);
            Console.ResetColor();
        }
        public static void SlowPrint(string text)
        {
            static async Task Main(string text)
            {
                foreach (char c in text)
                {
                    UserInterface.PrintLine(c.ToString());
                    await Task.Delay(200); // Delay for 200 milliseconds
                }
            }
        }
        public static void PrintTitleCard()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Magenta;

            string[] lines = new string[]
            {
        "❀~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~❀",
        CenterText("⚔️  Console Realms   ⚔️", 100),
        CenterText("An Epic Console Quest!  THIS IS NOT THE TITLE BUT ONLY A PLACEHOLDER", 100, ConsoleColor.Cyan),
        "❀~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~❀"
            };

            // Calculate vertical padding
            int verticalPadding = Math.Max(0, (Console.WindowHeight - lines.Length) / 2);

            // Print empty lines for vertical centering
            for (int i = 0; i < verticalPadding; i++)
                Console.WriteLine();

            // Print each line slowly
            foreach (var line in lines)
            {
                SlowPrint(line, 15); // 15ms delay per char
            }

            Console.ResetColor();
        }

        /// <summary>
        /// Centers text horizontally in the console
        /// </summary>
        private static string CenterText(string text, int consoleWidth, ConsoleColor? color = null)
        {
            int padding = (consoleWidth - text.Length) / 2;
            string line = new string(' ', Math.Max(0, padding)) + text;

            if (color.HasValue)
                Console.ForegroundColor = color.Value;

            return line;
        }

        /// <summary>
        /// Prints text character by character
        /// </summary>
        public static void SlowPrint(string text, int delayMs = 20)
        {
            foreach (char c in text)
            {
                Console.Write(c);
                System.Threading.Thread.Sleep(delayMs);
            }
            Console.WriteLine();
        }

    }
}
