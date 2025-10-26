using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practic11_2
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Phone mobilnik = new Phone("iPhone 11", 71);

            mobilnik.Use();
            mobilnik.Use();
            mobilnik.Use();

            mobilnik.Battery = 150;

            mobilnik.Use();

        }
    }
}
