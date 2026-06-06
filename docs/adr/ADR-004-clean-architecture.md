# ADR-004: Clean Architecture with MediatR CQRS

**Date:** 2026-06-03  
**Status:** Accepted  
**Deciders:** Architect

---

## Context

We need a backend architecture that:
- Keeps business logic independent of frameworks (testable, replaceable)
- Scales cleanly as features are added (no spaghetti controller logic)
- Separates read (query) and write (command) operations cleanly
- Supports cross-cutting concerns (validation, logging) without duplicating code
- Allows the domain model to evolve without breaking the API layer

Alternatives considered:
1. **Clean Architecture + MediatR** (onion/hexagonal style)
2. Traditional N-Tier (Controller → Service → Repository)
3. Vertical Slice Architecture (feature folders end-to-end)
4. Minimal APIs with service classes

---

## Decision

**Use Clean Architecture with 4 layers (Domain, Application, Infrastructure, API) and MediatR for lightweight CQRS.**

---

## Layer Responsibilities

### Domain Layer (`EngineeringEnglishCoach.Domain`)
- Entities with behaviour (not anemic models)
- Enums
- Interfaces: `IWordRepository`, `IAIService`, `ISpacedRepetitionAlgorithm`
- Value objects: `ReviewSchedule`
- **Zero external dependencies** — no NuGet packages, no EF Core, no ASP.NET

### Application Layer (`EngineeringEnglishCoach.Application`)
- MediatR `IRequest<T>` commands and queries, one per use case
- MediatR `IRequestHandler<TRequest, TResponse>` handlers
- DTOs (Data Transfer Objects) for requests and responses
- FluentValidation validators
- MediatR pipeline behaviors: `ValidationBehavior`, `LoggingBehavior`
- `SM2Algorithm` implementing `ISpacedRepetitionAlgorithm`
- `AutoMapper` profile for entity → DTO mapping
- **Dependencies:** Domain layer, MediatR, FluentValidation, AutoMapper

### Infrastructure Layer (`EngineeringEnglishCoach.Infrastructure`)
- EF Core `AppDbContext` with fluent entity configurations
- Repository implementations (EF Core)
- `OpenAICompatibleAIService` implementing `IAIService`, plus a test-only fake in the test project
- Database seeder
- EF Core migrations
- **Dependencies:** Domain, Application, EF Core, OpenAI SDK

### API Layer (`EngineeringEnglishCoach.Api`)
- ASP.NET Core controllers — thin, no business logic
- Controllers call `IMediator.Send(command/query)` only
- `GlobalExceptionMiddleware` for consistent error responses
- `Program.cs` — DI wiring via `AddApplicationServices()`, `AddInfrastructureServices()`
- Swagger/OpenAPI
- **Dependencies:** Application layer, MediatR

---

## CQRS Pattern

This is **lightweight CQRS** — not event sourcing, not separate read/write databases.

```
Commands (write): CreateWordCommand, UpdateWordCommand, SubmitReviewCommand, etc.
Queries (read):   GetWordsQuery, GetTodaysWordsQuery, GetWordByIdQuery, etc.
```

Each command/query has exactly one handler. Handlers use repositories for data access.

---

## MediatR Pipeline Behaviors

Behaviors run before/after every handler:

```
Request → ValidationBehavior → LoggingBehavior → Handler → Response
```

- **ValidationBehavior**: Runs FluentValidation validators. Throws `ValidationException` if invalid.
- **LoggingBehavior**: Logs request name, execution time, and any exceptions.

---

## Rationale

| Concern | Why Clean Architecture wins |
|---------|----------------------------|
| Testability | Handlers can be unit tested with mocked repositories — no HTTP, no EF Core required |
| Replaceability | SQLite → PostgreSQL: only Infrastructure changes. OpenAI → Anthropic: only Infrastructure changes |
| Feature scaling | Each new feature is a new folder with a new command/query/handler — no cross-feature contamination |
| Cross-cutting concerns | Validation and logging applied once in pipeline behaviors — no duplication |
| Domain integrity | Entities have behaviour, not just properties — business rules are in the domain |

---

## Consequences

**Positive:**
- Unit tests for handlers require only mocked interfaces — fast, no I/O
- Adding a new feature follows a clear, predictable pattern
- Pipeline behaviors apply consistently to all operations
- The API layer is thin and easy to change (e.g., minimal APIs later)

**Negative:**
- More files than a simple N-Tier application (accepted overhead for long-term maintainability)
- Learning curve if unfamiliar with MediatR pattern
- AutoMapper adds a small performance overhead on mapping

**Mitigations:**
- Project templates and conventions documented in this ADR
- MediatR overhead is negligible at this scale
- AutoMapper profiles are tested in unit tests

---

## File Naming Conventions

```
Commands:  {UseCase}Command.cs        e.g., CreateWordCommand.cs
Queries:   {UseCase}Query.cs          e.g., GetTodaysWordsQuery.cs
Handlers:  {UseCase}CommandHandler.cs / {UseCase}QueryHandler.cs
DTOs:      {Entity}Dto.cs             e.g., WordDto.cs
Requests:  Create{Entity}Request.cs   e.g., CreateWordRequest.cs
Validators: {Command}Validator.cs     e.g., CreateWordCommandValidator.cs
```

All organized under `Features/{FeatureName}/Commands/` or `Features/{FeatureName}/Queries/`.
