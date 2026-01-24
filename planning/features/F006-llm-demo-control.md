# F006 - LLM Demo Control

## Priority

**Must**

## User Stories

- As a visitor, I want to ask the LLM to walk me through a demo, so that I can see features demonstrated.
- As a visitor, I want to see visual feedback when the LLM is about to interact with the demo, so that I understand what's happening.
- As a visitor, I want the LLM to explain what it's showing during a walkthrough, so that I can follow along.

## Dependencies

- **Requires**: F003 (Demo Panel), F004 (Chat Interface), F007 (Documentation System)
- **Enables**: None directly (key differentiator feature)

## Acceptance Criteria

### LLM Navigation Capability
- [ ] LLM can query current demo state
- [ ] LLM can invoke tools to navigate demo (click, go to page)
- [ ] LLM explains what it's doing during navigation
- [ ] Walkthrough pace allows user to follow along

### Visual Indicator
- [ ] Pulsating circle indicator appears before LLM-triggered actions
- [ ] Indicator appears at target click coordinates
- [ ] Indicator displays for ~1 second before action executes
- [ ] Visual feedback is clear but not distracting
- [ ] Action executes correctly after indicator

### Walkthrough Experience
- [ ] User can request a demo walkthrough via chat
- [ ] LLM navigates through demo pages/states in logical sequence
- [ ] LLM narrates each step during walkthrough
- [ ] User can interrupt or redirect walkthrough at any time

## Notes

- The visual indicator prepares users for LLM-initiated actions, preventing confusion
- LLM should use demo docs to plan effective walkthroughs
- Walkthroughs should highlight key features mentioned in project docs
- Consider rate limiting LLM actions to prevent overwhelming the user
