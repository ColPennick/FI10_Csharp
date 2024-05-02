using System.Diagnostics;
using System.Text;

namespace StringBuilderVsString
{
    internal class Program
    {
        public static void Main()
        {
            // "old school" mit strings

            string text1 = "Hallo ";
            string text2 = "Welt";


            // Eigentlich wird jedesmal ein neues String-Objekt erzeugt
            string zusammen = text1 + text2;

            string zusammen2 = String.Concat(text1, text2);
            Console.WriteLine(zusammen);

            // 
            StringBuilder builder = new StringBuilder();
            builder.Append(text1);
            builder.Append(text2);

            Console.WriteLine(builder.ToString());

            DurationTest();
        }

        public static void DurationTest()
        {
            Console.ReadLine();

            string result = "";
            Stopwatch sw = Stopwatch.StartNew();
            for (int i = 0; i < 100000; i++)
            {
                result += i.ToString();
            }
            sw.Stop();
            Console.WriteLine("Zeit für die Verketteung mit + Operator: " + sw.ElapsedMilliseconds + "ms");
            
            StringBuilder builder = new StringBuilder();
            sw.Restart();
            for (int i = 0; i < 100000 ; i++)
            {
                builder.Append(i.ToString());
            }
            sw.Stop();
            Console.WriteLine("Zeit für die Verketteung mit StringBuilder: " + sw.ElapsedMilliseconds + "ms");
        }
    }
}
