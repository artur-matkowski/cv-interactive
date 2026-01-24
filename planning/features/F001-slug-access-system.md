# F001 - Slug Access System

## Priority

**Core**

## User Stories

- As a visitor, I want to access the portfolio via a shared slug URL, so that I can explore the owner's work.
- As a visitor, I want to see a graceful message if the link has expired, so that I understand why I cannot access the content.
- As an admin, I want each slug to have a configurable entry limit, so that I can control access.
- As an admin, I want to track when slugs are first opened and how they're used, so that I can monitor engagement.

## Dependencies

- **Requires**: None (foundational)
- **Enables**: F002, F003, F004, F010, F012

## Acceptance Criteria

### Core Scope
- [ ] Slug URLs route to the visitor portfolio view
- [ ] Entry limit is enforced per slug
- [ ] Entry counter increments on each visit
- [ ] Exhausted slugs show graceful expiration message
- [ ] Expiration page is clean and professional
- [ ] Invalid slugs return appropriate error

### Enhanced Scope (Phase 2)
- [ ] First opened timestamp recorded
- [ ] Tokens used per session tracked
- [ ] Temporal usage graph (tokens over session time)
- [ ] Analytics visible in admin dashboard

## Notes

- Expiration is based on entry count (number of times link is opened)
- Same portfolio content is accessible via different slugs
- Consider optional contact information on expiration page
