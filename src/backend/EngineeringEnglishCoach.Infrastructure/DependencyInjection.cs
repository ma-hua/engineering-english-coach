using EngineeringEnglishCoach.Domain.Interfaces;
using EngineeringEnglishCoach.Infrastructure.Data;
using EngineeringEnglishCoach.Infrastructure.Data.Repositories;
using EngineeringEnglishCoach.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EngineeringEnglishCoach.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // EF Core / SQLite
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite(configuration.GetConnectionString("DefaultConnection")
                ?? "Data Source=engineering-english-coach.db"));

        // Repositories
        services.AddScoped<IWordRepository, WordRepository>();
        services.AddScoped<IWordReviewRepository, WordReviewRepository>();
        services.AddScoped<IAIExampleRepository, AIExampleRepository>();
        services.AddScoped<IConversationRepository, ConversationRepository>();
        services.AddScoped<IPhraseRepository, PhraseRepository>();
        services.AddScoped<IWrongWordRepository, WrongWordRepository>();

        services.AddSingleton<IAIService, OpenAICompatibleAIService>();

        return services;
    }
}
