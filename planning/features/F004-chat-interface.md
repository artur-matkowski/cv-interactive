# F004 - Chat Interface

## Priority

**Core**

## User Stories

- As a visitor, I want to type messages to the LLM, so that I can ask questions about projects.
- As a visitor, I want to see responses stream in real-time, so that the conversation feels responsive.
- As a visitor, I want my conversation to persist during my session, so that I can reference earlier messages.
- As a visitor, I want the chat to work seamlessly even during long conversations, so that I can have extended discussions.

## Dependencies

- **Requires**: F007 (Documentation System - for LLM to have knowledge)
- **Enables**: F005 (LLM Proactive Behavior), F006 (LLM Demo Control)

## Acceptance Criteria

### Core Scope
- [ ] Chat panel displays in left side of two-panel layout
- [ ] Message input field at bottom of chat
- [ ] User can type and send messages
- [ ] LLM responses stream in real-time (tokens appear as generated)
- [ ] Message history persists during session
- [ ] Chat panel renders correctly on supported viewports

### Enhanced Scope (Phase 2)
- [ ] Context shrinking triggered at ~20k tokens
- [ ] Subtle indicator shown when context shrinking occurs
- [ ] Conversation continues seamlessly after shrinking
- [ ] Shrinking is transparent to user experience

## Notes

- Streaming provides immediate feedback while LLM generates response
- Context shrinking summarizes earlier conversation to stay within token limits
- LLM should maintain conversational coherence across shrinking events
