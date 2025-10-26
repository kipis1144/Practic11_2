using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practic11_2
{
    internal class Phone
    {

        private int battery;
        private string brand;

        public int Battery { 
            get { return battery; } 
            set {
                if (value >= 0 && value <= 100)
                {
                    battery = value;
                }
                else {
                    Console.WriteLine("Заряд должен быть в диапазоне 0-100");
                }
            }
        }

        public string Brand {
            get; set;
        }

        public Phone(string brand, int battery) { 
            Battery = battery;
            Brand = brand;
        }

        public void Use() {
            Battery = Battery - 10;
            Console.WriteLine($"{Brand}: заряд {Battery}%.");
        }
    }
}
