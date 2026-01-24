# F007 - Documentation System

## Priority

**Core**

## User Stories

- As an admin, I want to upload demo documentation bundled with the demo, so that the LLM knows what the demo can show.
- As an admin, I want to upload extensive project documentation separately, so that the LLM can answer in-depth questions.
- As a visitor, I want the LLM to accurately discuss both the demo and the full project, so that I get comprehensive information.

## Dependencies

- **Requires**: F009 (Project Management)
- **Enables**: F004 (Chat Interface - meaningful responses), F005 (LLM Proactive Behavior), F006 (LLM Demo Control)

## Acceptance Criteria

### Document Types
- [ ] Demo docs: single `.md` file bundled in demo ZIP alongside `index.html`
- [ ] Project docs: separate ZIP containing multiple `.md` files
- [ ] Both document types can be uploaded per project
- [ ] Documents are stored and retrievable

### LLM Integration
- [ ] LLM can query demo documentation
- [ ] LLM can query project documentation
- [ ] Queries return relevant excerpts
- [ ] LLM uses demo docs for navigation hints and demo limitations
- [ ] LLM uses project docs for detailed technical information

### Document Content Guidelines
- [ ] Demo docs describe: navigation paths, available screens, demo limitations, interaction hints
- [ ] Project docs describe: architecture, features, technical details, use cases

## Notes

### Demo Package Structure
```
demo-package.zip/
├── index.html
├── assets/
├── styles/
└── DEMO.md          <- Demo capabilities & navigation hints
```

### Project Docs Structure
```
project-docs.zip/
├── overview.md
├── architecture.md
├── features.md
├── technical-details.md
└── ...              <- Extensive documentation
```

- Demo docs are intentionally concise (single file)
- Project docs can be extensive (multiple files)
- LLM should prioritize demo docs when discussing what can be shown
- LLM should use project docs when answering detailed questions
