using EngineeringEnglishCoach.Domain.Entities;
using EngineeringEnglishCoach.Domain.Interfaces;
using EngineeringEnglishCoach.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EngineeringEnglishCoach.Infrastructure.Data.Repositories;

public sealed class WrongWordRepository : IWrongWordRepository
{
    private readonly AppDbContext _context;

    public WrongWordRepository(AppDbContext context) => _context = context;

    public async Task<IReadOnlyList<WrongWordEntry>> GetUnresolvedAsync(CancellationToken cancellationToken = default)
        => await _context.WrongWordEntries
            .Include(w => w.Word)
            .Where(w => !w.IsResolved)
            .OrderByDescending(w => w.FailureCount)
            .ToListAsync(cancellationToken);

    public async Task<WrongWordEntry?> GetByWordIdAsync(int wordId, CancellationToken cancellationToken = default)
        => await _context.WrongWordEntries
            .FirstOrDefaultAsync(w => w.WordId == wordId, cancellationToken);

    public async Task<WrongWordEntry> AddAsync(WrongWordEntry entry, CancellationToken cancellationToken = default)
    {
        _context.WrongWordEntries.Add(entry);
        await _context.SaveChangesAsync(cancellationToken);
        return entry;
    }

    public async Task UpdateAsync(WrongWordEntry entry, CancellationToken cancellationToken = default)
    {
        _context.WrongWordEntries.Update(entry);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<int> GetCountAsync(CancellationToken cancellationToken = default)
        => await _context.WrongWordEntries.CountAsync(w => !w.IsResolved, cancellationToken);
}
