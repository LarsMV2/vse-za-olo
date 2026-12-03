using System;

namespace Ljudje
{
    public class Oseba
    {
        private string ime;
        private string priimek;
        private DateTime rojstniDatum;

        public string Ime
        {
            get { return ime; }
            set { ime = value; }
        }

        public string Priimek
        {
            get { return priimek; }
            set { priimek = value; }
        }

        public DateTime RojstniDatum
        {
            get { return rojstniDatum; }
            set { rojstniDatum = value; }
        }

        public Oseba()
        {
            ime = "";
            priimek = "";
            rojstniDatum = DateTime.Today;
        }

        public Oseba(string ime, string priimek, DateTime rojstniDatum)
        {
            this.ime = ime;
            this.priimek = priimek;
            this.rojstniDatum = rojstniDatum;
        }

        public override string ToString()
        {
            return ime + " " + priimek + ", " + rojstniDatum.ToString("dd.MM.yyyy");
        }

        public void Izpisi()
        {
            Console.WriteLine("Oseba: " + ime + " " + priimek + ", " + rojstniDatum.ToString("dd.MM.yyyy"));
        }

        public static void Izpisi(Oseba o)
        {
            Console.WriteLine("Oseba: " + o.ime + " " + o.priimek + ", " + o.rojstniDatum.ToString("dd.MM.yyyy"));
        }

        public void Vpisi()
        {
            Console.Write("Ime: ");
            ime = Console.ReadLine();
            Console.Write("Priimek: ");
            priimek = Console.ReadLine();
            Console.Write("Datum: ");
            rojstniDatum = DateTime.Parse(Console.ReadLine());
        }
    }
}
