using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Ahorcado.Domain.ValueObjects
{
    public class Phrase
    {
        [BsonId]
        public ObjectId Id { get; set; }
        [BsonElement("text")]
        public string Text { get; set; }
        [BsonElement("category")]
        public string Category { get; set; }
        [BsonElement("difficulty")]
        public int Difficulty { get; set; }
    }
}
