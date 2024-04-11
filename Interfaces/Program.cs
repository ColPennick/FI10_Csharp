namespace Interfaces
{
    internal class Program
    {
        static void Main(string[] args)
        {
            InterfaceTest test = new InterfaceTest(9);
            test.Prop = 10;
            test.Show();


            // alternative Schreibweise für die Zeilen 7 und 8
            InterfaceTest test2 = new InterfaceTest(9) 
            {
                Prop = 10,
            };


        }
    }
}
