using Avancerad.Net_labb2.Tools;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace Avancerad.Net_labb2
{
    internal class Menu
    {

        public static List<Car> CreateCars()
        {
            var cars = new List<Car>();
            Console.WriteLine("Hur många bilar ska delta i racet? (måste vara mins 2 och max 10)");
            var numberOfCars = Input.GetNumberFromUser(2, 10);

            for (int i = 1; i <= numberOfCars; i++)
            {
                Console.WriteLine($"\n Bil nummer {i}: ");
                var newCar = new Car(); 

                Console.Write("Namn på förare: ");
                newCar.Name = Console.ReadLine();

                Console.Write("Märke på bil: ");
                newCar.Brand = Console.ReadLine();

                newCar.Color = Input.GetColorFromUser(); 

                cars.Add(newCar);
            }
            return cars;
        }
    }
}
