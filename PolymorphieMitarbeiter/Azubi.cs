using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VererbungMitarbeiter
{
    public class Azubi : Mitarbeiter
    {
        private int schulstunden;
        private int arbeitsstunden;

        public Azubi(string name, string vorname, double gehalt, int schulstunden) : base(name, vorname, gehalt)
        {
            this.schulstunden = schulstunden;
        }

        public void Lernen()
        {
            Console.WriteLine("Der Azubi lernt.");
        }

        public override void Arbeiten()
        {
            Console.WriteLine("Der Azubi arbeitet {0}", arbeitsstunden);
        }

    }
}
