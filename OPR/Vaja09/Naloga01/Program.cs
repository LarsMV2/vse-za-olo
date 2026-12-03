using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Naloga01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Tocka t1 = new Tocka(0, 0);
            Tocka t2 = new Tocka(3, 4);
            t1.Izpisi();
            Tocka.Izpisi(t2);
            Console.WriteLine("Razdalja: " + t1.Razdalja(t2));

            Tocka3D a = new Tocka3D(1, 2, 3);
            Tocka3D b = new Tocka3D(4, 6, 3);
            a.Izpisi();
            Tocka3D.Izpisi(a);
            Console.WriteLine("Razdalja: " + a.Razdalja(b));

            Pravokotnik p = new Pravokotnik(0, 0, 10, 5);
            p.Izpisi();
            Pravokotnik.Izpisi(p);
            Console.WriteLine("Ploscina: " + p.Ploscina());
            Console.WriteLine("Obseg: " + p.Obseg());
        }
    }
}
