using System;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

class Program
{
    static async Task Main(string[] args)
    {
        Console.Write("Digite o nome do Pokemon: ");
        string nome = Console.ReadLine();

        string url = $"https://pokeapi.co/api/v2/pokemon/{nome}";

        HttpClient client = new HttpClient();

        try
        {
            var response = await client.GetStringAsync(url);

            JObject pokemon = JObject.Parse(response);

            int id = (int)pokemon["id"];
            string nomePokemon = (string)pokemon["name"];
            int altura = (int)pokemon["height"];
            int peso = (int)pokemon["weight"];

            Console.WriteLine("\nDados do Pokemon:");
            Console.WriteLine($"Id: {id}");
            Console.WriteLine($"Nome: {nomePokemon}");
            Console.WriteLine($"Altura: {altura}");
            Console.WriteLine($"Peso: {peso}");
        }
        catch
        {
            Console.WriteLine("Pokemon não encontrado.");
        }
    }
}
