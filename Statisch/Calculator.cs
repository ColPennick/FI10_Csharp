using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Statisch
{
    internal class Calculator
    {
        private int a;
        private int b;

        private static int counter; // gibt mir die Anzahl von Calculator-Objekten

        public int A { get { return a; } set { a = value; } }
        public int B { get { return b; } set { b = value; } }

        public static int Counter { get { return counter; } set { counter = value; } }

        public Calculator(int num1, int num2)
        {
            A = num1;
            B = num2;

            // Neues Objekt wurde erzeugt, also zählen wir den Counter hoch
            counter++;
        }

        public int Add()
        {
            return a + b;
        }

        //Methode verwendet keine Attribute und kann daher static gesetzt werden
        public static int Sub(int num1, int num2)
        {
            return num1 - num2;
        }

    }
}
