using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Naloga01
{
    internal class Tocka3D : Tocka
    {
        private double z;

        public Tocka3D() : base(0, 0)
        {
        }

        public Tocka3D(double x, double y, double z) : base(x, y)
        {
            this.z = z;
        }

        public double Z
        {
            get { return z; }
            set { z = value; }
        }

        public double Razdalja(Tocka3D t)
        {
            return Math.Sqrt((X - t.X) * (X - t.X) + (Y - t.Y) * (Y - t.Y) + (z - t.z) * (z - t.z));
        }

        public new void Izpisi()
        {
            base.Izpisi();
            Console.WriteLine("z: " + z);
        }

        public static void Izpisi(Tocka3D t)
        {
            Tocka.Izpisi(t);
            Console.WriteLine("z: " + t.z);
        }
    }
}
