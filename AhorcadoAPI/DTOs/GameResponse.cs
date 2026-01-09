using System;
using System.Collections.Generic;

namespace Ahorcado.API.DTOs
{
    public class GameResponse
    {
        public Guid GameId { get; set; }
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string MaskedPhrase { get; set; }
        public string Category { get; set; }
        public int Difficulty { get; set; }
        public List<char> Fails { get; set; }
        public int AttemptsLeft { get; set; }
        public string Status { get; set; }
    }
}
