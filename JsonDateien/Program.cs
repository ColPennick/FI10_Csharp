using System.Text.Json;

namespace JsonDateien
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            DeserializeMenu();
        }

        static void DeserializeMenu()
        {
            string filename = @"..\..\..\resources\menu.json";

            string jsonString = File.ReadAllText(filename);

            JsonSerializerOptions options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true,
            };

            // Hier fehlte noch die zusätzliche Parameterübergabe der Optionen
            // Die hatten wir zwar in Zeile 20 angelegt, aber nicht benutzt
            MenuData? data = JsonSerializer.Deserialize<MenuData>(jsonString, options);

            Console.WriteLine("Erfolgreich!");

        }
    }
}
