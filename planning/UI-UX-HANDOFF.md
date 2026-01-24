# UI/UX Handoff

## Purpose

This document provides the UI/UX agent with the information needed to design user interfaces for CV-Interactive. It intentionally omits colors, layouts, typography, and component styles — those decisions belong to the UI/UX domain.

## Project Summary

CV-Interactive is an interactive portfolio web application where visitors explore projects through a combination of:
1. **Conversational AI** — An LLM assistant that discusses projects and provides guided walkthroughs
2. **Interactive demos** — Navigable HTML mockups displayed alongside the chat

The application serves two user types: **Visitors** (access via shared slug URLs) and **Admin** (manages content and settings).

## Features Requiring UI

### Visitor-Facing

| ID | Feature | User Stories Summary |
|----|---------|---------------------|
| F001 | Slug Access | Access via URL; graceful expiration message |
| F002 | Project List | Browse projects; select with animation; switch projects |
| F003 | Demo Panel | View interactive demo; navigate within demo |
| F004 | Chat Interface | Send messages; see streaming responses |
| F005 | LLM Proactive Behavior | Receive greeting; see narration on navigation |
| F006 | LLM Demo Control | Visual indicator before LLM actions |
| F013 | Doc-Only Projects | Clear indication when no demo available |

### Admin-Facing

| ID | Feature | User Stories Summary |
|----|---------|---------------------|
| F008 | Authentication | Login securely; maintain session |
| F009 | Project Management | CRUD projects; upload demos and docs |
| F010 | Slug Management | Create slugs; view analytics dashboard |
| F011 | LLM Configuration | Select provider; view cost info |
| F012 | Admin Preview | View as visitor without consuming entries |

## User Flows

### Flow 1: Visitor Arrives via Slug

1. Visitor clicks shared slug URL
2. System validates slug and entry limit
3. If valid: Two-panel layout loads with project list (right) and chat (left)
4. LLM sends greeting message (streams in)
5. Visitor browses project list
6. Outcome: Visitor ready to explore

### Flow 2: Visitor Explores Demo

1. Visitor clicks project in list
2. List animates (slides/minimizes)
3. Demo loads in right panel
4. LLM narrates the transition
5. Visitor navigates within demo
6. LLM proactively describes each screen
7. Outcome: Visitor understands project through interaction

### Flow 3: LLM-Guided Walkthrough

1. Visitor asks LLM for a demo walkthrough
2. LLM acknowledges and begins
3. Visual indicator (pulsating circle) appears at target location
4. After ~1 second, action executes
5. LLM narrates what was shown
6. Repeat for each step
7. Outcome: Visitor sees key features demonstrated

### Flow 4: Slug Expired

1. Visitor clicks exhausted slug URL
2. System detects limit reached
3. Graceful expiration page displays
4. Outcome: Visitor understands access is no longer available

### Flow 5: Admin Manages Project

1. Admin logs in
2. Admin navigates to project management
3. Admin creates/edits project (name, description, thumbnail)
4. Admin uploads demo package (ZIP)
5. Admin uploads project documentation (ZIP)
6. System validates and stores files
7. Outcome: Project available to visitors

### Flow 6: Admin Creates Slug

1. Admin navigates to slug management
2. Admin creates new slug with entry limit
3. Slug appears in dashboard
4. Admin copies slug URL to share
5. Outcome: Shareable tracked link ready

### Flow 7: Admin Views Analytics

1. Admin navigates to slug management
2. Admin selects a slug
3. Dashboard shows: entries used, first opened, token usage, temporal graph
4. Outcome: Admin understands engagement

## Key Interaction Patterns

### Two-Panel Layout
- Left panel: Chat interface (fixed)
- Right panel: Project list OR demo (switches based on selection)
- Panels should feel balanced and complementary

### Project Selection Animation
- When project selected: list slides/minimizes
- Minimized list remains visible as breadcrumb/navigation
- User can expand back to full list

### LLM Action Indicator
- Pulsating circle appears before LLM-initiated demo interaction
- Appears at the target location (where click will occur)
- Visible for ~1 second before action executes
- Purpose: Prevent user confusion about automatic actions

### Streaming Responses
- LLM responses appear token-by-token
- Creates sense of "thinking" and responsiveness
- Message builds up progressively

### Documentation-Only Projects
- Visually distinct in project list
- When selected, demo panel shows clear "no demo" state
- Encourages chat interaction instead

## Constraints for UI/UX Agent

- **Tech stack not selected** — designs should be implementation-agnostic
- **No backend in demos** — demos are static HTML, interactions are navigation only
- **LLM provider TBD** — chat interface should work with any streaming LLM API
- **Single admin** — no multi-user admin features needed
- **Mobile consideration** — two-panel layout may need responsive adaptation

## Definition of Ready (for design work)

Before beginning design work, ensure:

- [ ] User stories for target features are understood
- [ ] User flows are clear
- [ ] No ambiguous requirements remain
- [ ] Questions directed back to planning team if needed
- [ ] Scope of design work (which features/flows) is agreed
