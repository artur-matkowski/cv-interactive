# F008 - Admin Authentication

## Priority

**Core**

## User Stories

- As an admin, I want to log in securely to manage my portfolio, so that only I can make changes.
- As an admin, I want my session to persist after login, so that I don't have to re-authenticate constantly.
- As an admin, I want to log out when finished, so that my account remains secure.

## Dependencies

- **Requires**: None (foundational)
- **Enables**: F009 (Project Management), F010 (Slug Management), F011 (LLM Configuration), F012 (Admin Preview)

## Acceptance Criteria

- [ ] Admin panel requires authentication
- [ ] Login requires password over HTTPS
- [ ] Single admin account supported
- [ ] Failed login attempts handled gracefully (no sensitive info leaked)
- [ ] Session persists across page loads after successful login
- [ ] Session has reasonable expiration
- [ ] Logout functionality available
- [ ] Logged-out users redirected to login

## Notes

- HTTPS is required for secure password transmission
- Consider rate limiting login attempts
- Session token should be secure (httpOnly, secure flags)
- Password should be hashed and salted in storage
