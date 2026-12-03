using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ljudje;

namespace Naloga03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Oseba[] osebe = new Oseba[5];

            for (int i = 0; i < osebe.Length; i++)
            {
                Console.Write("Vrsta (o/s/p): ");
                string vrsta = Console.ReadLine();

                if (vrsta == "s")
                {
                    Student s = new Student();
                    s.Vpisi();
                    osebe[i] = s;
                }
                else if (vrsta == "p")
                {
                    Profesor p = new Profesor();
                    p.Vpisi();
                    osebe[i] = p;
                }
                else
                {
                    Oseba o = new Oseba();
                    o.Vpisi();
                    osebe[i] = o;
                }
            }

            Console.WriteLine("--- Osebe ---");
            foreach (Oseba o in osebe)
            {
                if (o is Student || o is Profesor)
                {
                    continue;
                }
                o.Izpisi();
            }

            Console.WriteLine("--- Studenti ---");
            foreach (Oseba o in osebe)
            {
                if (o is Student)
                {
                    ((Student)o).Izpisi();
                }
            }

            Console.WriteLine("--- Profesorji ---");
            foreach (Oseba o in osebe)
            {
                if (o is Profesor)
                {
                    ((Profesor)o).Izpisi();
                }
            }

            Console.WriteLine("--- Osebe (GetType) ---");
            foreach (Oseba o in osebe)
            {
                if (o.GetType() == typeof(Oseba))
                {
                    o.Izpisi();
                }
            }

            Console.WriteLine("--- Studenti (GetType) ---");
            foreach (Oseba o in osebe)
            {
                if (o.GetType() == typeof(Student))
                {
                    ((Student)o).Izpisi();
                }
            }

            Console.WriteLine("--- Profesorji (GetType) ---");
            foreach (Oseba o in osebe)
            {
                if (o.GetType() == typeof(Profesor))
                {
                    ((Profesor)o).Izpisi();
                }
            }
        }
    }
}
