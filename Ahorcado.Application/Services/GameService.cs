using Ahorcado.Domain.Entities;
using Ahorcado.Domain.Ports;
using Ahorcado.Domain.ValueObjects;

namespace Ahorcado.Application.Services
{
    /// <summary>
    /// To coordinate Domain and Infra
    /// </summary>
    public class GameService
    {
        private readonly IGameRepository _gameRepository;
        private readonly IPhraseRepository _phraseRepository;

        public GameService(IGameRepository gameRepository, IPhraseRepository phraseRepository)
        {
            _gameRepository = gameRepository;
            _phraseRepository = phraseRepository;
        }

        public async Task<Game> PlayGameAsync(string userId, string userName, string attempt)
        {
            // Get the existing game
            var game = await _gameRepository.GetActiveGameByUserIdAsync(userId);

            if(game is not null)
            {
                if(attempt.Length == 1)
                {
                    // Check that the letter is not in the list of oks or fails

                    // Validate if the phrase contains this letter:
                    // Yes ->
                    //          discover it and add it to oks
                    //          check if the phrase is already complete
                    // No ->
                    //          add it to fails.
                    //          check if the game is over due to max fails has raised
                    var result = game.AttemptLetter(attempt.ToLowerInvariant()[0]);
                }
                else
                {
                    // Validate if the phrase contains this word:
                    // Yes ->
                    //          discover it and add it to oks
                    //          check if the phrase is already complete
                    // No ->
                    //          add it to fails.
                    //          check if the game is over due to max fails has raised
                    var result = game.AttemptPhrase(attempt.ToLowerInvariant());
                }
                return await _gameRepository.SaveAsync(game);
            }
            else
            {
                // Game not found. Start new game
                return await StarNewGameAsync(userId, userName);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="userId">Provided by Telegram</param>
        /// <param name="userName">Provided by Telegram</param>
        /// <returns></returns>
        public async Task<Game> StartGameAsync(string userId, string userName)
        {
            // Get the existing game
            var game = await _gameRepository.GetActiveGameByUserIdAsync(userId);
            if (game is null)
            {
                return await StarNewGameAsync(userId, userName);
            }

            return game;
        }

        private async Task<Game> StarNewGameAsync(string userId, string userName)
        {
            var phrase = await _phraseRepository.GetRandomAsync();

            var game = new Game
            {
                Id = Guid.NewGuid(),
                User = new User { Id = userId, Name = userName },
                Phrase = phrase,
                CreatedAt = DateTime.UtcNow
            };

            return await _gameRepository.SaveAsync(game);
        }

        /// <summary>
        /// This method is an example of how to work with TPL.
        /// Not useful, only for practices.
        /// </summary>
        /// <param name="searchCount"></param>
        /// <returns></returns>
        private async Task<Phrase> GetGameFromMultipleSearchings(int searchCount = 5)
        {
            var tasks = Enumerable.Range(0, searchCount)
                .Select(_ => _phraseRepository.GetRandomAsync());

            var results = await Task.WhenAll(tasks);

            return results.Where(p => p?.Text != null).MaxBy(p => p.Text.Length);
        }
    }
}