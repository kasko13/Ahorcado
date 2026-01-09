using Ahorcado.Domain.Entities;

namespace Ahorcado.Domain.Ports
{
    public interface IGameRepository
    {
        Task<Game> SaveAsync(Game game);
        Task<Game> GetActiveGameByUserIdAsync(string userId);
    }
}
