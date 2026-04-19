using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avancerad.Net_labb2.Tools
{
    internal class Input
    {

        public static int GetNumberFromUser(int min, int max)
        {
            int input;
            while (!int.TryParse(Console.ReadLine(), out input) || input < min || input > max)
            {
                Console.WriteLine($"Du måste väja ett heltal mellan {min} och {max}.");
            }
            return input;
        }
        public static ConsoleColor GetColorFromUser()
        {
            ConsoleColor chosenColor;
            Console.WriteLine("Välj en färg (Red, Blue, Green, Yellow, White, Magenta, Cyan, Grey):");
            while (!Enum.TryParse(Console.ReadLine(), out chosenColor))
            {   
                Console.WriteLine("Ogiltig färg, försök igen!");
            }
            return chosenColor;
        }


    }
}
