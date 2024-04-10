using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VererbungMitarbeiter
{
    public class Boss : Mitarbeiter
    {
        private bool firmenwagen;

        public Boss(string name, string vorname, double gehalt, bool firmenwagen) : base(name, vorname, gehalt)
        {
            this.firmenwagen = firmenwagen;
        }

        public void Fuehren()
        {
            Console.WriteLine("Der Boss führt das Unternehmen.");
        }
    }
}
