using Avancerad.Net_labb2.Tools;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Avancerad.Net_labb2
{
    internal class RaceEvent
    {
        private static Random _rnd = new Random();

        public static void HandleRandomEvent(Car car)
        {
            int chance = _rnd.Next(1, 51);

            if (chance == 1)
            {
                ApplyPenalty(car, $"{car.Name}s {car.Brand} fick SOPPATORSK! +15 Sekunder", 1500);
            }
            else if (chance <= 3)
            {
                ApplyPenalty(car, $"{car.Name}s {car.Brand} fick PUNKTERING! +10 Sekunder", 1500);
                
            }
            else if (chance <= 8)
            {
                ApplyPenalty(car, $"{car.Name}, DU HAR FÅGEL!  +5 Sekunder", 500);
                
            }
            else if (chance <= 18)
            {
                lock (Console.Out)
                {
                    UI.PrintColoredLine($"{car.Name}s {car.Brand} verkar ha MOTORPROBLEM! -1 km/h", car.Color);
                }
                car.Speed--;
            }
        }

        private static void ApplyPenalty(Car car, string message, int delay)
        {
            lock (Console.Out)
            {
                UI.PrintColoredLine($"{car.Name}s {car.Brand} {message}", car.Color);
            }
            Thread.Sleep(delay);
        }
    }
}

