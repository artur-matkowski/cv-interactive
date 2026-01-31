# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

CV-Interactive is a portfolio showcase application built with **Blazor Server (.NET 8)**. It presents projects through a two-panel interface: an LLM-powered chat assistant (left) and navigable interactive demos (right). The LLM acts as a proactive narrator—greeting visitors, describing navigation, and guiding walkthroughs.

## Commands

```bash
# Build
dotnet build

# Run development server
cd src/CvInteractive.Web && dotnet run

# Run tests
dotnet test

# Run single test
dotnet test --filter "FullyQualifiedName~TestMethodName"

# EF Core migrations (from src/CvInteractive.Web)
dotnet ef migrations add MigrationName
dotnet ef database update
```

## Architecture

### Service Layer (`src/CvInteractive.Web/Services/`)

All services use dependency injection, registered in `Program.cs`:

| Service | Purpose |
|---------|---------|
| `DynamicChatService` | OpenAI-compatible streaming chat via Groq API; loads config from DB, retrieves context docs, records usage |
| `AuthService` | BCrypt password validation, cookie-based auth with 24h sliding expiration |
| `LlmConfigService` | Runtime LLM configuration (endpoint, model, system prompt, temperature) |
| `LlmUsageService` | Records every LLM interaction for analytics |
| `DocumentStorageService` | File-based storage for context documents (`./data/documents/`) |
| `InMemorySlugService` | Slug validation and entry limit enforcement |

### Data Flow

**Visitor path**: `/{slug}` → slug validation → two-panel UI → chat messages stream through `DynamicChatService` → Groq API → usage recorded

**Admin path**: `/` → login → dashboard with LLM settings, usage analytics, chat preview

### Database

PostgreSQL via EF Core. Key entities:
- `AdminUser`: Username, password hash
- `LlmConfiguration`: Endpoint, model, system prompt, temperature, max tokens
- `LlmUsageRecord`: Slug, tokens in/out, duration, success/error

Migrations auto-run on startup via `DbInitializer`. Default admin credentials are `admin/admin`.

### Configuration

Environment overrides in `appsettings.json`:
- `ConnectionStrings:DefaultConnection` - PostgreSQL connection
- `Chat:ApiKey` - Groq API key (set via environment, not committed)
- `Chat:Endpoint` - LLM endpoint (default: Groq)

## Design System

Design source of truth is `/design/` (each subdirectory has `screen.png` + `code.html`).

- **Styling**: Tailwind CSS via CDN, inline utility classes in Razor components
- **Icons**: Material Symbols (Outlined)
- **Colors**: Primary `#1392ec`, dark backgrounds `#101a22`/`#111518`, muted text `#9dadb9`
- **Mode**: Dark mode by default (`dark` class on `<html>`)

No separate CSS files—all styling uses Tailwind in components.

## Key Decisions

- **Blazor Server chosen** for real-time LLM streaming via SignalR and single C# codebase (see `docs/decisions/0001-blazor-server.md`)
- **Static demos**: HTML/CSS/JS bundles with no backend—enables non-web project mockups
- **Dual documentation**: Demo docs (single DEMO.md) for what demo shows; project docs (multi-file) for LLM context depth
- **Slug-based access**: No visitor accounts; entry limits control access; analytics track per-slug engagement

## Project Structure

```
src/CvInteractive.Web/
├── Components/Pages/    # Razor pages (Home, Visitor, Login, LlmSettings, Usage)
├── Components/Layout/   # AdminLayout, EmptyLayout
├── Services/            # Business logic (chat, auth, config, docs, slugs)
├── Data/                # EF Core DbContext, entities, migrations
├── Endpoints/           # Minimal API endpoints (auth, health)
└── wwwroot/             # Static assets

tests/CvInteractive.Tests/  # xUnit integration tests

docs/
├── architecture/        # System design overview
├── decisions/           # ADRs
└── standards/           # Design system, logging standards
```
