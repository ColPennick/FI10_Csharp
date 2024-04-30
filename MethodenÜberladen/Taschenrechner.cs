using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MethodenÜberladen
{
    internal class Taschenrechner
    {
        private int a;
        private int b;

        public int A { get { return a; } set { a = value; } }
        public int B { get { return b; } set { b = value; } }

        public int Add(int num1, int num2)
        {
            int sum = num1 + num2;
            return sum; 
        }

        public int Add()
        {
            int sum = a + b;
            return sum;
        }

        public double Add(double num1, int num2)
        {
            // Ergibt in diesem Kontext nicht wirklich Sinn
            // Soll ein Beispiel sein
            double sum = num1 + num2;
            return sum;
        }

        // Hier wird eine Methode überschrieben (NICHT überladen)
        public override string ToString()
        {
            return "Ich bin ein Taschenrechner";
        }

    }
}
