# ADR-002: SQLite for Local Data Storage

**Date:** 2026-06-03  
**Status:** Accepted  
**Deciders:** Architect, Product Owner

---

## Context

The Engineering English Coach is a **single-user local application** in Phase 1–4. We need a data store for:
- Vocabulary words (hundreds to low thousands)
- Review history per word (daily records)
- AI-generated examples (4 per word)
- Conversation history (possibly hundreds of messages)
- Workplace phrases (dozens to hundreds)

The data store must:
- Require zero configuration to start
- Work without a running database server
- Be compatible with Entity Framework Core
- Be replaceable in future if needed

Candidates considered:
1. **SQLite** — file-based, zero configuration
2. SQL Server LocalDB — Windows-only, requires installation
3. PostgreSQL — powerful, but requires a server
4. In-memory — no persistence across restarts

---

## Decision

**Use SQLite via `Microsoft.EntityFrameworkCore.Sqlite`.**

---

## Rationale

SQLite is the correct choice for a local single-user application:

- **Zero configuration:** The database file is created automatically on first run
- **No server process:** No background process to manage or port to configure
- **EF Core support:** Full EF Core migration support via `Microsoft.EntityFrameworkCore.Sqlite`
- **Cross-platform:** Works identically on Windows, macOS, and Linux
- **Performance:** More than sufficient for thousands of words and thousands of reviews
- **Replaceable:** EF Core's provider model allows migration to PostgreSQL by changing one NuGet package and one connection string — no business logic changes required

---

## Consequences

**Positive:**
- `dotnet run` just works — no prerequisite database setup
- Database file is easily backed up (single `.db` file)
- SQLite is gitignored — each developer gets a clean local database
- Migration to PostgreSQL in Phase 5 (multi-user) is straightforward

**Negative:**
- SQLite does not support all SQL features (e.g., limited `ALTER TABLE`)
- Concurrent write access from multiple processes is not safe
- No full-text search index (use LIKE queries or EF Core Contains())

**Mitigations:**
- All DB access is through EF Core — migration to PostgreSQL requires only a provider swap
- EF Core migrations handle schema changes within SQLite's constraints
- The `.db` file path is configurable in `appsettings.json`

---

## Database File Location

```json
// appsettings.json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=engineering-english-coach.db"
  }
}
```

The file is created in the API project's working directory. In production/deployment, configure an absolute path.

---

## Future Migration Path

To switch to PostgreSQL:
1. Replace `Microsoft.EntityFrameworkCore.Sqlite` with `Npgsql.EntityFrameworkCore.PostgreSQL`
2. Update `UseSqlite(...)` → `UseNpgsql(...)` in `DependencyInjection.cs`
3. Update connection string in `appsettings.json`
4. Generate new migrations: `dotnet ef migrations add InitialPostgres`
5. Run `dotnet ef database update`

No changes to Domain, Application, or API layers required.
