using Ahorcado.Domain.Entities;
using Ahorcado.Domain.Entities.Enums;
using Ahorcado.Domain.Ports;
using Ahorcado.Domain.ValueObjects;
using MongoDB.Driver;

namespace Ahorcado.Infra.Repositories
{
    public class GameRepository : IGameRepository
    {
        private readonly IMongoCollection<Game> _games;

        public GameRepository(IMongoDatabase database)
        {
            _games = database.GetCollection<Game>("games");
        }

        public async Task<Game> GetActiveGameByUserIdAsync(string userId)
        {
            var filter = Builders<Game>.Filter.And(
                Builders<Game>.Filter.Eq(g => g.User.Id, userId),
                Builders<Game>.Filter.Eq(g => g.Status, GameStatus.Active)
                );
            var cursor = await _games.FindAsync(filter);

            if (cursor is null)
            {
                return null;
            }

            return await cursor.FirstOrDefaultAsync();
        }

        public async Task<Game> SaveAsync(Game game)
        {
            var filter = Builders<Game>.Filter.Eq(g => g.Id, game.Id);
            var options = new ReplaceOptions { IsUpsert = true };

            await _games.ReplaceOneAsync(filter, game, options);
            return game;
        }
    }
}
