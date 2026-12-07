using Microsoft.AspNetCore.Mvc;
using Game.Api.Services;
using Game.Api.Models;

namespace Game.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GameController : ControllerBase
{
    private readonly GameService _gameService;

    public GameController(GameService gameService)
    {
        _gameService = gameService;
    }

    [HttpGet("status")]
    public IActionResult Status()
    {
        return Ok(new { message = "API werkt" });
    }

    [HttpGet("info")]
    public IActionResult Info()
    {
        return Ok(new { message = _gameService.GetInfo() });
    }

    [HttpPost]
    public async Task<ActionResult<GameResponse>> Start(StartGameRequest request)
    {
        var response = await _gameService.StartAsync(request);
        return Ok(response);
    }
}