using EngineeringEnglishCoach.Domain.Entities;
using EngineeringEnglishCoach.Domain.Enums;
using EngineeringEnglishCoach.Domain.Interfaces;
using EngineeringEnglishCoach.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EngineeringEnglishCoach.Infrastructure.Data.Repositories;

public sealed class PhraseRepository : IPhraseRepository
{
    private readonly AppDbContext _context;

    public PhraseRepository(AppDbContext context) => _context = context;

    public async Task<Phrase?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => await _context.Phrases.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Phrase>> GetAllAsync(CancellationToken cancellationToken = default)
        => await _context.Phrases.OrderBy(p => p.Text).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Phrase>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default)
    {
        var lower = searchTerm.ToLower();
        return await _context.Phrases
            .Where(p => p.Text.ToLower().Contains(lower) || p.Meaning.ToLower().Contains(lower))
            .OrderBy(p => p.Text)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Phrase>> GetByCategoryAsync(WordCategory category, CancellationToken cancellationToken = default)
        => await _context.Phrases
            .Where(p => p.Category == category)
            .OrderBy(p => p.Text)
            .ToListAsync(cancellationToken);

    public async Task<Phrase> AddAsync(Phrase phrase, CancellationToken cancellationToken = default)
    {
        _context.Phrases.Add(phrase);
        await _context.SaveChangesAsync(cancellationToken);
        return phrase;
    }

    public async Task AddRangeAsync(IEnumerable<Phrase> phrases, CancellationToken cancellationToken = default)
    {
        _context.Phrases.AddRange(phrases);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
