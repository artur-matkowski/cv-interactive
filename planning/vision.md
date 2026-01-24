# Vision

## Problem Statement

Portfolio owners need a way to showcase their work that goes beyond static pages. Traditional portfolios show screenshots and descriptions, but visitors cannot experience the projects firsthand. Additionally, answering repetitive questions about projects is time-consuming.

CV-Interactive solves this by combining:
1. **Interactive demos** — Navigable HTML mockups of projects (including non-web projects like embedded systems, CLI tools, and desktop applications)
2. **Conversational AI** — An LLM assistant that can discuss projects in depth and guide visitors through demos
3. **Trackable sharing** — Unique slug URLs with usage limits and analytics

## Target Users

### Visitor
- Receives a shared slug URL from the portfolio owner
- Wants to explore projects and understand the owner's capabilities
- May have varying technical backgrounds
- Appreciates guided experiences over raw exploration

### Admin (Portfolio Owner)
- Wants to showcase projects effectively to potential employers/clients
- Needs control over what the LLM knows and says
- Wants to track who is viewing and how they engage
- May have projects across different domains (web, embedded, CLI, desktop)

## Primary Use Cases

### Visitor Use Cases
1. Access portfolio via shared link
2. Browse available projects
3. Select a project and view its interactive demo
4. Chat with LLM to learn about projects
5. Request guided walkthroughs from LLM
6. Navigate demos while receiving contextual narration

### Admin Use Cases
1. Create and manage projects
2. Upload demo packages (HTML + assets + demo docs)
3. Upload extensive project documentation
4. Create tracking slugs with entry limits
5. Monitor slug usage and analytics
6. Configure LLM settings

## Success Criteria

1. **Engagement** — Visitors spend meaningful time exploring projects (measurable via session duration and token usage)
2. **Comprehension** — LLM accurately represents projects based on provided documentation
3. **Control** — Admin has full control over content, access, and LLM behavior
4. **Reliability** — Demos render correctly; LLM responds appropriately
5. **Trackability** — Admin can see who accessed what and how they engaged
