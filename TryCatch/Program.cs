namespace TryCatch
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string filename = @"..\..\..\resourc\menu.jso";

            try
            {
                string jsonString = File.ReadAllText(filename);
            }
            catch (FileNotFoundException) {
                Console.WriteLine("Datei wurde nicht gefunden");
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine("Der angegebene Dateipfad ist ungültig");
            }
            catch (Exception ex) {
                Console.WriteLine("Es gab einen Fehler");
                //Console.WriteLine(ex.ToString());
            }
            finally
            {
                // Dieser Teil wird in jedem Fall ausgeführt
            }

            // Info, Programm ist nicht abgestürzt
            Console.WriteLine("Ende des Programms erreicht.");

            //
            // DoSomething();

        }

        private static void DoSomething()
        {
            throw new NotImplementedException();
        }
    }
}
