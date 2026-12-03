using System.ComponentModel.DataAnnotations;
using System.Net.Http.Json;
var menuOpen = true;

while (menuOpen)
{
    Console.WriteLine("=== Blackjack ===");
    Console.WriteLine("1. Nieuw spel");
    Console.WriteLine("2. Afsluiten");
    Console.Write("Maak een keuze: ");

    var keuze = Console.ReadLine();

    if (keuze == "1")
    {
        Console.Write("Hoe heet je? ");
        var naam = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(naam))
        {
            Console.WriteLine("Je hebt geen naam ingevuld.");
        }
        else
        {
            Console.WriteLine($"Welkom bij Blackjack, {naam}!");
        }
    }
    else if (keuze == "2")
    {
        Console.WriteLine("Tot ziens!");
        menuOpen = false;
    }
    else
    {
        Console.WriteLine("Dat is geen geldige keuze.");
    }
}
using var client = new HttpClient
{
    BaseAddress = new Uri("http://localhost:5000/")
};

var status = await client.GetFromJsonAsync<StatusDto>("api/game/status");
Console.WriteLine(status?.Message);

public record StatusDto(string Message);