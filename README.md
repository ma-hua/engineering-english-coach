# Engineering English Coach

Engineering English Coach is a workplace-English learning app built for software professionals. It helps engineers, Scrum Masters, QA engineers, DevOps engineers, and technical leads practice the English they actually use in reviews, standups, planning sessions, retrospectives, and technical discussions.

It combines personal vocabulary management, spaced repetition, AI-generated usage examples, and role-based meeting simulation so every learning activity stays grounded in realistic engineering communication.

## Why This Project

Most English-learning apps are too general for engineering work. This project focuses on the language patterns that show up in real software teams:

- sprint planning, backlog grooming, retrospectives, and daily standups
- architecture reviews, delivery risks, dependencies, and technical trade-offs
- engineering vocabulary that is easier to remember when tied to realistic context
- speaking and writing practice that sounds professional instead of textbook-like

## Status

This repository is ready for open-source collaboration and local development. The current setup uses SQLite locally and a real OpenAI-compatible AI provider for runtime features. Production deployment guidance is intentionally light and documented as follow-up work rather than implied support.

## Highlights

- AI example generation for engineering-specific vocabulary contexts
- Meeting simulation with explicit user role, AI counterpart role, meeting activity, and communication difficulty
- Spaced repetition review flow powered by SM-2
- Phrase library and wrong-word notebook for targeted reinforcement
- Clean Architecture backend and Angular frontend with clear feature boundaries

## At A Glance

| Area | Included |
|---|---|
| Learning flows | Vocabulary, daily review, AI examples, meeting simulation, phrase library, wrong words |
| Runtime stack | ASP.NET Core 8, Angular 20, SQLite, OpenAI-compatible AI integration |
| Default AI provider | qwen |
| Local setup | Backend + frontend run locally with SQLite |
| Test coverage | .NET unit tests, integration tests, frontend tests |

## Core Features

| Feature | What it does |
|---|---|
| Vocabulary Management | Create, import, edit, search, and categorize engineering vocabulary |
| Daily Review | Review due words with the SM-2 spaced repetition algorithm |
| AI Example Sentences | Generate context-aware examples for Scrum, DevOps, Architecture, and Medical Software English |
| Meeting Simulation | Practice engineering conversations with explicit role, meeting activity, AI counterpart, and difficulty selection |
| Workplace Phrase Library | Search and study common engineering phrases with explanations and examples |
| Wrong Word Notebook | Re-review weak vocabulary collected from review sessions |
| Dashboard | See high-level learning stats and quick actions from the home screen |

## Screenshots

These screenshots show the current product surface and the main learning flows available in the repository.

### Dashboard

![Dashboard screenshot](docs/.imgs/dashboard.png)

### AI Example Sentences

![AI examples screenshot](docs/.imgs/ai-examples.png)

### Meeting Simulation

![Meeting simulations screenshot](docs/.imgs/meeting-simulations.png)

### AI Counterpart Selection

![AI counterpart screenshot](docs/.imgs/ai-counterpart.png)

## Supported Meeting Simulation Scope

The current implementation supports these core meeting activities:

- Daily Standup
- Sprint Planning
- Backlog Grooming
- Sprint Retrospective
- Dependency Discussion

Each simulation stores four explicit axes:

- user role
- AI counterpart role
- meeting activity
- communication difficulty profile

The simulation currently uses one AI counterpart at a time. Multi-speaker meeting simulation is not part of the current release scope.

## Tech Stack

- Backend: ASP.NET Core 8, Clean Architecture, MediatR, EF Core, SQLite
- Frontend: Angular 20, standalone components, Angular Material, Signals, RxJS
- AI abstraction: `IAIService` with an OpenAI-compatible runtime implementation and a test-only fake
- Review engine: `ISpacedRepetitionAlgorithm` with SM-2

See [docs/architecture.md](docs/architecture.md) for C4 diagrams and [docs/adr/](docs/adr/) for architecture decisions.

## Quick Start

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js 20+](https://nodejs.org/)
- [Angular CLI 20+](https://angular.dev/tools/cli) if you want to run `ng` directly

### Backend

```bash
cd src/backend
dotnet restore
dotnet ef database update --project EngineeringEnglishCoach.Infrastructure --startup-project EngineeringEnglishCoach.Api
dotnet run --project EngineeringEnglishCoach.Api
```

Default local endpoints:

- API: `http://localhost:5000`
- Swagger: `http://localhost:5000/swagger`
- Health: `http://localhost:5000/health`

### Frontend

```bash
cd src/frontend/engineering-english-coach
npm install
ng serve
```

Default local frontend URL: `http://localhost:4200`

### AI Configuration

Runtime AI features require a real OpenAI-compatible provider. The tracked default provider configuration uses qwen.

To use the default qwen provider locally, or to plug in another compatible provider:

1. Copy `src/backend/EngineeringEnglishCoach.Api/appsettings.Development.json.example` to a local development config.
2. Set either `AI:ApiKey` in your local config or the `AI_API_KEY` / `OPENAI_API_KEY` environment variable.
3. Start the backend and use the generated examples / meeting simulation features normally.

### Run Tests

```bash
# Backend unit + integration tests
dotnet test tests/EngineeringEnglishCoach.UnitTests/EngineeringEnglishCoach.UnitTests.csproj
dotnet test tests/EngineeringEnglishCoach.IntegrationTests/EngineeringEnglishCoach.IntegrationTests.csproj

# Frontend tests
cd src/frontend/engineering-english-coach
npm test -- --watch=false --browsers=ChromeHeadless
```

For a more detailed local setup guide, see [docs/SETUP.md](docs/SETUP.md).

## CI

GitHub Actions is configured in [.github/workflows/ci.yml](.github/workflows/ci.yml) and runs:

- backend build, unit tests, and integration tests
- frontend lint, build, and tests

## Project Structure

```text
src/
    backend/
        EngineeringEnglishCoach.Api/             ASP.NET Core API, controllers, middleware, realtime proxy
        EngineeringEnglishCoach.Application/     CQRS commands, queries, handlers, DTOs, behaviors
        EngineeringEnglishCoach.Domain/          Entities, enums, interfaces, business contracts
        EngineeringEnglishCoach.Infrastructure/  EF Core, seeding, repositories, AI services
    frontend/
        engineering-english-coach/
            src/app/features/
                dashboard/
                vocabulary/
                daily-review/
                ai-examples/
                meeting-sim/
                phrase-library/
                wrong-words/
tests/
    EngineeringEnglishCoach.UnitTests/
    EngineeringEnglishCoach.IntegrationTests/
docs/
    adr/
```

## Documentation

| File | Purpose |
|---|---|
| [docs/requirements.md](docs/requirements.md) | Product goals, user stories, acceptance criteria, domain model |
| [docs/plan.md](docs/plan.md) | Delivery phases and milestones |
| [docs/backlog.md](docs/backlog.md) | Product backlog and status tracking |
| [docs/architecture.md](docs/architecture.md) | C4 architecture diagrams and system structure |
| [docs/learning-plan.md](docs/learning-plan.md) | Vocabulary expansion plan |
| [docs/SETUP.md](docs/SETUP.md) | Detailed local setup and troubleshooting |
| [CONTRIBUTING.md](CONTRIBUTING.md) | Contribution workflow and quality bar |
| [SECURITY.md](SECURITY.md) | Vulnerability disclosure and secret-handling policy |

## Configuration Notes

- `proxy.conf.json` targets `http://localhost:5000` for local frontend development.
- The backend CORS policy currently allows `http://localhost:4200` for local Angular development.
- SQLite is the default local persistence layer. If you plan to deploy beyond local development, document and harden the configuration before doing so.

## Contributing

Contributions are welcome. Start with [CONTRIBUTING.md](CONTRIBUTING.md), then review the product docs and ADRs before opening a pull request.

## Security

If you discover a vulnerability or accidentally find exposed credentials in this repository or its history, follow the guidance in [SECURITY.md](SECURITY.md) instead of opening a public issue.

## License

Licensed under the MIT License. See [LICENSE](LICENSE).
