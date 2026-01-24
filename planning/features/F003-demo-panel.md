# F003 - Demo Panel

## Priority

**Core**

## User Stories

- As a visitor, I want to view an interactive demo of the selected project, so that I can experience it firsthand.
- As a visitor, I want to navigate within the demo, so that I can explore different states/pages.
- As a visitor, I want the demo to feel responsive, so that the experience is smooth.

## Dependencies

- **Requires**: F009 (Project Management - for demo content)
- **Enables**: F002 (Project List Display), F005 (LLM Proactive Behavior), F006 (LLM Demo Control)

## Acceptance Criteria

### Core Scope
- [ ] Demo panel occupies right side of two-panel layout
- [ ] Loads HTML demo from uploaded package
- [ ] Demo renders in sandboxed context (iframe)
- [ ] No external backend calls from demos
- [ ] Navigation within demo works (links, buttons)
- [ ] User click events are captured

### Enhanced Scope (for LLM integration)
- [ ] Navigation events forwarded to LLM as context
- [ ] Current demo state queryable by LLM
- [ ] State changes reported to backend

## Notes

- Demos are static HTML/CSS bundles with no external dependencies
- JavaScript is optional (for animations), but no backend calls
- Sandboxing prevents demo from accessing parent window
- Demo package structure: `index.html` + `assets/` + `styles/` + `DEMO.md`
- Entry point is always `index.html`
