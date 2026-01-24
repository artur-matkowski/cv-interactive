# F013 - Documentation-Only Projects

## Priority

**Must**

## User Stories

- As an admin, I want to add projects that have documentation but no demo, so that I can include all my work in the portfolio.
- As a visitor, I want to know which projects have demos and which don't, so that I have clear expectations.
- As a visitor, I want to discuss documentation-only projects with the LLM, so that I can still learn about them.

## Dependencies

- **Requires**: F007 (Documentation System), F009 (Project Management)
- **Enables**: None directly (flexibility feature)

## Acceptance Criteria

### Admin Experience
- [ ] Project can be created with project docs ZIP but no demo package
- [ ] Clear indication in admin that demo is missing
- [ ] Admin can add demo later to documentation-only project
- [ ] Validation allows saving project without demo

### Visitor Experience
- [ ] Project list indicates "conversation only" for projects without demo
- [ ] Visual distinction from demo-enabled projects
- [ ] Selecting documentation-only project shows clear message in demo panel
- [ ] Message: "No demo available — chat to learn more" (or similar)
- [ ] LLM can fully discuss the project based on documentation

### LLM Behavior
- [ ] LLM acknowledges when asked about demo: "This project doesn't have an interactive demo, but I can tell you all about it"
- [ ] LLM uses project documentation to answer questions
- [ ] LLM does not attempt demo navigation for documentation-only projects

## Notes

- Useful for projects where HTML mockup isn't practical (embedded systems, complex CLI tools)
- Allows portfolio to be comprehensive even without demos for everything
- Encourages adding projects early, demos can come later
- LLM should guide visitors to projects with demos if they want interactive experience
