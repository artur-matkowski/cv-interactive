# Logging Standards

## Log Levels

| Level | Purpose | Examples |
|-------|---------|----------|
| **TRACE** | Method entry/exit, variable values | Function called with params, return values |
| **DEBUG** | Diagnostic information | Request payloads, cache hits, internal state |
| **INFO** | Operational milestones | Server startup, successful operations, business events |
| **WARN** | Recoverable issues | Retries, approaching limits, deprecated usage |
| **ERROR** | Failures requiring attention | Exceptions, failed operations, broken integrations |

## Structured Format

Use structured (JSON) logging for machine parseability:

```json
{
  "timestamp": "2025-01-24T10:30:00.000Z",
  "level": "INFO",
  "service": "cv-interactive",
  "correlation_id": "req_abc123",
  "message": "Slug access validated",
  "context": {
    "slug": "john-doe-acme",
    "entries_remaining": 4,
    "visitor_ip_hash": "a1b2c3"
  }
}
```

## Toggle Mechanism

Log level is configured via environment variable:

```bash
LOG_LEVEL=DEBUG  # TRACE, DEBUG, INFO, WARN, ERROR
```

Default: `INFO` in production, `DEBUG` in development.

## What to Log

### DO Log

| Scenario | Level | Example |
|----------|-------|---------|
| Server startup/shutdown | INFO | "Server listening on port 3000" |
| Slug access | INFO | "Slug validated: john-doe-acme" |
| Slug exhausted | INFO | "Slug exhausted: john-doe-acme" |
| Project loaded | DEBUG | "Demo loaded for project: weather-app" |
| LLM request initiated | DEBUG | "LLM request started, tokens_in: 1500" |
| LLM response complete | DEBUG | "LLM response complete, tokens_out: 450" |
| Auth attempt | INFO | "Admin login attempt" |
| Auth failure | WARN | "Admin login failed: invalid password" |
| File upload | INFO | "Demo package uploaded: project_id=123" |
| API errors | ERROR | "LLM provider error: rate limited" |
| Unexpected exceptions | ERROR | Full stack trace with correlation ID |

### NEVER Log

- Passwords or password hashes
- API keys, tokens, secrets
- Full chat message content (summarize intent only)
- Visitor IP addresses (use hashed/anonymized form)
- Session tokens
- File contents from uploads

## Correlation IDs

Every request receives a correlation ID (`correlation_id`) that propagates through:
- HTTP request → service calls → LLM requests → response

Format: `req_<uuid>` for HTTP requests, `llm_<uuid>` for LLM calls.

## Language-Specific Implementation

*To be documented when tech stack is selected.*

Placeholder for:
- Logging library selection
- Logger initialization
- Middleware setup for correlation IDs
- Log output destination (stdout, file, service)
