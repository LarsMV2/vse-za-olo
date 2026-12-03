using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ljudje;

namespace Naloga03
{
    internal class Profesor : Oseba
    {
        private string[] predmeti;

        public string[] Predmeti
        {
            get { return predmeti; }
            set { predmeti = value; }
        }

        public Profesor() : base()
        {
            predmeti = new string[0];
        }

        public Profesor(string ime, string priimek, DateTime datum, string[] predmeti)
            : base(ime, priimek, datum)
        {
            this.predmeti = predmeti;
        }

        public override string ToString()
        {
            return base.ToString() + ", " + string.Join(", ", predmeti);
        }

        public new void Izpisi()
        {
            base.Izpisi();
            Console.WriteLine("Profesor: " + string.Join(", ", predmeti));
        }

        public new void Vpisi()
        {
            base.Vpisi();
            Console.Write("Stevilo predmetov: ");
            int n = int.Parse(Console.ReadLine());
            predmeti = new string[n];
            for (int i = 0; i < n; i++)
            {
                Console.Write("Predmet: ");
                predmeti[i] = Console.ReadLine();
            }
        }
    }
}
