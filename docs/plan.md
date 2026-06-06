# Project Plan — Engineering English Coach

## Vision

A focused workplace English learning tool for software engineers. Context-first: every sentence, scenario, and simulation lives in the Scrum/Agile/DevOps/Cloud Native world.

---

## Phases Overview

| Phase | Name | Focus | Milestone |
|-------|------|-------|-----------|
| 1 | Vocabulary Management | Core word CRUD, CSV import, tagging | M1 — Words in database |
| 2 | Review Engine | SM-2 spaced repetition daily review | M2 — Learning loop running |
| 3 | AI Sentence Generation | OpenAI examples per context | M3 — AI words in context |
| 4 | AI Conversation | Meeting simulation, role-play, feedback | M4 — AI meeting coach |
| 5 | Advanced Analytics | Progress charts, retention graphs, export | M5 — Insights & export |

---

## Phase 1 — Vocabulary Management

**Goal:** Users can manage their personal engineering vocabulary list.

### Deliverables
- [x] Backend: `Word` entity, repository, CQRS handlers
- [x] Backend: CSV import endpoint
- [x] Backend: Tagging support
- [x] Backend: Seed data (30+ engineering words)
- [x] Frontend: Word list page (filterable, searchable)
- [x] Frontend: Create/Edit word form (Angular Material)
- [x] Frontend: CSV import dialog
- [x] Frontend: Delete with confirmation

### Acceptance
- All CRUD operations work end-to-end
- CSV import with 30 words succeeds in < 2 seconds
- Word list filters by Category and Difficulty
- All fields validated on both client and server

### Estimate
**2 weeks** (1 sprint)

### Milestone: M1
Tag: `v0.1.0`  
Words are stored in SQLite and rendered in the Angular UI.

---

## Phase 2 — Review Engine

**Goal:** Daily review with SM-2 spaced repetition and Wrong Word Notebook.

### Deliverables
- [x] SM-2 algorithm implementation (`ISpacedRepetitionAlgorithm`)
- [x] `WordReview` entity with EF, interval scheduling
- [x] Daily review API: today's words endpoint
- [x] Submit review result endpoint (updates SM-2 state)
- [x] Frontend: Daily review session (card-flip UX)
- [x] Frontend: Know / Unsure / Don't Know buttons
- [x] Frontend: Session summary screen
- [x] Wrong Word Notebook: auto-population on DontKnow result
- [x] Frontend: Wrong Word Notebook page with re-review button

### Acceptance
- SM-2 schedules reviewed words correctly (e.g., Know → next in 6 days, then EF-scaled)
- DontKnow result immediately adds word to Wrong Word Notebook
- Re-review session runs like a normal review but filters to wrong words only

### Estimate
**2 weeks** (1 sprint)

### Milestone: M2
Tag: `v0.2.0`  
The daily learning loop runs: review → score → schedule → repeat.

---

## Phase 3 — AI Sentence Generation

**Goal:** Each word gets AI-generated example sentences in 4 engineering contexts.

### Deliverables
- [x] `IAIService` interface and `OpenAIService` implementation
- [x] Deterministic test-only fake AI service for automated tests
- [x] `AIExample` entity stored per word per context
- [x] Generate examples command (MediatR)
- [x] Regenerate support (replaces existing examples)
- [x] Frontend: Example display in word detail
- [x] Frontend: Generate / Regenerate button with loading state
- [x] Frontend: Context tabs (Scrum, DevOps, Architecture, Medical)

### Acceptance
- Generating examples for 1 word in 4 contexts completes in < 10 seconds
- Examples are stored and do not regenerate unless explicitly requested
- Test-only fake AI service returns deterministic examples for automated testing

### Estimate
**2 weeks** (1 sprint)

### Milestone: M3
Tag: `v0.3.0`  
Every word can have AI-generated contextual examples.

---

## Phase 4 — AI Conversation / Meeting Simulation

**Goal:** Users can role-play engineering meetings with an AI partner that gives real-time feedback.

### Deliverables
- [x] `Conversation` + `ConversationMessage` entities
- [x] Conversation API (start, send message, end)
- [x] AI system prompt builder (role + scenario context)
- [x] AI feedback extraction (grammar, vocabulary, better wording)
- [x] Frontend: Role selector
- [x] Frontend: Scenario selector
- [x] Frontend: Chat interface (user/assistant bubbles)
- [x] Frontend: Feedback panel per user message
- [x] Frontend: Conversation history list

### Acceptance
- AI responds in < 5 seconds for typical messages
- Feedback panel correctly identifies grammar issues
- Conversation is saved and can be reviewed in history

### Estimate
**3 weeks** (1.5 sprints)

### Milestone: M4
Tag: `v0.4.0`  
Full AI meeting coach available for all scenarios and roles.

---

## Phase 5 — Advanced Analytics

**Goal:** Progress tracking, retention graphs, and data export.

### Deliverables
- [ ] Dashboard: retention rate per category
- [ ] Dashboard: review streak calendar
- [ ] Dashboard: words mastered / in-progress / not-started counts
- [ ] Export vocabulary and review history to CSV/JSON
- [ ] Export conversation history to PDF
- [ ] Configurable daily review word count limit
- [ ] Dark mode support

### Acceptance
- Retention graph correctly reflects SM-2 data
- CSV export contains all word fields and review history
- Dark mode applies consistently across all components

### Estimate
**3 weeks** (1.5 sprints)

### Milestone: M5
Tag: `v1.0.0`  
Production-ready release with full analytics and export.

---

## Timeline Summary

```
Sprint 1 (Weeks 1-2):   Phase 1 — Vocabulary Management          → v0.1.0
Sprint 2 (Weeks 3-4):   Phase 2 — Review Engine                  → v0.2.0
Sprint 3 (Weeks 5-6):   Phase 3 — AI Sentence Generation         → v0.3.0
Sprint 4-5 (Weeks 7-9): Phase 4 — AI Meeting Simulation          → v0.4.0
Sprint 6-7 (Weeks 10-12): Phase 5 — Advanced Analytics           → v1.0.0
```

---

## Risks & Mitigations

| Risk | Likelihood | Impact | Mitigation |
|------|-----------|--------|-----------|
| OpenAI API rate limits | Medium | Medium | Test fake in automated tests + caching + retry with exponential backoff |
| SM-2 scheduling bugs | Low | High | Comprehensive unit tests for all score/interval combinations |
| Angular version incompatibility | Low | Medium | Lock versions in `package.json`, CI enforces build |
| SQLite performance at scale | Low | Low | EF Core migration path to PostgreSQL ready |
| AI returns low-quality examples | Medium | Medium | Structured prompts + allow manual editing of AI examples |

---

## Definition of Done

- Feature implemented and code reviewed
- Unit tests written and passing
- Integration test covering the API endpoint
- Angular component renders without console errors
- Acceptance criteria verified manually
- Documentation updated
- CI pipeline green
