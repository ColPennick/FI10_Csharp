namespace MethodenÜberladen
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            Taschenrechner tr = new Taschenrechner();

            Console.WriteLine( tr.Add(3, 7));

            Console.WriteLine(tr.Add());

            tr.A = 8;

            Console.WriteLine(tr.Add());

            tr.B = 9;

            Console.WriteLine(tr.Add());

            Console.WriteLine(tr.Add(2.5, 7));

            // Zwei Varianten, die das gleiche tun
            Console.WriteLine(tr);
            Console.WriteLine(tr.ToString());
        }
    }
}
