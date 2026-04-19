using Avancerad.Net_labb2.Tools;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Avancerad.Net_labb2
{
    internal class Car
    {
        public string Brand { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;
        public ConsoleColor Color { get; set; } 

        public int Speed { get; set; } = 120;

        public int Distance { get; set; } = 0;

        

        public void Drive()
        {
            var seconds = 0;

            while (Distance < 2000)
            {
                while (Race.IsPaused)
                {
                    Thread.Sleep(100);
                }
                Distance += (int)(Speed/3.6)  ;
                Thread.Sleep(1000);
                seconds += 1;
                if (seconds % 2 == 0 && seconds > 0)
                {
                    RaceEvent.HandleRandomEvent(this);
                }
            }
            Race.RegisterFinish(this);
        }
    }
}
