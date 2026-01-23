# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

**cv-interactive** is an interactive portfolio web application that combines conversational AI with live project demonstrations. It features a two-panel interface:
- Left panel (40%): LLM chat assistant with streaming responses
- Right panel (60%): Interactive project demo viewer

The LLM and demo panel communicate bidirectionally - the LLM can observe user actions and control demo navigation via tools.

**Current Status:** Design/specification phase - no implementation code exists yet.

## Architecture

```
Browser Client (Two-Panel Layout)
├── Chat Interface (Left Panel)
│   └── Demo Controller
└── Demo Panel (Right Panel)
    └── Project List / Demo Viewer

Backend Server
├── LLM Middleware
│   ├── Message Handler
│   ├── Tool Executor (6 tools)
│   └── Context Manager (20k token limit with auto-summarization)
├── Admin Module (Auth, Project CRUD, Slug Manager, Config)
├── Data Layer (PostgreSQL, File Storage, Session Store)
└── LLM Provider API Integration
```

## Key Data Models

- **Project** - Portfolio projects with metadata
- **Demo** - Static HTML/CSS bundles with navigation structure
- **ProjectDocument** / **DemoDocument** - Documentation for LLM context
- **Slug** - Tracking URLs with entry limits and usage counters
- **AdminConfig** - Key-value configuration storage

## LLM Tools

The LLM middleware exposes 6 tools:
1. `navigate_demo` - Navigate demo to specific page
2. `get_demo_state` - Query current demo state
3. `query_project_docs` - Search project documentation
4. `query_demo_docs` - Search demo documentation
5. `list_projects` - Get all available projects
6. `select_project` - Change displayed project

## Documentation Structure

The `/docs` folder contains detailed specifications:
- `00-overview.md` - Project vision and core concept
- `01-features.md` - Feature specifications with requirements
- `02-user-stories.md` - User flows and interactions
- `03-architecture.md` - Component diagrams and data flow
- `04-data-models.md` - Database schema and relationships
- `05-llm-integration.md` - LLM middleware and tool specs
- `06-demo-system.md` - Demo interaction mechanics
- `07-admin-panel.md` - Admin interface specifications
- `08-ui-behaviors.md` - Detailed UI interaction patterns
- `09-deployment.md` - Docker, PostgreSQL, and production setup

## Design Assets

The `/design` folder contains HTML mockups and screenshots for all major views.

## Deployment Target

- Single Docker container with multi-stage build
- PostgreSQL 15+ database
- HTTPS with TLS support
- Environment variables for configuration
- Persistent volumes for demos, docs, and database

## Key Design Decisions

- **Token-aware context management** - Auto-summarization at 20k tokens
- **Sandboxed demos** - Static HTML/CSS with no external dependencies
- **Documentation-driven LLM** - Separate project and demo docs for LLM awareness
- **Slug tracking system** - Analytics and access control
- **Multi-model support** - GitHub Copilot, OpenCode ZEN, and other providers
