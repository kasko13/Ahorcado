using Ahorcado.API.DTOs;
using Ahorcado.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ahorcado.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AhorcadoController : ControllerBase
    {
        private readonly GameService _gameService;
        private readonly ILogger<AhorcadoController> _logger;

        public AhorcadoController(
            GameService gameService,
            ILogger<AhorcadoController> logger
            )
        {
            _gameService = gameService;
            _logger = logger;
        }
        [HttpGet("test")]
        public IActionResult Test()
        {
            return Ok("API funcionando");
        }

        [HttpPost("start")]
        [ProducesResponseType(typeof(GameResponse), 200)]
        public async Task<ActionResult<GameResponse>> StartGame([FromBody] StartGameRequest request)
        {
            var game = await _gameService.StartGameAsync(request.UserId, request.UserName);

            var response = new GameResponse
            {
                GameId = game.Id,
                UserId = game.User.Id,
                UserName = game.User.Name,
                MaskedPhrase = MaskPhrase(game.Phrase.Text, game.Oks),
                Category = game.Phrase.Category,
                Difficulty = game.Phrase.Difficulty,
                Fails = game.Fails,
                AttemptsLeft = 6 - game.Fails.Count,
                Status = game.Status.ToString()
            };

            return Ok(response);
        }

        [HttpPost("play")]
        [ProducesResponseType(typeof(GameResponse), 200)]
        public async Task<ActionResult<GameResponse>> PlayGame([FromBody] PlayGameRequest request)
        {
            var game = await _gameService.PlayGameAsync(request.UserId, request.UserName, request.Attempt);

            var response = new GameResponse
            {
                GameId = game.Id,
                UserId = game.User.Id,
                UserName = game.User.Name,
                MaskedPhrase = MaskPhrase(game.Phrase.Text, game.Oks),
                Category = game.Phrase.Category,
                Difficulty = game.Phrase.Difficulty,
                Fails = game.Fails,
                AttemptsLeft = 6 - game.Fails.Count,
                Status = game.Status.ToString()
            };

            return Ok(response);
        }

        /// <summary>
        /// This method returns the hidden phrase, masked with * for those chars pending to discover
        /// </summary>
        /// <param name="text">Hidden phrase</param>
        /// <param name="oks">List of valid characters</param>
        /// <returns></returns>
        private string MaskPhrase(string text, List<char> oks)
        {
            oks ??= [];

            var result = string.Concat(
                text.Select(c => char.IsLetter(c) && !oks.Contains(char.ToLower(c)) ? '*' : c));

            return result;
        }
    }
}
