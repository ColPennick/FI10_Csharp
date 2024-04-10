using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VererbungMitarbeiter
{
    public class Mitarbeiter
    {
        private string name;
        private string vorname;
        private double gehalt;

        public Mitarbeiter(string pName, string pVorname, double pGehalt)
        {
            this.name = pName;
            this.vorname = pVorname;
            this.gehalt = pGehalt;
        }

        public virtual void Arbeiten()
        {
            //Console.WriteLine("Der Mitarbeiter arbeitet.");
            //Console.WriteLine("Der Mitarbeiter " + this.vorname + " " + this.name + " arbeitet.");
            //Console.WriteLine($"Der Mitarbeiter {this.vorname} {this.name} arbeitet.");
            Console.WriteLine("Der Mitarbeiter {0} {1} arbeitet.", this.vorname, this.name);
        }

        public void Pausieren()
        {
            Console.WriteLine("Der Mitarbeiter macht eine Pause.");
        }
    }
}
