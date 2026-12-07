using Game.Api.Models;
namespace Game.Api.Services;

public class GameService
{
    public string GetInfo()
    {
        return "Blackjack: probeer zo dicht mogelijk bij 21 te komen.";
    }
    public Task<GameResponse> StartAsync(StartGameRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.PlayerName))
        {
            var foutantwoord = new GameResponse
            {
                Id = 0,
                CurrentLocation = "",
                Message = "Voer een spelernaam in."
            };

            return Task.FromResult(foutantwoord);
        }
        var spelantwoord = new GameResponse
        {
            Id = 1,
            CurrentLocation = "Blackjack tafel",
            Message = $"Welkom, {request.PlayerName}!"
        };

        return Task.FromResult(spelantwoord);
    }
}

