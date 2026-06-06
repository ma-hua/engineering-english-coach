# Architecture — Engineering English Coach

## Overview

The Engineering English Coach follows **Clean Architecture** principles with a clear layered separation. The system is designed for a single local user, running the backend and frontend on the same machine during development. The AI integration is fully abstracted to allow provider changes without touching business logic.

---

## 1. C4 Context Diagram

```mermaid
C4Context
    title System Context — Engineering English Coach

    Person(user, "Software Professional", "Software Engineer, Scrum Master, QA, DevOps Engineer, or Technical Lead")

    System(app, "Engineering English Coach", "Web application for improving workplace English through vocabulary review, spaced repetition, and AI-powered meeting simulation")

    System_Ext(ai_provider, "OpenAI-compatible AI provider", "Default runtime provider is qwen; provider can be swapped without changing business logic")

    Rel(user, app, "Uses", "HTTP / Browser")
    Rel(app, ai_provider, "Calls for AI generation", "HTTPS / REST")

    UpdateLayoutConfig($c4ShapeInRow="3", $c4BoundaryInRow="1")
```

---

## 2. C4 Container Diagram

```mermaid
C4Container
    title Container Diagram — Engineering English Coach

    Person(user, "Software Professional")

    Container_Boundary(fe, "Frontend") {
        Container(angular, "Angular SPA", "Angular 20+, Angular Material, RxJS, Signals", "Single-page application served at localhost:4200. Feature-based standalone components.")
    }

    Container_Boundary(be, "Backend") {
        Container(api, "ASP.NET Core API", "ASP.NET Core 8, MediatR, EF Core", "RESTful Web API at localhost:5001. Clean Architecture layers.")
        ContainerDb(sqlite, "SQLite Database", "SQLite 3", "Local file-based database. Stores words, reviews, AI examples, conversations, phrases.")
    }

    System_Ext(ai_provider, "OpenAI-compatible AI provider", "Default runtime provider is qwen")

    Rel(user, angular, "Uses browser", "HTTPS")
    Rel(angular, api, "Calls", "JSON/HTTPS REST")
    Rel(api, sqlite, "Reads/writes", "EF Core")
    Rel(api, ai_provider, "Generates AI content", "HTTPS REST")
```

---

## 3. C4 Component Diagram — Backend API

```mermaid
C4Component
    title Component Diagram — ASP.NET Core Backend

    Container_Boundary(api_layer, "API Layer (EngineeringEnglishCoach.Api)") {
        Component(words_ctrl, "WordsController", "ASP.NET Core Controller", "CRUD for vocabulary words")
        Component(review_ctrl, "ReviewController", "ASP.NET Core Controller", "Daily review session management")
        Component(ai_ctrl, "AIExamplesController", "ASP.NET Core Controller", "Generate and retrieve AI examples")
        Component(conv_ctrl, "ConversationController", "ASP.NET Core Controller", "Meeting simulation sessions")
        Component(phrase_ctrl, "PhrasesController", "ASP.NET Core Controller", "Workplace phrase library")
        Component(wrong_ctrl, "WrongWordsController", "ASP.NET Core Controller", "Wrong word notebook")
        Component(exc_mw, "GlobalExceptionMiddleware", "ASP.NET Core Middleware", "Consistent error responses")
    }

    Container_Boundary(app_layer, "Application Layer (EngineeringEnglishCoach.Application)") {
        Component(mediator, "MediatR", "CQRS Bus", "Routes commands and queries to handlers")
        Component(handlers, "Command/Query Handlers", "MediatR Handlers", "Business logic per feature")
        Component(validators, "FluentValidation Validators", "Validation", "Input validation per command")
        Component(behaviors, "Pipeline Behaviors", "MediatR Pipeline", "Validation, logging cross-cutting concerns")
        Component(sm2, "SM2Algorithm", "ISpacedRepetitionAlgorithm", "Spaced repetition scheduling")
    }

    Container_Boundary(domain_layer, "Domain Layer (EngineeringEnglishCoach.Domain)") {
        Component(entities, "Entities", "C# Classes", "Word, WordReview, AIExample, Conversation, Phrase, WrongWordEntry")
        Component(interfaces, "Interfaces", "C# Interfaces", "IWordRepository, IAIService, ISpacedRepetitionAlgorithm")
        Component(enums, "Enums", "C# Enums", "WordCategory, MeetingScenario, ReviewResult, ParticipantRole")
    }

    Container_Boundary(infra_layer, "Infrastructure Layer (EngineeringEnglishCoach.Infrastructure)") {
        Component(dbcontext, "AppDbContext", "EF Core DbContext", "EF Core context with fluent configurations")
        Component(repos, "Repositories", "Repository Pattern", "IWordRepository, IConversationRepository, etc.")
        Component(ai_svc, "OpenAICompatibleAIService", "IAIService", "Calls an OpenAI-compatible provider for generation; tracked default is qwen")
        Component(seeder, "SeedData", "EF Core Seeder", "Initial engineering vocabulary seed data")
    }

    Rel(words_ctrl, mediator, "Sends commands/queries")
    Rel(mediator, handlers, "Routes to")
    Rel(behaviors, validators, "Runs before handlers")
    Rel(handlers, repos, "Uses repositories")
    Rel(handlers, sm2, "Schedules reviews")
    Rel(handlers, ai_svc, "Calls AI service")
    Rel(repos, dbcontext, "Uses EF Core")
    Rel(handlers, entities, "Creates/updates")
```

---

## 4. C4 Component Diagram — Angular Frontend

```mermaid
C4Component
    title Component Diagram — Angular Frontend

    Container_Boundary(app_shell, "App Shell") {
        Component(app_comp, "AppComponent", "Angular Standalone", "Root component with sidenav navigation")
        Component(app_routes, "app.routes.ts", "Angular Router", "Lazy-loaded feature routes")
    }

    Container_Boundary(core, "Core") {
        Component(api_svc, "ApiService", "Angular Service", "Base HTTP wrapper with error handling")
        Component(error_int, "ErrorInterceptor", "HTTP Interceptor", "Global HTTP error handling")
        Component(loading_svc, "LoadingService", "Angular Service (Signal)", "Global loading state signal")
    }

    Container_Boundary(shared, "Shared") {
        Component(loading_comp, "LoadingComponent", "Standalone Component", "Loading spinner overlay")
        Component(confirm_dlg, "ConfirmDialogComponent", "Standalone Component", "Reusable confirm dialog")
        Component(diff_badge, "DifficultyBadgeComponent", "Standalone Component", "Word difficulty badge chip")
        Component(cat_chip, "CategoryChipComponent", "Standalone Component", "Category label chip")
    }

    Container_Boundary(features, "Features") {
        Component(vocab_feat, "VocabularyFeature", "Feature Module", "Word list, detail, create/edit, CSV import")
        Component(review_feat, "DailyReviewFeature", "Feature Module", "Review session card and summary")
        Component(ai_feat, "AIExamplesFeature", "Feature Module", "Context-based example generation")
        Component(conv_feat, "MeetingSimFeature", "Feature Module", "Role selector, chat, feedback panel")
        Component(phrase_feat, "PhraseLibraryFeature", "Feature Module", "Searchable engineering phrases")
        Component(wrong_feat, "WrongWordsFeature", "Feature Module", "Wrong word notebook and re-review")
        Component(dash_feat, "DashboardFeature", "Feature Module", "Stats, today's words, activity")
    }

    Rel(app_routes, vocab_feat, "Lazy loads")
    Rel(app_routes, review_feat, "Lazy loads")
    Rel(app_routes, ai_feat, "Lazy loads")
    Rel(app_routes, conv_feat, "Lazy loads")
    Rel(app_routes, phrase_feat, "Lazy loads")
    Rel(app_routes, wrong_feat, "Lazy loads")
    Rel(app_routes, dash_feat, "Lazy loads")
    Rel(vocab_feat, api_svc, "HTTP calls")
    Rel(review_feat, api_svc, "HTTP calls")
```

---

## 5. Layered Dependency Rule

```
API Layer
  └─ depends on → Application Layer
                    └─ depends on → Domain Layer
                                      (no external dependencies)

Infrastructure Layer
  └─ depends on → Domain Layer
  └─ depends on → Application Layer (for registering implementations)

Angular Frontend
  └─ depends on → API Layer (HTTP only)
```

The **Domain Layer has zero dependencies** on any framework or NuGet package — it is pure C#.

---

## 6. Key Interface Contracts

### IAIService
```csharp
public interface IAIService
{
    Task<IEnumerable<string>> GenerateExamplesAsync(
        string word,
        string meaning,
        IEnumerable<AIExampleContext> contexts,
        CancellationToken cancellationToken = default);

    Task<ConversationMessage> ContinueConversationAsync(
        ParticipantRole userRole,
        MeetingScenario scenario,
        IEnumerable<ConversationMessage> history,
        string userMessage,
        CancellationToken cancellationToken = default);
}
```

### ISpacedRepetitionAlgorithm
```csharp
public interface ISpacedRepetitionAlgorithm
{
    ReviewSchedule Calculate(
        ReviewResult result,
        int repetitions,
        double easinessFactor,
        int currentInterval);
}

public record ReviewSchedule(
    int NextInterval,        // days until next review
    double EasinessFactor,   // updated EF
    int Repetitions,         // updated repetition count
    DateTime NextReviewDate);
```

---

## 7. Data Flow — Daily Review

```mermaid
sequenceDiagram
    participant U as User (Browser)
    participant A as Angular
    participant API as ASP.NET Core API
    participant MR as MediatR
    participant H as GetTodaysWordsHandler
    participant R as WordRepository
    participant DB as SQLite

    U->>A: Opens Daily Review
    A->>API: GET /api/review/today
    API->>MR: Send(GetTodaysWordsQuery)
    MR->>H: Handle(query)
    H->>R: GetWordsDueForReviewAsync(today)
    R->>DB: SELECT WHERE NextReviewDate <= TODAY
    DB-->>R: Words
    R-->>H: Words
    H-->>MR: WordDto[]
    MR-->>API: WordDto[]
    API-->>A: 200 OK [WordDto[]]
    A-->>U: Review card rendered

    U->>A: Marks word as "Know"
    A->>API: POST /api/review/submit {wordId, result: "Know"}
    API->>MR: Send(SubmitReviewCommand)
    MR->>H: Handle(command)
    H->>H: SM2Algorithm.Calculate(Know, repetitions, EF, interval)
    H->>R: UpsertReviewAsync(wordId, reviewResult, schedule)
    R->>DB: INSERT/UPDATE WordReview
    DB-->>R: OK
    R-->>H: Updated review
    H-->>API: ReviewResultDto
    API-->>A: 200 OK
    A-->>U: Next card or session summary
```

---

## 8. Technology Decisions Summary

| Concern | Choice | Reason |
|---------|--------|--------|
| Backend framework | ASP.NET Core 8 | Mature, high-performance, cross-platform |
| ORM | Entity Framework Core 8 | Strongly-typed, migration support, LINQ |
| Database | SQLite | Zero-config, file-based, perfect for local single-user |
| CQRS bus | MediatR 12 | Lightweight, well-adopted, clean handler separation |
| Validation | FluentValidation | Expressive, testable, integrates with MediatR pipeline |
| Frontend | Angular 20+ | Typed, opinionated, excellent Material integration |
| UI library | Angular Material | Consistent with Google's Material Design 3 |
| Reactive state | Signals + RxJS | Signals for local state, RxJS for async HTTP streams |
| AI provider | OpenAI-compatible provider (default: qwen) | Provider remains replaceable without changing application logic |
| AI abstraction | IAIService | Allows mock, Azure OpenAI, Anthropic — zero code change |
| Spaced repetition | SM-2 | Battle-tested, simple to implement, well-understood |
| SR abstraction | ISpacedRepetitionAlgorithm | Allows FSRS or custom algorithm — zero code change |
| Unit tests | xUnit | Standard for .NET, clean assertion syntax |
| CI | GitHub Actions | Free for public repos, simple YAML configuration |
