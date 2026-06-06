using EngineeringEnglishCoach.Domain.Entities;

namespace EngineeringEnglishCoach.Domain.Interfaces;

public interface IWrongWordRepository
{
    Task<IReadOnlyList<WrongWordEntry>> GetUnresolvedAsync(CancellationToken cancellationToken = default);
    Task<WrongWordEntry?> GetByWordIdAsync(int wordId, CancellationToken cancellationToken = default);
    Task<WrongWordEntry> AddAsync(WrongWordEntry entry, CancellationToken cancellationToken = default);
    Task UpdateAsync(WrongWordEntry entry, CancellationToken cancellationToken = default);
    Task<int> GetCountAsync(CancellationToken cancellationToken = default);
}
