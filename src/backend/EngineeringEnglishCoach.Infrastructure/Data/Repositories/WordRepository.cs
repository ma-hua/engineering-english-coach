using EngineeringEnglishCoach.Domain.Entities;
using EngineeringEnglishCoach.Domain.Enums;
using EngineeringEnglishCoach.Domain.Interfaces;
using EngineeringEnglishCoach.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EngineeringEnglishCoach.Infrastructure.Data.Repositories;

public sealed class WordRepository : IWordRepository
{
    private readonly AppDbContext _context;

    public WordRepository(AppDbContext context) => _context = context;

    public async Task<Word?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => await _context.Words
            .Include(w => w.Reviews)
            .Include(w => w.AIExamples)
            .Include(w => w.WrongWordEntries)
            .FirstOrDefaultAsync(w => w.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Word>> GetAllAsync(CancellationToken cancellationToken = default)
        => await _context.Words
            .Include(w => w.Reviews)
            .Include(w => w.AIExamples)
            .OrderBy(w => w.Term)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Word>> GetByCategoryAsync(WordCategory category, CancellationToken cancellationToken = default)
        => await _context.Words
            .Include(w => w.Reviews)
            .Include(w => w.AIExamples)
            .Where(w => w.Category == category)
            .OrderBy(w => w.Term)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Word>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default)
    {
        var lower = searchTerm.ToLower();
        return await _context.Words
            .Include(w => w.Reviews)
            .Include(w => w.AIExamples)
            .Where(w => w.Term.ToLower().Contains(lower) || w.Meaning.ToLower().Contains(lower))
            .OrderBy(w => w.Term)
            .ToListAsync(cancellationToken);
    }

    public async Task<Word> AddAsync(Word word, CancellationToken cancellationToken = default)
    {
        _context.Words.Add(word);
        await _context.SaveChangesAsync(cancellationToken);
        return word;
    }

    public async Task UpdateAsync(Word word, CancellationToken cancellationToken = default)
    {
        _context.Words.Update(word);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var word = await _context.Words.FindAsync(new object[] { id }, cancellationToken);
        if (word is not null)
        {
            _context.Words.Remove(word);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
        => await _context.Words.AnyAsync(w => w.Id == id, cancellationToken);

    public async Task AddRangeAsync(IEnumerable<Word> words, CancellationToken cancellationToken = default)
    {
        _context.Words.AddRange(words);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
