# CV-Interactive Documentation Index

## Overview

CV-Interactive is an interactive portfolio web application combining conversational AI with live project demonstrations. Visitors access via tracked slug URLs and explore projects through a two-panel interface: chat (left) and demo/project list (right).

## Quick Start

```bash
# Build
dotnet build

# Test
dotnet test

# Run (development)
cd src/CvInteractive.Web && dotnet run
```

Default URLs:
- Admin panel: `http://localhost:5000/`
- Visitor view: `http://localhost:5000/{slug}` (e.g., `/test-slug`)
- Health check: `http://localhost:5000/api/health`

## Architecture

- [Overview](architecture/overview.md) — System purpose, components, data flow

## Key Decisions

- [ADR-0001: Blazor Server](decisions/0001-blazor-server.md) — Why we chose Blazor Server for the tech stack

## Caveats

- [Inotify Limits](caveats/inotify-limits.md) — Linux file watcher limits and solutions

## Standards

- [Design](standards/design.md) — Design system, colors, typography, page mapping
- [Logging](standards/logging.md) — Log levels and structured format

## Project Structure

```
cv-interactive/
├── src/
│   └── CvInteractive.Web/       # Blazor Server application
│       ├── Components/          # Razor components and pages
│       ├── Models/              # Domain models
│       ├── Services/            # Business logic services
│       └── wwwroot/             # Static assets
├── tests/
│   └── CvInteractive.Tests/     # Integration and unit tests
├── docs/                        # Internal documentation
└── planning/                    # Feature specs and roadmap (read-only)
```

## Walking Skeleton Status

- [x] Project builds without errors
- [x] Server starts and listens on configured port
- [x] `GET /api/health` returns 200 with `{ "status": "ok" }`
- [x] `GET /` returns HTML (placeholder admin page)
- [x] `GET /{slug}` returns HTML (placeholder visitor page)
- [x] Two-panel layout renders correctly
- [ ] Smoke test passes (blocked by system inotify limit)
