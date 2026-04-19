using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avancerad.Net_labb2
{
    internal class Race
    {
        public static bool IsPaused { get; set; } = false;
        private static bool _winnerFound = false;
        private static readonly object _lock = new object();



        public static void StartRace(IEnumerable<Car> cars)
        {
            Console.Clear();
            Console.WriteLine("Loppet startar nu! Tryck på ENTER när som helst för statusuppdatering ");
            foreach (var car in cars)
            {
                Thread carThread = new Thread(car.Drive);
                carThread.Start();
            }
        }

        public static void RegisterFinish(Car car)
        {
            lock (_lock)
            {
                if (!_winnerFound)
                {
                    _winnerFound = true;
                    Console.WriteLine($"\nGRATTIS {car.Name}! Du vann hela loppet med din {car.Brand}!");
                }
                else
                {
                    Console.WriteLine($"{car.Name} har gått i mål");
                }
            }
        }
        public static void ShowStatus(List<Car> cars)
        {
            IsPaused = true;

            Thread.Sleep(1000);

            lock (_lock)
            {
                Console.WriteLine();
                Console.WriteLine("STATUS (PAUSE 5 SEK)");

                var sortedCars = cars.OrderByDescending(c => c.Distance).ToList();

                for (int i = 0; i < sortedCars.Count; i++)
                {
                    var c = sortedCars[i];
                    Console.ForegroundColor = c.Color;
                    Console.WriteLine($"{i + 1}. {c.Name,-12} | {c.Brand,-10} | {c.Distance,4} m | {c.Speed,3} km/h");
                }
                Thread.Sleep(5000);

                while (Console.KeyAvailable)
                {
                    Console.ReadKey(true);
                }
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("\nRacet fortsätter");
                IsPaused = false;
            }
        }
        public static void StartGame()
        {
            var cars = Menu.CreateCars();
            Race.StartRace(cars);

            while (cars.Any(c => c.Distance < 2000))
            {
                if (Console.KeyAvailable)
                {
                    var key = Console.ReadKey(true);
                    if (key.Key == ConsoleKey.Enter)
                    {
                        Race.ShowStatus(cars);
                        Console.WriteLine("\nTryck på ENTER för ny status...");
                    }
                }
            }
        }
    }
}


