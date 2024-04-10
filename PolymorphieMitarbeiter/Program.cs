using VererbungMitarbeiter;

namespace PolymorphieMitarbeiter
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Boss boss = new Boss("Mustermann", "Max", 10000, true);

            Azubi azubi = new Azubi("Schmidt", "Kevin", 800, 8);

            Mitarbeiter mitarbeiter = new Mitarbeiter("Meyer", "Susi", 3200);

            boss.Fuehren();

            azubi.Lernen();

            boss.Arbeiten();
            azubi.Arbeiten();
            mitarbeiter.Arbeiten();

            List<Mitarbeiter> mitarbeiters = new List<Mitarbeiter>() { boss, azubi, mitarbeiter };

            foreach (Mitarbeiter person in mitarbeiters)
            {
                person.Arbeiten();
                if (person.GetType() == typeof(Boss))
                    ((Boss)person).Fuehren();

            }
        }
    }
}
