using Ahorcado.Domain.Ports;
using Ahorcado.Domain.ValueObjects;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Ahorcado.Infra.Repositories
{
    public class PhraseRepository : IPhraseRepository
    {
        private readonly IMongoCollection<Phrase> _phrases;

        public PhraseRepository(IMongoDatabase database)
        {
            _phrases = database.GetCollection<Phrase>("phrases");
        }

        public async Task<Phrase> GetRandomAsync()
        {
            var pipeline = new[]
            {
                new BsonDocument("$sample", new BsonDocument("size", 1))
            };

            var result = await _phrases.Aggregate<Phrase>(pipeline).FirstOrDefaultAsync();
            return result;
        }
    }
}
