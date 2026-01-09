namespace Ahorcado.API.DTOs
{
    public class PlayGameRequest
    {
        /// <summary>
        /// Attempt:
        /// If length = 1 -> check this letter
        /// If lenght > 1 -> validate solution
        /// </summary>
        public string Attempt { get; set; }
        public string UserId { get; set; }
        public string UserName { get; set; }
    }
}
