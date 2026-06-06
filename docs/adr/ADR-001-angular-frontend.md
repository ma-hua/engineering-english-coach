# ADR-001: Angular 20+ for Frontend Framework

**Date:** 2026-06-03  
**Status:** Accepted  
**Deciders:** Architect, Product Owner

---

## Context

We need a frontend framework to build an interactive single-page application for the Engineering English Coach. The UI requires:
- Dynamic card-based review sessions
- Real-time AI conversation chat interface
- Filterable/searchable word list
- Material Design components for consistent UX
- Strong typing throughout

Candidates considered:
1. **Angular 20+** (standalone components)
2. React 18+ (with TypeScript)
3. Vue 3 (Composition API)
4. Blazor WebAssembly (.NET-native)

---

## Decision

**Use Angular 20+ with standalone components, Angular Material, RxJS, and Signals.**

---

## Rationale

| Criterion | Angular | React | Vue | Blazor |
|-----------|---------|-------|-----|--------|
| TypeScript-first | ✅ | ✅ | ✅ | ✅ |
| Built-in UI library | Angular Material ✅ | ❌ (external) | ❌ | MudBlazor (ok) |
| Opinionated structure | ✅ (good for teams) | ❌ | ❌ | ✅ |
| Feature-based org | ✅ (lazy loading) | ✅ | ✅ | ✅ |
| Reactive patterns | RxJS + Signals ✅ | Hooks | Composition API | ❌ |
| WASM bundle size | N/A | N/A | N/A | ❌ large |
| Learning curve for .NET devs | Medium | Medium | Low | Low |

Angular's opinionated structure, Angular Material integration, and first-class RxJS + Signals reactive model make it the best fit for this domain-specific application that benefits from consistent architecture.

Angular 20's standalone components eliminate NgModule boilerplate and align with the project's clean architecture philosophy.

---

## Consequences

**Positive:**
- Consistent project structure enforced by Angular CLI
- Angular Material provides complete, accessible UI components
- Signals provide fine-grained reactivity for review session state
- RxJS integrates naturally with HTTP and cross-component events
- Strong TypeScript guarantees catch integration issues at compile time

**Negative:**
- Higher initial bundle size than React/Vue
- Angular's change detection model requires understanding of zones / OnPush
- Breaking changes between major Angular versions require periodic migration

**Mitigations:**
- Lazy-load all features to minimise initial bundle
- Use `OnPush` change detection on all components
- Pin Angular version in `package.json` and upgrade deliberately

---

## Compliance

All Angular components in this project **must**:
- Be `standalone: true`
- Use `ChangeDetectionStrategy.OnPush`
- Use `inject()` for dependency injection (no constructor injection)
- Use `signal()` for local component state
- Use `toSignal()` when converting observables to template-readable values
