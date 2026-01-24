# F011 - LLM Configuration

## Priority

**Optional**

## User Stories

- As an admin, I want to select which LLM provider powers the chat, so that I can balance cost and capability.
- As an admin, I want to see cost-related information, so that I can make informed decisions.
- As an admin, I want my selection to persist, so that I don't have to reconfigure constantly.

## Dependencies

- **Requires**: F004 (Chat Interface), F008 (Admin Authentication)
- **Enables**: None directly (configuration capability)

## Acceptance Criteria

- [ ] Admin can select LLM provider from supported list
- [ ] Provider configuration options displayed
- [ ] Selection persists in configuration
- [ ] New visitor sessions use selected provider
- [ ] Cost/capability information visible
- [ ] Graceful fallback if selected provider unavailable

## Notes

- LLM provider details are intentionally TBD
- Initially, a single hardcoded provider may suffice
- This feature adds flexibility for future provider options
- Consider: API keys, rate limits, model selection within provider
- Cost control mechanisms may include: token limits per session, daily caps
