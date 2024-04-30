namespace Statisch
{
    internal class Program
    {

        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            Console.WriteLine(Calculator.Counter);

            Calculator calc = new Calculator(31, 17);
            Console.WriteLine(calc.Add());

            Console.WriteLine(Calculator.Sub(546541, 545));

            Console.WriteLine(Calculator.Counter);
            
            calc = new Calculator(31, 17);
            calc = new Calculator(54, 54);
            calc = new Calculator(4, 8);

            Console.WriteLine(Calculator.Counter);
        }
    }
}
