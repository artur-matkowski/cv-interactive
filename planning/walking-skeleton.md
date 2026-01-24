# Walking Skeleton

> The minimal compilable, runnable, testable structure. This specification becomes **Issue #1**.

## Purpose

Establish a foundation that builds and runs before adding any business logic. Proves the architecture works end-to-end: server starts, routes respond, frontend loads, tests pass.

## Components

### Backend Server
- Entry point that starts HTTP server
- Route placeholders:
  - `GET /` — Admin panel (returns placeholder HTML)
  - `GET /{slug}` — Visitor portfolio (returns placeholder HTML)
  - `GET /api/health` — Health check (returns `{ "status": "ok" }`)
- Configuration loader (reads from environment/config file)
- Static file serving setup

### Frontend Shell
- Single HTML entry point
- Two-panel layout structure (empty containers):
  - Left panel: "Chat will appear here"
  - Right panel: "Demo will appear here"
- Basic CSS reset and layout styles
- No JavaScript logic required (structure only)

### Data Layer
- Storage initialization (database connection or file directory setup)
- Schema/structure placeholders for:
  - Projects
  - Documentation files
  - Slugs
  - Sessions

### Build & Test Setup
- Build script that compiles/bundles the project
- Test runner configuration
- One smoke test: "server starts and health endpoint responds"

## Acceptance Criteria

- [ ] Project builds without errors
- [ ] Server starts and listens on configured port
- [ ] `GET /api/health` returns 200 with `{ "status": "ok" }`
- [ ] `GET /` returns HTML (placeholder admin page)
- [ ] `GET /test-slug` returns HTML (placeholder visitor page)
- [ ] Two-panel layout renders correctly in browser
- [ ] Smoke test passes

## Explicitly Excluded

The walking skeleton does **not** include:
- Authentication logic
- LLM integration
- File upload handling
- Actual demo rendering
- Chat functionality
- Database queries (just connection setup)
- Any business logic

## Notes

- Tech stack: **NOT YET SELECTED** — this spec is implementation-agnostic
- All subsequent features build on this foundation
- Keep the skeleton as minimal as possible while proving the architecture
