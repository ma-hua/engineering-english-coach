using EngineeringEnglishCoach.Domain.Entities;
using EngineeringEnglishCoach.Domain.Enums;

namespace EngineeringEnglishCoach.Domain.Interfaces;

public interface IWordRepository
{
    Task<Word?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Word>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Word>> GetByCategoryAsync(WordCategory category, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Word>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default);
    Task<Word> AddAsync(Word word, CancellationToken cancellationToken = default);
    Task UpdateAsync(Word word, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);
    Task AddRangeAsync(IEnumerable<Word> words, CancellationToken cancellationToken = default);
}
