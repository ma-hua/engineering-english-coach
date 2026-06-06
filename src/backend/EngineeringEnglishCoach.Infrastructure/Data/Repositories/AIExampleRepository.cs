using EngineeringEnglishCoach.Domain.Entities;
using EngineeringEnglishCoach.Domain.Enums;
using EngineeringEnglishCoach.Domain.Interfaces;
using EngineeringEnglishCoach.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EngineeringEnglishCoach.Infrastructure.Data.Repositories;

public sealed class AIExampleRepository : IAIExampleRepository
{
    private readonly AppDbContext _context;

    public AIExampleRepository(AppDbContext context) => _context = context;

    public async Task<IReadOnlyList<AIExample>> GetByWordIdAsync(int wordId, CancellationToken cancellationToken = default)
        => await _context.AIExamples
            .Where(e => e.WordId == wordId)
            .OrderBy(e => e.Context)
            .ToListAsync(cancellationToken);

    public async Task<AIExample?> GetByWordIdAndContextAsync(int wordId, AIExampleContext context, CancellationToken cancellationToken = default)
        => await _context.AIExamples
            .Where(e => e.WordId == wordId && e.Context == context && e.IsActive)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<AIExample?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => await _context.AIExamples.FindAsync(new object[] { id }, cancellationToken);

    public async Task AddAsync(AIExample example, CancellationToken cancellationToken = default)
    {
        _context.AIExamples.Add(example);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task AddRangeAsync(IEnumerable<AIExample> examples, CancellationToken cancellationToken = default)
    {
        _context.AIExamples.AddRange(examples);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeactivateByWordIdAsync(int wordId, CancellationToken cancellationToken = default)
    {
        var examples = await _context.AIExamples
            .Where(e => e.WordId == wordId && e.IsActive)
            .ToListAsync(cancellationToken);

        foreach (var example in examples)
            example.Deactivate();

        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var example = await _context.AIExamples.FindAsync(new object[] { id }, cancellationToken);
        if (example is not null)
        {
            _context.AIExamples.Remove(example);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
