# Contributing to Engineering English Coach

Thanks for your interest in contributing.

## Before You Start

- Read [README.md](README.md) for project overview and quick start.
- Read [docs/architecture.md](docs/architecture.md) and [docs/adr/](docs/adr/) to understand design constraints.
- Use [docs/SETUP.md](docs/SETUP.md) for local environment setup and troubleshooting.

## Development Workflow

1. Fork the repository.
2. Create a feature branch from `develop`.
3. Make focused changes with tests.
4. Run required checks locally.
5. Open a pull request to `develop`.

Recommended branch naming:

- `feature/<short-description>`
- `fix/<short-description>`
- `docs/<short-description>`

## Local Validation Checklist

Run these before opening a PR:

```bash
dotnet test tests/EngineeringEnglishCoach.UnitTests/EngineeringEnglishCoach.UnitTests.csproj
dotnet test tests/EngineeringEnglishCoach.IntegrationTests/EngineeringEnglishCoach.IntegrationTests.csproj
```

```bash
cd src/frontend/engineering-english-coach
npm run lint
npm run build -- --configuration production
npm run test -- --watch=false --browsers=ChromeHeadless
```

If your change affects end-to-end behavior:

```bash
cd tests/e2e
npx playwright test
```

## Pull Request Guidelines

- Keep PRs small and focused.
- Explain what changed and why.
- Include screenshots for UI changes.
- Add or update tests for behavior changes.
- Update docs when contracts, setup, or behavior changes.

## Coding Guidelines

- Follow existing coding style and architecture boundaries.
- Keep Domain, Application, Infrastructure, and API responsibilities separated.
- Prefer explicit models and clear naming over implicit behavior.

## Security and Secrets

- Never commit real API keys or secrets.
- Use environment variables or local non-tracked config for credentials.
- If you discover leaked secrets, follow [SECURITY.md](SECURITY.md).

## Questions

Open a GitHub issue for clarification before implementing large changes.
