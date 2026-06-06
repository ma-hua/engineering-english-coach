using EngineeringEnglishCoach.Domain.Entities;
using EngineeringEnglishCoach.Domain.Enums;

namespace EngineeringEnglishCoach.Domain.Interfaces;

public interface IPhraseRepository
{
    Task<Phrase?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Phrase>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Phrase>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Phrase>> GetByCategoryAsync(WordCategory category, CancellationToken cancellationToken = default);
    Task<Phrase> AddAsync(Phrase phrase, CancellationToken cancellationToken = default);
    Task AddRangeAsync(IEnumerable<Phrase> phrases, CancellationToken cancellationToken = default);
}
