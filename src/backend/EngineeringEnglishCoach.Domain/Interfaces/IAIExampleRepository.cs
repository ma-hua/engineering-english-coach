using EngineeringEnglishCoach.Domain.Entities;
using EngineeringEnglishCoach.Domain.Enums;

namespace EngineeringEnglishCoach.Domain.Interfaces;

public interface IAIExampleRepository
{
    Task<IReadOnlyList<AIExample>> GetByWordIdAsync(int wordId, CancellationToken cancellationToken = default);
    Task<AIExample?> GetByWordIdAndContextAsync(int wordId, AIExampleContext context, CancellationToken cancellationToken = default);
    Task<AIExample?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task AddAsync(AIExample example, CancellationToken cancellationToken = default);
    Task AddRangeAsync(IEnumerable<AIExample> examples, CancellationToken cancellationToken = default);
    Task DeactivateByWordIdAsync(int wordId, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
