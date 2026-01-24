# Architecture Overview

## System Purpose

CV-Interactive presents portfolio projects through an interactive two-panel interface where visitors engage with an LLM assistant (left panel) while viewing navigable project demos (right panel). The LLM acts as a proactive narrator — greeting visitors, describing navigation, and providing guided walkthroughs.

## Key Components

### Frontend

| Component | Responsibility |
|-----------|----------------|
| **Chat Panel** | Message input, streaming response display, conversation history |
| **Demo Panel** | Sandboxed iframe rendering static HTML demos |
| **Project List** | Project cards with selection, animation, and breadcrumb navigation |

### Backend

| Component | Responsibility |
|-----------|----------------|
| **HTTP Server** | Serves routes for admin panel, visitor views, and API endpoints |
| **Slug Router** | Validates slug URLs, enforces entry limits, tracks access |
| **Project Service** | CRUD operations for projects, demo packages, and documentation |
| **LLM Gateway** | Proxies chat to LLM provider, streams responses, manages context |
| **Documentation Service** | Stores and queries demo docs and project docs for LLM context |
| **Auth Service** | Admin authentication and session management |

### Data Layer

| Entity | Description |
|--------|-------------|
| **Project** | Name, description, thumbnail, demo package reference, docs reference |
| **Slug** | URL value, entry limit, usage count, timestamps, analytics |
| **Session** | Visitor session state, chat history, token usage |
| **Documentation** | Demo docs (per-project, single file) and project docs (multi-file) |

## External Dependencies

| Dependency | Purpose |
|------------|---------|
| **LLM Provider** | Chat completions with streaming (provider TBD) |
| **File Storage** | Demo packages and documentation ZIPs |
| **Database** | Projects, slugs, sessions, analytics (type TBD) |

## Data Flow

### Visitor Flow

```
Visitor → Slug URL → Slug Router → Entry Limit Check
                                       ↓
                              [Valid] Two-Panel UI
                                       ↓
                    ┌──────────────────┴──────────────────┐
                    ↓                                     ↓
              Chat Panel                            Demo Panel
                    ↓                                     ↓
              LLM Gateway ← Documentation Service    Sandboxed iframe
                    ↓                                     ↓
              LLM Provider                    Navigation events → LLM context
```

### Admin Flow

```
Admin → Login → Auth Service → Session Token
                                    ↓
                              Admin Panel
                                    ↓
              ┌─────────────────────┼─────────────────────┐
              ↓                     ↓                     ↓
       Project CRUD           Slug Management        LLM Config
              ↓                     ↓                     ↓
       Project Service        Slug Service          Config Store
```

## Key Architectural Decisions

- **Static demos**: Demo packages are HTML/CSS/JS bundles with no backend calls. This simplifies security and allows demos of non-web projects (embedded, CLI, desktop) via mockups.

- **Dual documentation**: Demo docs (single DEMO.md) describe what the demo can show. Project docs (multiple files) provide deep technical information. LLM uses both contextually.

- **Proactive LLM**: The LLM isn't just reactive Q&A — it greets visitors, narrates navigation, and offers walkthroughs. This is a key differentiator.

- **Slug-based access**: No visitor accounts. Access is controlled by slug entry limits. Analytics track engagement per slug.

- **Context shrinking**: At ~20k tokens, conversation history is summarized to stay within limits while maintaining coherence.

## Tech Stack

**Not yet selected.** This architecture is implementation-agnostic. Key requirements:
- HTTP server with routing
- Static file serving
- WebSocket or SSE for streaming
- File upload handling
- Embedded database (or simple file-based storage)
