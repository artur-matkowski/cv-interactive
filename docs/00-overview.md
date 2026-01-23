# Interactive Portfolio - Overview

## Project Vision

An interactive portfolio web application that combines conversational AI with live project demonstrations. Visitors engage with an LLM assistant that can both discuss projects and actively demonstrate them, creating a unique guided experience.

## Core Concept

The application presents a **two-panel interface**:

```
┌─────────────────────────────────────────────────────────────────┐
│                        Browser Window                           │
├─────────────────────────────┬───────────────────────────────────┤
│                             │                                   │
│     LLM Chat Interface      │      Project Demo Panel           │
│                             │                                   │
│  ┌───────────────────────┐  │  ┌─────────────────────────────┐  │
│  │                       │  │  │                             │  │
│  │   Conversation with   │  │  │   Interactive HTML Demo     │  │
│  │   AI Assistant        │  │  │   or Project List           │  │
│  │                       │  │  │                             │  │
│  │                       │  │  │                             │  │
│  └───────────────────────┘  │  └─────────────────────────────┘  │
│                             │                                   │
│  ┌───────────────────────┐  │                                   │
│  │ Type a message...     │  │                                   │
│  └───────────────────────┘  │                                   │
│                             │                                   │
├─────────────────────────────┴───────────────────────────────────┤
│                         Status Bar                              │
└─────────────────────────────────────────────────────────────────┘
```

The **left panel** hosts a chat interface powered by an LLM. The **right panel** displays either a project selection list or an interactive demo of the selected project.

**Bidirectional Integration:** The LLM and demo panel communicate in both directions:
- User actions in the demo are observed by the LLM (providing context)
- The LLM can control the demo (navigation, highlighting, state changes)

## Actors

### Visitor
- Accesses the portfolio via a shared slug URL
- Browses projects and interacts with demos
- Converses with the LLM assistant
- Has limited entries based on slug configuration

### Admin
- Manages projects, demos, and documentation
- Creates and configures tracking slugs
- Selects LLM model and configures settings
- Monitors slug usage

## URL Structure

| URL Pattern | Actor | Purpose |
|-------------|-------|---------|
| `/` | Admin | Admin panel (authentication required) |
| `/{slug}` | Visitor | Portfolio access via tracking slug |

## Design Principles

### 1. Conversational Discovery
Visitors can explore the portfolio through natural conversation. The LLM acts as a knowledgeable guide, not just a Q&A bot.

### 2. Show, Don't Just Tell
When discussing a project, the LLM can actively demonstrate features in the demo panel, creating a richer experience than static screenshots or descriptions.

### 3. Unobtrusive Intelligence
The AI assistance should feel helpful, not intrusive. Visual feedback (like the pulsating indicator) prepares users for LLM-initiated actions.

### 4. Trackable Sharing
Slugs allow the portfolio owner to share unique links with different recipients while maintaining usage analytics and access control.

### 5. Self-Contained Demos
Project demos are static HTML/CSS bundles with no external dependencies, ensuring reliability and simplicity.

### 6. Documentation-Driven Context
The LLM's knowledge comes from uploaded documentation, giving the admin full control over what the assistant knows and how it presents projects.
