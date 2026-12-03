using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Naloga01
{
    internal class Tocka
    {
        private double x;
        private double y;

        public Tocka() : this(0, 0)
        {
        }

        public Tocka(double x, double y)
        {
            this.x = x;
            this.y = y;
        }

        public double X
        {
            get { return x; }
            set { x = value; }
        }

        public double Y
        {
            get { return y; }
            set { y = value; }
        }

        public double Razdalja(Tocka t)
        {
            return Math.Sqrt((x - t.x) * (x - t.x) + (y - t.y) * (y - t.y));
        }

        public void Izpisi()
        {
            Console.WriteLine("Tocka: " + x + ", " + y);
        }

        public static void Izpisi(Tocka t)
        {
            Console.WriteLine("Tocka: " + t.x + ", " + t.y);
        }
    }
}
