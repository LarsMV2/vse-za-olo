using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ljudje;

namespace Naloga02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student[] studenti = new Student[10];

            studenti[0] = new Student("Ana", "Novak", new DateTime(2001, 5, 12), "1111", "Racunalnistvo");
            studenti[1] = new Student("Bor", "Kovac", new DateTime(2000, 8, 3), "1112", "Racunalnistvo");
            studenti[2] = new Student("Cene", "Horvat", new DateTime(2002, 1, 1), "1113", "Informatika");
            studenti[3] = new Student("Dora", "Zupan", new DateTime(2000, 11, 22), "1114", "Racunalnistvo");
            studenti[4] = new Student("Eva", "Kos", new DateTime(2001, 4, 9), "1115", "Mehatronika");
            studenti[5] = new Student("Filip", "Rozic", new DateTime(1999, 6, 17), "1116", "Informatika");
            studenti[6] = new Student("Gaja", "Potocnik", new DateTime(2002, 9, 30), "1117", "Mehatronika");
            studenti[7] = new Student("Hana", "Mlakar", new DateTime(2001, 2, 5), "1118", "Racunalnistvo");

            for (int i = 8; i < 10; i++)
            {
                studenti[i] = new Student();
                studenti[i].Vpisi();
            }

            Console.WriteLine(studenti[0].Ime + " " + studenti[0].Starost());
            Console.WriteLine(studenti[0].ToString());
            studenti[1].Izpisi();
            Student.Izpisi(studenti[2]);
            Student.Izpis(studenti, "Racunalnistvo");

            studenti[4].Smer = "Racunalnistvo";
            Console.WriteLine(studenti[4].VpisnaStevilka + " " + studenti[4].Smer + " " + studenti[4].IstaSmer(studenti[0]));

            foreach (Student s in studenti)
            {
                Console.WriteLine(s);
            }
        }
    }
}
