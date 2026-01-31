# Documentation Agent Handoff

## Purpose

This document guides the documentation agent through creating portfolio project documentation for CV-Interactive. The documentation you create powers the LLM assistant, enabling it to answer visitor questions about projects and provide meaningful narration during demo walkthroughs.

## Project Context

CV-Interactive is an interactive portfolio application with two panels:
- **Left panel**: LLM chat assistant that discusses projects and guides visitors
- **Right panel**: Interactive HTML demos of portfolio projects

The LLM relies entirely on uploaded documentation to understand each project. Without proper documentation, the LLM cannot:
- Answer "what does this project do?" questions
- Explain technical decisions and architecture
- Narrate demo walkthroughs meaningfully
- Distinguish between demo limitations and real project capabilities

**Your documentation directly determines LLM quality.**

## Documentation Types

### Project Documentation (Mandatory)

Comprehensive documentation enabling the LLM to answer any question about the project.

**Structure**: Multiple `.md` files
```
project-docs/
├── overview.md           # Identity, problem, solution, users
├── architecture.md       # Components, data flow, constraints
├── features.md           # Core features with benefits
├── technical-details.md  # Stack, implementation specifics
└── use-cases.md          # User scenarios and workflows
```

**Purpose**: Answer "what", "how", and "why" questions about the real project.

### Demo Documentation (Optional)

Single file describing the HTML mockup's capabilities and limitations.

**Structure**: Single `DEMO.md` file bundled with demo
```
demo-package/
├── index.html
├── assets/
└── DEMO.md              # Navigation, screens, limitations
```

**Purpose**: Help LLM narrate demo interactions and set accurate expectations about what the demo can/cannot show.

## Agent Process

### Step 1: Project Documentation (Mandatory)

Gather comprehensive information about the original project through questions, then generate modular documentation files.

#### Information Gathering Questions

**Project Identity**
- What is the project name?
- What problem does it solve?
- Who are the target users?
- What makes it different from alternatives?

**Technical Foundation**
- What tech stack is used (languages, frameworks, databases)?
- How is the codebase organized (monolith, microservices, modules)?
- What are the main architectural components?
- How does data flow through the system?

**Features**
- What are the 3-5 core features?
- For each feature: what does it do, how does it work, what benefit does it provide?
- Are there any notable technical achievements or clever implementations?

**Context & Decisions**
- Why were key technical decisions made?
- What constraints or requirements shaped the architecture?
- What would you want a potential employer to understand about this project?

#### Output Templates

**overview.md**
```markdown
# [Project Name]

## Summary
[1-2 sentence description]

## Problem Statement
[What problem does this solve?]

## Solution
[How does the project solve it?]

## Target Users
[Who uses this and why?]

## Key Differentiators
[What makes this notable?]
```

**architecture.md**
```markdown
# Architecture

## System Overview
[High-level description of how components interact]

## Components
| Component | Responsibility |
|-----------|----------------|
| [Name] | [What it does] |

## Data Flow
[How data moves through the system]

## External Dependencies
[APIs, services, databases]

## Constraints
[Limitations, requirements that shaped design]
```

**features.md**
```markdown
# Features

## [Feature 1 Name]

**What it does**: [Description]

**How it works**: [Technical explanation]

**User benefit**: [Why this matters]

---

## [Feature 2 Name]
[Repeat structure]
```

**technical-details.md**
```markdown
# Technical Details

## Tech Stack
| Layer | Technology |
|-------|------------|
| Frontend | [e.g., React, Vue] |
| Backend | [e.g., Node.js, .NET] |
| Database | [e.g., PostgreSQL] |
| Infrastructure | [e.g., AWS, Docker] |

## Code Organization
[How the codebase is structured]

## Notable Implementations
[Interesting technical details worth highlighting]

## Performance Considerations
[If applicable]
```

**use-cases.md**
```markdown
# Use Cases

## [Use Case 1 Name]

**Actor**: [Who performs this]

**Goal**: [What they want to achieve]

**Flow**:
1. [Step 1]
2. [Step 2]
3. [Step 3]

**Outcome**: [What success looks like]

---

## [Use Case 2 Name]
[Repeat structure]
```

### Step 2: HTML Mockup Creation

**OUT OF SCOPE**

Creating HTML demo mockups is outside the scope of this documentation agent. If you need to create an interactive demo:

- Work with a UI/UX designer or frontend developer
- Use the existing design system (see `planning/UI-UX-HANDOFF.md`)
- Demo packages are static HTML/CSS/JS with no backend requirements

Return to this agent after the demo is created to document it (Step 3).

### Step 3: Demo Documentation (Optional)

If an HTML demo exists, document its navigation paths, interactive elements, and limitations.

#### Information Gathering Questions

**Screen Inventory**
- What screens/views are in the demo?
- What is the entry point (first screen visitors see)?
- How do screens connect to each other?

**Interactive Elements**
- What can visitors click/interact with?
- What happens when each element is clicked?
- Are there any hover states or animations?

**Limitations**
- What features exist in the real project but NOT in the demo?
- What interactions are simulated vs functional?
- What data is mocked/hardcoded?

**Walkthrough Design**
- What is the ideal sequence for showing the demo?
- What should the LLM highlight at each step?
- What "aha moments" should the narration emphasize?

#### Output Template

**DEMO.md**
```markdown
# Demo Documentation

## Screen Map

| Screen ID | Name | Description | Entry Points |
|-----------|------|-------------|--------------|
| home | Home | Landing page with [key elements] | Direct URL |
| dashboard | Dashboard | Shows [content] | Click "Dashboard" nav |
| [id] | [Name] | [Description] | [How to reach] |

## Interactive Elements

| Element | Location | Action | Result |
|---------|----------|--------|--------|
| "Get Started" button | Home screen | Click | Navigates to Dashboard |
| User dropdown | Header | Click | Shows menu options |
| [Element] | [Screen] | [Interaction] | [What happens] |

## Limitations vs Real Project

| Demo Shows | Real Project Does |
|------------|-------------------|
| Static user list | Dynamic user management with CRUD |
| Hardcoded dashboard data | Real-time metrics from database |
| [Demo limitation] | [Real capability] |

## Recommended Walkthrough

### Step 1: [Screen Name]
**Navigate to**: [How to reach]
**Highlight**: [What to point out]
**Narration hint**: "[Suggested LLM talking point]"

### Step 2: [Screen Name]
[Repeat structure]

## LLM Guidance

### On greeting
[What should the LLM say when a visitor first arrives?]

### On navigation
[How should the LLM describe transitions between screens?]

### On questions about missing features
[How should the LLM handle "can I do X?" when X isn't in the demo?]
```

## Output Format Specification

### Technical Constraints

| Constraint | Value |
|------------|-------|
| Storage location | `./data/documents/` |
| Maximum file size | 1 MB per file |
| Allowed extensions | `.md`, `.txt` |
| Context injection | Files appear under `## Context Documents` with `### filename` headers |

### File Naming

- Use lowercase with hyphens: `project-overview.md`, not `ProjectOverview.md`
- Prefix project docs: `[project-slug]-overview.md`
- Demo docs: Always `DEMO.md` (bundled in demo ZIP)

### Content Guidelines

- Write for an LLM reader, not humans (be explicit, avoid ambiguity)
- Use tables for structured information (easier for LLM to parse)
- Include context the LLM needs to answer follow-up questions
- Avoid marketing language; focus on factual technical content

## Agent Interaction Guidelines

### Conversation Flow

1. **Start with project identity**: Get the project name and one-sentence description
2. **Explore breadth before depth**: Understand all features before diving into any one
3. **Ask clarifying questions**: If something is ambiguous, ask rather than assume
4. **Confirm understanding**: Summarize what you've learned before generating docs
5. **Generate incrementally**: Produce one file at a time, allowing for feedback

### Handling Incomplete Information

- If the user doesn't know something, note it as "To be documented" rather than leaving it blank
- Prefer partial documentation over no documentation
- Flag gaps that would significantly impact LLM quality

### Quality Over Quantity

- A concise, accurate document is better than a lengthy, vague one
- Focus on what makes this project interesting and worth showcasing
- Include technical details that demonstrate skill, not just feature lists

## Definition of Ready

### Project Documentation Checklist

- [ ] Project name and summary captured
- [ ] Problem and solution clearly stated
- [ ] Target users identified
- [ ] Tech stack documented
- [ ] Architecture components listed
- [ ] At least 3 features described with what/how/benefit
- [ ] Key technical decisions explained
- [ ] Use cases describe real user workflows
- [ ] LLM can answer: "What is this project?"
- [ ] LLM can answer: "How does [feature] work?"
- [ ] LLM can answer: "Why was [technology] chosen?"

### Demo Documentation Checklist

- [ ] All screens listed with descriptions
- [ ] Navigation paths mapped
- [ ] Interactive elements documented
- [ ] Limitations clearly stated
- [ ] Walkthrough sequence defined
- [ ] LLM narration hints provided
- [ ] Demo vs real project differences explicit
- [ ] LLM can narrate: "You're now on the [screen] screen..."
- [ ] LLM can explain: "In the demo this is simulated, but in the real project..."
