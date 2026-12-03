using System;

namespace Ljudje
{
    public class Student : Oseba
    {
        private string vpisnaStevilka;
        private string smer;

        public string VpisnaStevilka
        {
            get { return vpisnaStevilka; }
            set { vpisnaStevilka = value; }
        }

        public string Smer
        {
            get { return smer; }
            set { smer = value; }
        }

        public Student() : base()
        {
            vpisnaStevilka = "";
            smer = "";
        }

        public Student(string ime, string priimek, DateTime rojstniDatum)
            : base(ime, priimek, rojstniDatum)
        {
            vpisnaStevilka = "";
            smer = "";
        }

        public Student(string ime, string priimek, DateTime rojstniDatum, string vpisnaStevilka, string smer)
            : base(ime, priimek, rojstniDatum)
        {
            this.vpisnaStevilka = vpisnaStevilka;
            this.smer = smer;
        }

        public override string ToString()
        {
            return base.ToString() + ", " + vpisnaStevilka + ", " + smer;
        }

        public new void Izpisi()
        {
            base.Izpisi();
            Console.WriteLine("Student: " + vpisnaStevilka + ", " + smer);
        }

        public static void Izpisi(Student s)
        {
            Oseba o = new Oseba(s.Ime, s.Priimek, s.RojstniDatum);
            o.Izpisi();
            Console.WriteLine("Student: " + s.vpisnaStevilka + ", " + s.smer);
        }

        public new void Vpisi()
        {
            base.Vpisi();
            Console.Write("Vpisna stevilka: ");
            vpisnaStevilka = Console.ReadLine();
            Console.Write("Smer: ");
            smer = Console.ReadLine();
        }

        public int Starost()
        {
            return DateTime.Today.Year - RojstniDatum.Year;
        }

        public bool IstaSmer(Student s)
        {
            return smer == s.Smer;
        }

        public static void Izpis(Student[] studenti, string smer)
        {
            foreach (Student s in studenti)
            {
                if (s != null && s.Smer == smer)
                {
                    s.Izpisi();
                }
            }
        }
    }
}
