using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Naloga01
{
    internal class Pravokotnik : Tocka
    {
        private Tocka spodnjiDesni;

        public Pravokotnik() : base(0, 0)
        {
            spodnjiDesni = new Tocka();
        }

        public Pravokotnik(double x1, double y1, double x2, double y2) : base(x1, y1)
        {
            spodnjiDesni = new Tocka(x2, y2);
        }

        public Tocka SpodnjiDesni
        {
            get { return spodnjiDesni; }
            set { spodnjiDesni = value; }
        }

        public double A()
        {
            return Math.Abs(spodnjiDesni.X - X);
        }

        public double B()
        {
            return Math.Abs(spodnjiDesni.Y - Y);
        }

        public double Ploscina()
        {
            return A() * B();
        }

        public double Obseg()
        {
            return 2 * (A() + B());
        }

        public new void Izpisi()
        {
            base.Izpisi();
            Console.WriteLine("Stranici: " + A() + ", " + B());
        }

        public static void Izpisi(Pravokotnik p)
        {
            Tocka.Izpisi(p);
            Console.WriteLine("Stranici: " + p.A() + ", " + p.B());
        }
    }
}
