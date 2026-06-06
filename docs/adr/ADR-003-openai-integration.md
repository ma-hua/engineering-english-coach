# ADR-003: AI Provider Integration via IAIService Abstraction

**Date:** 2026-06-03  
**Status:** Accepted  
**Deciders:** Architect, Product Owner

---

## Context

The Engineering English Coach requires AI capabilities for:
1. Generating contextual example sentences per word
2. Simulating engineering workplace meeting conversations
3. Evaluating user responses in meetings and providing feedback

We need an AI provider that can:
- Generate high-quality technical English sentences
- Maintain multi-turn conversation context
- Understand Scrum/Agile/DevOps/Cloud Native domain language
- Return structured feedback (grammar issues, vocabulary, better wording)

Additionally, the integration must:
- Be testable without real API calls in automated tests
- Fail clearly when runtime API key configuration is unavailable
- Be replaceable if a better provider emerges

Candidates considered:
1. **OpenAI-compatible provider (default runtime provider: qwen)** — highest quality and easiest integration path for the current project shape
2. Azure OpenAI — same models, Azure-hosted
3. Anthropic Claude API — strong reasoning, good at structured output
4. Local LLM (Ollama + Llama 3) — free, private, but lower quality
5. No AI — manual examples only

---

## Decision

**Use an OpenAI-compatible provider behind an `IAIService` interface for runtime features, and keep a deterministic fake `IAIService` only inside automated tests.**

---

## Rationale

An OpenAI-compatible provider provides the best quality/cost tradeoff for English language generation and conversation simulation. The current tracked runtime default is qwen. The `IAIService` abstraction ensures:
- Runtime features always use the same AI path as production behavior
- Tests still use deterministic responses through a test-only fake
- Switching to Azure OpenAI, Anthropic, or a local LLM requires only adding a new class — no changes to Application or API layers

---

## Interface Contract

```csharp
// Domain Layer — no dependency on any AI SDK
public interface IAIService
{
    Task<IEnumerable<string>> GenerateExamplesAsync(
        string word,
        string meaning,
        IEnumerable<AIExampleContext> contexts,
        CancellationToken cancellationToken = default);

    Task<ConversationResponse> ContinueConversationAsync(
        ParticipantRole userRole,
        MeetingScenario scenario,
        IEnumerable<ConversationMessageDto> history,
        string userMessage,
        CancellationToken cancellationToken = default);
}
```

---

## Implementation Strategy

### OpenAICompatibleAIService (Infrastructure Layer)
- Uses `OpenAI` NuGet package (`OpenAI` v2.x)
- API key read from `IConfiguration` — checks `AI:ApiKey`, legacy `OpenAI:ApiKey`, then environment variables
- Uses a provider-configured model with structured prompts, without coupling the documentation to a specific model name
- Example generation: one request per word, returns JSON array of sentences per context
- Conversation: stateless — full history sent each turn through the configured provider

### Test fake `IAIService` (Test Layer)
- Returns deterministic, hardcoded responses
- Registered only in integration test host setup
- Keeps automated tests stable without changing product runtime behavior

### Prompt Engineering
- System prompt includes role, scenario, and instruction to provide feedback in structured format
- Example generation prompt specifies word, meaning, and context
- Conversation prompt instructs AI to respond as a meeting participant AND provide feedback as a coach

---

## API Key Configuration

```json
// appsettings.Development.json (gitignored)
{
  "AI": {
    "Provider": "qwen",
    "ApiKey": "sk-..."
  }
}
```

Fallback: `OPENAI_API_KEY` environment variable.

If neither is set, runtime startup still succeeds, but AI-driven requests fail clearly when the runtime service resolves the missing key.

---

## Consequences

**Positive:**
- High-quality sentence generation for the engineering domain
- Conversation feedback is natural and contextually appropriate
- Interface abstraction means zero friction to swap providers
- Runtime behavior matches production behavior in local development
- GitHub Actions CI can still use a test-local fake AI service — no runtime AI key required for automated tests

**Negative:**
- API cost (approximately $0.005–$0.015 per example generation request)
- Latency: 2–8 seconds per request depending on response length
- Rate limits may affect batch operations
- Requires internet connection for real AI features

**Mitigations:**
- Cache generated examples in database (no re-generation unless explicit)
- Implement retry with exponential backoff for rate limit errors
- Keep test-only fake AI for automated verification
- Estimated monthly cost < $5 for typical personal use

---

## Security

- API key never stored in source control (`.gitignore` covers `appsettings.Development.json`)
- API key never logged or included in error responses
- No user data is sent to OpenAI beyond the word/phrase content the user explicitly entered
