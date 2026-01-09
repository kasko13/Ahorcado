using Ahorcado.Domain.Entities.Enums;
using Ahorcado.Domain.ValueObjects;
using System.Diagnostics.Metrics;

namespace Ahorcado.Domain.Entities
{
    public class Game
    {
        private const int MaxNumberOfFails = 6;
        public Guid Id { get; set; }
        public Phrase Phrase { get; set; }
        public User User { get; set; }
        public List<char> Fails { get; set; } = new List<char>();
        public List<char> Oks { get; set; } = new List<char>();
        public DateTime CreatedAt { get; set; }
        public GameStatus Status { get; set; } = GameStatus.Active;

        /// <summary>
        /// Check the letter within the phrase
        /// </summary>
        /// <param name="v"></param>
        /// <exception cref="Exception"></exception>
        public bool AttemptLetter(char v)
        {
            if(Fails.Contains(v) || Oks.Contains(v))
            {
                //It already has been used
                return false;
            }

            if (Phrase.Text.ToLowerInvariant().Contains(v))
            {
                Oks.Add(v);

                var tempSolution = 0;
                //Check for Won status
                foreach (var letter in Oks)
                {
                    tempSolution += Phrase.Text.ToLowerInvariant().Count(c => c.Equals(letter));
                }
                tempSolution += Phrase.Text.Count(c => c.Equals(' '));

                if (tempSolution == Phrase.Text.Length) Status = GameStatus.Won;
            }
            else
            {
                Fails.Add(v);

                if(Fails.Count >= MaxNumberOfFails)
                {
                    Status = GameStatus.Lost;
                }
            }

            return true;
        }
        /// <summary>
        /// Check the attempt as a final solution sent by the user
        /// </summary>
        /// <param name="attempt"></param>
        public bool AttemptPhrase(string attempt)
        {
            if(Phrase.Text.ToLowerInvariant().Equals(attempt, StringComparison.CurrentCultureIgnoreCase))
            {
                Status = GameStatus.Won;
                return true;
            }

            return false;
        }
    }
}
