// In Java hieß das Import
using System;

// Namensraum. Abgrenzung zu anderen Namensräumen möglich
namespace Grundlagen
{
    public class Program
    {
        // Attribute (Felder) sollten immer private sein
        private static int state;
        private static string user = "admin"; // Mit Initialisierung

        // Eigenschaften / Accessoren

        public static int State
        {
            get
            {
                return state;
            }
            set
            {
                if (state != value)
                {
                    state = value;
                }
                
            }
        }

        // Eigenschaft ohne Attribut
        public static int DaysWithoutAccident { get; set; }


        // Statische Methode. Aufruf über die Klasse
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            //Zugriff auf Attribut
            Console.WriteLine("Hello, " + user);

            //Zugriff auf Eigenschaft
            Console.WriteLine("Actual: " + State);

            Console.WriteLine("Wie lautet der neue Zustand (Zahl)?");
            State = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("New: " + State);
        }
    }
}
