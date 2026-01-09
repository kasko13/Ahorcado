using Ahorcado.Domain.ValueObjects;

namespace Ahorcado.Domain.Ports
{
    public interface IPhraseRepository
    {
        Task<Phrase> GetRandomAsync();
    }
}
