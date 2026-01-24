# F005 - LLM Proactive Behavior

## Priority

**Must**

## User Stories

- As a visitor, I want to receive a greeting from the LLM when I arrive, so that I know the chat is available and feel welcomed.
- As a visitor, I want the LLM to narrate my navigation through the demo, so that I understand what I'm seeing.
- As a visitor, I want the LLM to tell me what I can do next, so that I can explore effectively.
- As a visitor, I want to understand what's possible in the real project vs the demo, so that I have accurate expectations.

## Dependencies

- **Requires**: F003 (Demo Panel), F004 (Chat Interface), F007 (Documentation System)
- **Enables**: None directly (key differentiator feature)

## Acceptance Criteria

### Auto-Greeting
- [ ] Greeting message appears automatically on first load
- [ ] Greeting streams in while project list is visible
- [ ] Greeting is contextual and inviting
- [ ] User can ignore greeting and continue browsing

### Proactive Narration
- [ ] When user navigates in demo, LLM responds proactively
- [ ] Narration describes what the user just did
- [ ] Narration explains the current "place" (screen/state)
- [ ] Narration suggests what can be done next in the demo
- [ ] Narration mentions capabilities in the real project (if different from demo)

### Demo vs Real Project Distinction
- [ ] LLM clearly distinguishes demo limitations from real project capabilities
- [ ] LLM uses demo docs to understand what demo can show
- [ ] LLM uses project docs to explain full project capabilities
- [ ] Responses acknowledge when something exists in real project but not in demo

## Notes

- The LLM acts as a **live narrator/guide**, not just a reactive Q&A system
- Narration should be helpful but not overwhelming
- Balance between being informative and not interrupting user flow
- Demo docs (DEMO.md) provide hints for what LLM can narrate about each screen
