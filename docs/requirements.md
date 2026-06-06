# Requirements — Engineering English Coach

## 1. Business Goals

| ID | Goal |
|----|------|
| BG-01 | Help software engineering professionals improve workplace English through context-relevant, domain-specific vocabulary practice |
| BG-02 | Provide spaced repetition to maximise long-term retention with minimum review time |
| BG-03 | Use AI to generate realistic engineering workplace sentences and simulated meeting conversations |
| BG-04 | Cover all major Agile/Scrum/DevOps ceremonies and vocabulary domains |
| BG-05 | Be a focused tool, not a generic English app — every sentence, phrase, and scenario uses engineering workplace context |
| BG-06 | Support iterative improvement — the application architecture allows swapping AI providers and spaced repetition algorithms |

---

## 2. Target Users

| Role | Context |
|------|---------|
| Software Engineer | Code reviews, stand-ups, architecture discussions |
| Scrum Master | Sprint ceremonies, backlog grooming, impediment removal |
| QA Engineer | Defect reporting, test planning, RCA meetings |
| DevOps Engineer | Incident calls, post-mortems, production support |
| Technical Lead | Architecture reviews, PI planning, technical decisions |

---

## 3. User Stories

### Feature 1 — Vocabulary Management

| ID | Story | Priority | SP |
|----|-------|----------|----|
| US-01 | As a user, I want to add a new word with meaning, category, and difficulty so that I can build my personal vocabulary list | High | 3 |
| US-02 | As a user, I want to edit an existing word so that I can correct mistakes or add more detail | High | 2 |
| US-03 | As a user, I want to delete a word I no longer need | Medium | 1 |
| US-04 | As a user, I want to import words from a CSV file so that I can bulk-load vocabulary | High | 5 |
| US-05 | As a user, I want to tag words so that I can organise them by topic or project | Medium | 3 |
| US-06 | As a user, I want to filter and search my word list so that I can find specific words quickly | High | 3 |
| US-07 | As a user, I want to see a word's review history so that I can track my progress | Medium | 2 |

### Feature 2 — Daily Review

| ID | Story | Priority | SP |
|----|-------|----------|----|
| US-08 | As a user, I want to see today's review words based on spaced repetition so that I focus on words I'm most likely to forget | High | 8 |
| US-09 | As a user, I want to mark each word as Know / Unsure / Don't Know so that the algorithm adjusts future review timing | High | 5 |
| US-10 | As a user, I want to see a review session summary so that I can see how I performed | Medium | 3 |
| US-11 | As a user, I want words I don't know to appear again sooner so that I learn them faster | High | 5 |
| US-12 | As a user, I want to skip a review session without losing my progress | Low | 2 |

### Feature 3 — AI Example Sentences

![AI example sentences screen](.imgs/ai-examples.png)

| ID | Story | Priority | SP |
|----|-------|----------|----|
| US-13 | As a user, I want to generate AI example sentences for a word in different contexts (Scrum, DevOps, Architecture, Medical Software) so that I understand how to use it correctly | High | 8 |
| US-14 | As a user, I want to regenerate examples so that I can see different usage patterns | Medium | 3 |
| US-15 | As a user, I want generated examples to be stored so that I don't need to regenerate them every time | High | 3 |
| US-16 | As a user, I want to see examples during review so that I can understand context | Medium | 3 |

### Feature 4 — AI Meeting Simulation

![Meeting simulations overview](.imgs/meeting-simulations.png)

![AI counterpart selection](.imgs/ai-counterpart.png)

| ID | Story | Priority | SP |
|----|-------|----------|----|
| US-17 | As a user, I want to select my role, the meeting activity, the AI counterpart role, and a communication difficulty profile so that the AI can simulate a realistic conversation | High | 13 |
| US-18 | As a user, I want the AI to evaluate my responses and suggest better professional wording so that I can improve my expression | High | 8 |
| US-19 | As a user, I want the AI to explain grammar issues in my responses | Medium | 5 |
| US-20 | As a user, I want to see vocabulary suggestions within the meeting simulation | Medium | 5 |
| US-21 | As a user, I want my conversation history to be saved so that I can review past sessions | Medium | 3 |
| US-22 | As a user, I want to choose from multiple meeting activities such as Daily Standup, Sprint Planning, Backlog Grooming, Sprint Retrospective, and Dependency Discussion | High | 5 |

### Feature 5 — Workplace Phrase Library

| ID | Story | Priority | SP |
|----|-------|----------|----|
| US-23 | As a user, I want to browse a curated library of workplace phrases commonly used in engineering teams | High | 5 |
| US-24 | As a user, I want to search phrases by keyword | High | 3 |
| US-25 | As a user, I want to see the meaning, explanation, and examples for each phrase | High | 3 |
| US-26 | As a user, I want AI-generated examples for phrases in engineering contexts | Medium | 5 |
| US-27 | As a user, I want to add phrases to my review list | Medium | 3 |

### Feature 6 — Wrong Word Notebook

| ID | Story | Priority | SP |
|----|-------|----------|----|
| US-28 | As a user, I want words I answered incorrectly in review to be automatically added to my Wrong Word Notebook | High | 5 |
| US-29 | As a user, I want to see all my weak words and phrases in one place | High | 3 |
| US-30 | As a user, I want to run a focused re-review session for wrong words | High | 5 |
| US-31 | As a user, I want to remove a word from the notebook once I'm confident | Medium | 2 |
| US-32 | As a user, I want to see how many times I've answered each word incorrectly | Low | 2 |

### Feature 7 — Dashboard and Learning Overview

![Dashboard overview](.imgs/dashboard.png)

| ID | Story | Priority | SP |
|----|-------|----------|----|
| US-33 | As a user, I want to see a dashboard with key learning stats so that I can understand my current progress at a glance | Medium | 3 |
| US-34 | As a user, I want quick actions from the dashboard so that I can jump into review, vocabulary, or meeting practice faster | Medium | 2 |
| US-35 | As a user, I want to see review, wrong-word, and vocabulary totals on the dashboard so that I can prioritize the next study action | Medium | 2 |

---

## 4. Acceptance Criteria

### US-01 — Add a word
- GIVEN I am on the vocabulary page
- WHEN I click "Add Word" and fill in Term, Meaning, Category, Difficulty and click Save
- THEN the word appears in my word list with the correct properties
- AND a success notification is displayed

### US-04 — CSV Import
- GIVEN I have a CSV file with columns: Term, Meaning, Category, Difficulty, Source, Notes
- WHEN I upload the file via the import dialog
- THEN all valid rows are imported and shown in the word list
- AND invalid rows are reported with a clear error message

### US-08 — Daily Review
- GIVEN I have words due for review today (based on SM-2 scheduling)
- WHEN I open the Daily Review
- THEN I see exactly the words due today, in random order
- AND each word shows the term and I must self-evaluate before seeing the answer

### US-13 — AI Examples
- GIVEN a word exists in my vocabulary
- WHEN I click "Generate Examples"
- THEN the system calls the AI API and returns at least one sentence per context (Scrum, DevOps, Architecture, Medical)
- AND the sentences are stored in the database
- AND the sentences are relevant to the word's meaning and the selected context

### US-17 — Meeting Simulation
- GIVEN I select user role "Scrum Master", AI counterpart role "Developer", meeting activity "Daily Standup", and communication difficulty "Basic Spoken English"
- WHEN I submit my message
- THEN the AI responds as the selected counterpart in the selected meeting context
- AND my message is evaluated for clarity, grammar, and vocabulary
- AND suggestions for better wording are shown if applicable

### US-33 — Dashboard overview
- GIVEN I have existing vocabulary, review history, or wrong-word entries
- WHEN I open the dashboard
- THEN I see summary cards for my current learning state
- AND I can use quick actions to navigate to the main learning flows

---

## 5. Domain Model

### Core Entities

```
Word
├── Id: int
├── Term: string
├── Meaning: string
├── Category: WordCategory (enum)
├── Difficulty: WordDifficulty (enum)
├── Source: string?
├── Notes: string?
├── Tags: List<string>
├── CreatedAt: DateTime
├── UpdatedAt: DateTime
├── Reviews: List<WordReview>
├── AIExamples: List<AIExample>
└── WrongWordEntries: List<WrongWordEntry>

WordReview
├── Id: int
├── WordId: int → Word
├── ReviewResult: ReviewResult (Know/Unsure/DontKnow)
├── ReviewedAt: DateTime
├── EasinessFactor: double   (SM-2)
├── Interval: int            (days, SM-2)
├── Repetitions: int         (SM-2)
└── NextReviewDate: DateTime

AIExample
├── Id: int
├── WordId: int → Word
├── Context: AIExampleContext (enum)
├── Sentence: string
├── GeneratedAt: DateTime
└── IsActive: bool

Conversation
├── Id: int
├── UserRole: ParticipantRole (enum)
├── CounterpartRole: ParticipantRole (enum)
├── MeetingActivity: MeetingActivityType (enum)
├── DifficultyProfile: CommunicationDifficultyProfile (enum)
├── Scenario: CommunicationScenario (enum, legacy compatibility)
├── StartedAt: DateTime
├── EndedAt: DateTime?
└── Messages: List<ConversationMessage>

ConversationMessage
├── Id: int
├── ConversationId: int → Conversation
├── Role: string  (user / assistant)
├── Content: string
├── Feedback: string?
├── SentAt: DateTime

Phrase
├── Id: int
├── Text: string
├── Meaning: string
├── Explanation: string
├── Examples: List<string>
├── Category: WordCategory (enum)
└── AIExamples: List<AIExample>

WrongWordEntry
├── Id: int
├── WordId: int → Word
├── FailureCount: int
├── LastFailedAt: DateTime
└── IsResolved: bool

DashboardSummary
├── TotalWords: int
├── DueToday: int
├── WrongWords: int
└── CompletedReviewsToday: int
```

### Enums

```
WordCategory: Scrum | Agile | DevOps | Kubernetes | AzureDevOps | CloudNative | MedicalSoftware | GeneralWorkplace

WordDifficulty: Beginner | Intermediate | Advanced

ReviewResult: Know | Unsure | DontKnow

AIExampleContext: Scrum | DevOps | Architecture | MedicalSoftware

MeetingActivityType: DailyStandup | SprintPlanning | BacklogGrooming | SprintRetrospective | DependencyDiscussion

CommunicationDifficultyProfile: BasicSpokenEnglish | TechnicalDiscussion | RequirementDiscussion | FormalMeeting

ParticipantRole: ScrumMaster | Developer | QA | ProductOwner | DevOpsEngineer
```

---

## 6. Use Cases

### UC-01: Daily Review Session
**Actor:** User  
**Precondition:** At least one word is due for review today  
**Flow:**
1. User opens Daily Review
2. System loads all words with `NextReviewDate <= today`
3. System displays each word one at a time (term only)
4. User decides — marks Know, Unsure, or Don't Know
5. System shows meaning and AI examples after marking
6. System calls SM-2 algorithm to schedule next review
7. Words marked Don't Know are added to Wrong Word Notebook
8. Session ends — summary screen shown

### UC-02: AI Meeting Simulation
**Actor:** User  
**Precondition:** None  
**Flow:**
1. User selects their role
2. User selects meeting activity, AI counterpart, and communication difficulty
3. System creates a Conversation record and sends initial AI prompt (system message with context)
4. AI opens the meeting (e.g., "Good morning team, let's start our standup...")
5. User types response
6. System sends user message + history to AI
7. AI responds as the selected counterpart AND provides feedback (grammar, vocabulary, better wording)
8. Loop continues until user ends conversation
9. Conversation is saved with all messages and feedback

### UC-03: Generate AI Examples
**Actor:** User  
**Precondition:** Word exists  
**Flow:**
1. User opens word detail
2. User clicks "Generate Examples"
3. System calls `IAIService.GenerateExamplesAsync(word, contexts[])`
4. AI service calls OpenAI with a structured prompt
5. Results stored as `AIExample` records linked to the word
6. Examples displayed grouped by context

---

## 7. Glossary

| Term | Definition |
|------|-----------|
| SM-2 | SuperMemo 2 spaced repetition algorithm. Adjusts review intervals based on self-rated performance |
| Spaced Repetition | A learning technique that increases review intervals as mastery improves |
| PI Planning | Program Increment Planning — SAFe framework ceremony for cross-team planning |
| Feature Bash | A collaborative session where teams rapidly explore, estimate, and design features |
| Standup | Daily Scrum — 15-minute synchronisation meeting |
| RCA | Root Cause Analysis — structured process to identify the root cause of an incident |
| Easiness Factor | SM-2 value (≥1.3) representing how easy a card is. Adjusts review interval |
| CQRS | Command Query Responsibility Segregation — separates read and write operations |
| Clean Architecture | Layered architecture where dependencies point inward: API → Application → Domain |
| IAIService | Interface abstracting AI provider — allows swapping OpenAI for Azure OpenAI, Anthropic, or mock |
| ISpacedRepetitionAlgorithm | Interface abstracting the review scheduling algorithm — allows swapping SM-2 for FSRS or other |
