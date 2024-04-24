using ApiEinbinden.Dto;
using System.Text.Json;

namespace ApiEinbinden
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            UselessFact fact = ReadAndDeserializeApiResponse();

            Console.WriteLine(fact.Text);
        }

        public static UselessFact? ReadAndDeserializeApiResponse()
        {
            HttpClient client = new HttpClient();
            client.BaseAddress = new Uri("https://uselessfacts.jsph.pl");

            var response = client.GetAsync("/api/v2/facts/random?language=de").Result;

            var content = response.Content.ReadAsStringAsync().Result;

            JsonSerializerOptions options = new JsonSerializerOptions();
            options.PropertyNameCaseInsensitive = true;

            UselessFactDto? data = JsonSerializer.Deserialize<UselessFactDto>(content, options);

            UselessFact uselessFact = Helper.MapperHelper.Map(data);

            return uselessFact;
        }
    }
}
