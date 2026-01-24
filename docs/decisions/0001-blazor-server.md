# 0001. Use Blazor Server for Tech Stack

## Status

Accepted

## Context

CV-Interactive needs a web framework that supports:
- Real-time streaming (for LLM responses)
- Server-side rendering
- Two-way communication between client and server
- Single deployment unit for simplicity

Options considered:
- **Go + htmx**: Fast, single binary, but limited real-time capabilities
- **Node.js + React**: Large ecosystem, but requires separate API and frontend
- **Rust + Axum**: Excellent performance, but steep learning curve
- **Python + FastAPI**: Good LLM library support, but less suited for real-time UI
- **Blazor Server**: Real-time via SignalR, C# full-stack, single deployment

## Decision

We chose **Blazor Server** (.NET 8) as the tech stack.

## Consequences

### Easier
- Real-time LLM streaming via built-in SignalR
- Single codebase (C#) for frontend and backend
- Strong typing throughout
- Built-in dependency injection
- Hot reload for development

### Harder
- Requires persistent connection per client (SignalR)
- Server memory scales with active users
- Less portable than static frontend (no CDN deployment)

### Trade-offs
- Chose developer productivity over maximum scalability
- Chose simplicity over flexibility (could extract API later if needed)
- This is a portfolio app, not high-traffic SaaS — connection overhead is acceptable
