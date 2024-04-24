using JsonDateien2.Dto;
using System.Text.Json;

namespace JsonDateien2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            UselessFact uselessFact = new UselessFact();
            uselessFact.Text = "In Badehose Rasen mähen ist teilweise in den USA verboten.";

            Console.WriteLine(uselessFact.Text);

            DeserializeUselessFact();


        }

        static void DeserializeUselessFact()
        {
            string filename = @"..\..\..\resources\uselessfact.json";

            string jsonString = File.ReadAllText(filename);

            JsonSerializerOptions options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true,
            };

            // Hier fehlte noch die zusätzliche Parameterübergabe der Optionen
            // Die hatten wir zwar in Zeile 20 angelegt, aber nicht benutzt
            UselessFactDto? data = JsonSerializer.Deserialize<UselessFactDto>(jsonString, options);

            UselessFact fact = Helper.MapperHelper.Map(data);

            Console.WriteLine(fact.Text);

        }
    }
}
