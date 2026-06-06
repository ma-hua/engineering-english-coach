# Product Backlog — Engineering English Coach

> Last updated: 2026-06-03 (vocabulary expansion + learning plan added)  
> Priorities: 🔴 High | 🟡 Medium | 🟢 Low  
> Story Points: Fibonacci scale (1, 2, 3, 5, 8, 13, 21)

---

## Epic 1 — Vocabulary Management

| ID | Story | Priority | SP | Status |
|----|-------|----------|----|--------|
| PBI-001 | Create a new word with term, meaning, category, difficulty, source, notes | 🔴 | 3 | Done |
| PBI-002 | Edit an existing word | 🔴 | 2 | Done |
| PBI-003 | Delete a word with confirmation dialog | 🔴 | 1 | Done |
| PBI-004 | Import words from CSV file | 🔴 | 5 | Done |
| PBI-005 | Export word list to CSV | 🟡 | 3 | Backlog |
| PBI-006 | Add tags to words | 🟡 | 3 | Done |
| PBI-007 | Filter word list by category | 🔴 | 3 | Done |
| PBI-008 | Filter word list by difficulty | 🔴 | 2 | Done |
| PBI-009 | Search words by term or meaning | 🔴 | 3 | Done |
| PBI-010 | Sort word list by term, date added, or difficulty | 🟡 | 2 | Backlog |
| PBI-011 | View word detail page with all properties | 🔴 | 2 | Done |
| PBI-012 | See word review history on word detail | 🟡 | 2 | Backlog |
| PBI-013 | See count of words per category on dashboard | 🟡 | 2 | Backlog |
| PBI-014 | Bulk delete selected words | 🟢 | 3 | Backlog |
| PBI-015 | Duplicate a word to create a variation | 🟢 | 2 | Backlog |

**Epic Total: 38 SP**

---

## Epic 2 — Daily Review / Spaced Repetition

| ID | Story | Priority | SP | Status |
|----|-------|----------|----|--------|
| PBI-016 | View today's review words (SM-2 scheduled) | 🔴 | 8 | Done |
| PBI-017 | Mark a word as Know during review | 🔴 | 3 | Done |
| PBI-018 | Mark a word as Unsure during review | 🔴 | 3 | Done |
| PBI-019 | Mark a word as Don't Know during review | 🔴 | 3 | Done |
| PBI-020 | SM-2 algorithm calculates next review date after each result | 🔴 | 8 | Done |
| PBI-021 | Review session summary screen (words reviewed, scores breakdown) | 🔴 | 3 | Done |
| PBI-022 | Show meaning and AI example after marking a word | 🔴 | 3 | Done |
| PBI-023 | Skip today's review session | 🟢 | 1 | Backlog |
| PBI-024 | Configure maximum words per daily review session | 🟡 | 2 | Backlog |
| PBI-025 | Review streak counter (consecutive days reviewed) | 🟡 | 3 | Backlog |
| PBI-026 | Notification / reminder for daily review (browser notification) | 🟢 | 5 | Backlog |
| PBI-027 | Progress bar during review session | 🟡 | 2 | Done |
| PBI-028 | Keyboard shortcuts for Know / Unsure / Don't Know (1/2/3) | 🟢 | 2 | Backlog |
| PBI-029 | Show next review date after each word marked | 🟡 | 1 | Backlog |

**Epic Total: 47 SP**

---

## Epic 3 — AI Example Sentences

| ID | Story | Priority | SP | Status |
|----|-------|----------|----|--------|
| PBI-030 | Generate AI examples for a word in Scrum context | 🔴 | 8 | Done |
| PBI-031 | Generate AI examples for a word in DevOps context | 🔴 | 5 | Done |
| PBI-032 | Generate AI examples for a word in Architecture context | 🔴 | 5 | Done |
| PBI-033 | Generate AI examples for a word in Medical Software context | 🟡 | 5 | Done |
| PBI-034 | Regenerate examples (replace existing) | 🟡 | 3 | Done |
| PBI-035 | View stored examples without regenerating | 🔴 | 2 | Done |
| PBI-036 | Display examples during daily review | 🔴 | 3 | Done |
| PBI-037 | Generate examples for all words in batch (background job) | 🟢 | 8 | Backlog |
| PBI-038 | Edit AI-generated example manually | 🟡 | 3 | Backlog |
| PBI-039 | Rate quality of AI example (thumbs up/down) | 🟢 | 2 | Backlog |

**Epic Total: 44 SP**

---

## Epic 4 — AI Meeting Simulation

| ID | Story | Priority | SP | Status |
|----|-------|----------|----|--------|
| PBI-040 | Select participant role before starting simulation | 🔴 | 3 | Done |
| PBI-041 | Select meeting scenario (Standup, Sprint Planning, etc.) | 🔴 | 3 | Done |
| PBI-042 | AI opens meeting as other participants | 🔴 | 13 | Done |
| PBI-043 | Submit a message to the AI during simulation | 🔴 | 5 | Done |
| PBI-044 | AI evaluates user message and provides grammar feedback | 🔴 | 8 | Done |
| PBI-045 | AI suggests better professional wording | 🔴 | 8 | Done |
| PBI-046 | AI explains vocabulary used in meeting context | 🟡 | 5 | Done |
| PBI-047 | Save conversation history | 🔴 | 3 | Done |
| PBI-048 | View past conversation list | 🟡 | 3 | Backlog |
| PBI-049 | View past conversation detail with feedback | 🟡 | 3 | Backlog |
| PBI-050 | End conversation and see session summary | 🟡 | 3 | Done |
| PBI-051 | Daily Standup scenario | 🔴 | 5 | Done |
| PBI-052 | Sprint Planning scenario | 🔴 | 5 | Done |
| PBI-053 | Sprint Retrospective scenario | 🔴 | 5 | Done |
| PBI-054 | Production Incident / RCA scenario | 🔴 | 5 | Done |
| PBI-055 | Architecture Review scenario | 🟡 | 5 | Done |
| PBI-056 | Feature Bash scenario | 🟡 | 5 | Backlog |
| PBI-057 | Code Review scenario | 🟡 | 5 | Backlog |
| PBI-058 | PI Planning scenario | 🟡 | 5 | Backlog |

**Epic Total: 98 SP**

---

## Epic 5 — Workplace Phrase Library

| ID | Story | Priority | SP | Status |
|----|-------|----------|----|--------|
| PBI-059 | Browse phrase library (paginated list) | 🔴 | 3 | Done |
| PBI-060 | Search phrases by keyword | 🔴 | 3 | Done |
| PBI-061 | View phrase detail (meaning, explanation, examples) | 🔴 | 2 | Done |
| PBI-062 | Filter phrases by category | 🟡 | 2 | Done |
| PBI-063 | Generate AI examples for a phrase | 🟡 | 5 | Done |
| PBI-064 | Add phrase to review list | 🟡 | 3 | Backlog |
| PBI-065 | Seed initial 30+ workplace phrases | 🔴 | 3 | Done |

**Epic Total: 21 SP**

---

## Epic 6 — Wrong Word Notebook

| ID | Story | Priority | SP | Status |
|----|-------|----------|----|--------|
| PBI-066 | Automatically add DontKnow words to notebook | 🔴 | 5 | Done |
| PBI-067 | View wrong word notebook (list) | 🔴 | 2 | Done |
| PBI-068 | Start re-review session for wrong words | 🔴 | 5 | Done |
| PBI-069 | Show failure count per word | 🟡 | 2 | Done |
| PBI-070 | Mark word as resolved / remove from notebook | 🟡 | 2 | Done |
| PBI-071 | Sort wrong words by failure count descending | 🟡 | 1 | Backlog |
| PBI-072 | Add failed conversation vocabulary to notebook | 🟢 | 5 | Backlog |

**Epic Total: 22 SP**

---

## Epic 7 — Infrastructure & Technical

| ID | Story | Priority | SP | Status |
|----|-------|----------|----|--------|
| PBI-073 | CI pipeline — .NET build and test | 🔴 | 3 | Done |
| PBI-074 | CI pipeline — Angular build and test | 🔴 | 3 | Done |
| PBI-076 | EF Core migrations configured | 🔴 | 2 | Done |
| PBI-077 | Seed data loads on first startup | 🔴 | 3 | Done |
| PBI-078 | Global exception middleware with RFC 7807 Problem Details | 🔴 | 3 | Done |
| PBI-079 | Swagger / OpenAPI documentation | 🟡 | 2 | Done |
| PBI-080 | Angular lazy loading for all feature routes | 🔴 | 2 | Done |
| PBI-081 | OpenAI API key from environment variable or appsettings | 🔴 | 2 | Done |
| PBI-082 | Deterministic test-only fake AI service | 🔴 | 3 | Done |
| PBI-083 | CORS configuration for Angular dev server | 🔴 | 1 | Done |
| PBI-084 | HTTP Error interceptor in Angular | 🔴 | 3 | Done |
| PBI-085 | Loading spinner for async operations | 🟡 | 2 | Done |
| PBI-086 | Angular Material dark mode toggle | 🟢 | 5 | Backlog |
| PBI-087 | EF Core migration to PostgreSQL (provider swap) | 🟢 | 8 | Backlog |

**Epic Total: 47 SP**

---

## Epic 8 — Vocabulary Library Expansion (800+ Words)

> See `docs/learning-plan.md` for the full phased import schedule.

| ID | Story | Priority | SP | Status |
|----|-------|----------|----|--------|
| PBI-088 | Import Phase 1 vocabulary: Scrum (94 words) via CSV | 🔴 | 1 | Backlog |
| PBI-089 | Import Phase 1 vocabulary: Agile (94 words) via CSV | 🔴 | 1 | Backlog |
| PBI-090 | Import Phase 2 vocabulary: DevOps (137 words) via CSV | 🔴 | 1 | Backlog |
| PBI-091 | Import Phase 3 vocabulary: Kubernetes (79 words) via CSV | 🔴 | 1 | Backlog |
| PBI-092 | Import Phase 3 vocabulary: Cloud Native (80 words) via CSV | 🔴 | 1 | Backlog |
| PBI-093 | Import Phase 4 vocabulary: Azure DevOps (77 words) via CSV | 🟡 | 1 | Backlog |
| PBI-094 | Import Phase 4 vocabulary: General Workplace (154 words) via CSV | 🔴 | 1 | Backlog |
| PBI-095 | Import Phase 5 vocabulary: Medical Software (59 words) via CSV | 🟡 | 1 | Backlog |
| PBI-096 | Configure daily new-word limit to 10 per session (PBI-024 enabler) | 🔴 | 2 | Backlog |
| PBI-097 | Display learning plan progress on dashboard (phases completed) | 🟡 | 3 | Backlog |
| PBI-098 | Show category word-count breakdown on dashboard | 🟡 | 2 | Backlog |
| PBI-099 | Add phase filter to word list (filter by import batch / phase) | 🟢 | 3 | Backlog |
| PBI-100 | Export wrong-word notebook to CSV for offline study | 🟢 | 3 | Backlog |

**Epic Total: 20 SP**

---

## Backlog Summary

| Epic | Items | Total SP |
|------|-------|---------|
| Vocabulary Management | 15 | 38 |
| Daily Review / Spaced Repetition | 14 | 47 |
| AI Example Sentences | 10 | 44 |
| AI Meeting Simulation | 19 | 98 |
| Workplace Phrase Library | 7 | 21 |
| Wrong Word Notebook | 7 | 22 |
| Infrastructure & Technical | 15 | 47 |
| Vocabulary Library Expansion | 13 | 20 |
| **Total** | **100** | **337** |

---

## Sprint Velocity Target

**Velocity: 40-50 SP per 2-week sprint**

| Sprint | Focus | Target SP |
|--------|-------|-----------|
| Sprint 1 | Epic 1 + Epic 7 (infra) | 45 |
| Sprint 2 | Epic 2 (Review Engine) | 47 |
| Sprint 3 | Epic 3 (AI Examples) | 44 |
| Sprint 4 | Epic 4 (AI Meeting) — part 1 | 50 |
| Sprint 5 | Epic 4 (AI Meeting) — part 2 + Epic 5 | 48 |
| Sprint 6 | Epic 6 + remaining backlog | 43 |
