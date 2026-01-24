# F010 - Slug Management

## Priority

**Must**

## User Stories

- As an admin, I want to create tracking slugs with configurable entry limits, so that I can share unique links.
- As an admin, I want to see remaining entries for each slug, so that I can track usage.
- As an admin, I want to view detailed analytics per slug, so that I understand engagement.
- As an admin, I want to delete or deactivate slugs, so that I can manage access.

## Dependencies

- **Requires**: F001 (Slug Access System), F008 (Admin Authentication)
- **Enables**: None directly (admin capability)

## Acceptance Criteria

### Slug Creation
- [ ] Create new slug with custom value
- [ ] Set entry limit per slug
- [ ] Slug becomes active immediately
- [ ] Invalid slugs rejected (format validation)
- [ ] Duplicate slugs rejected

### Slug Dashboard
- [ ] View all slugs in admin panel
- [ ] Each slug shows: value, limit, used entries, remaining entries
- [ ] Visual indication when slugs near exhaustion
- [ ] Sort/filter slugs

### Analytics (Phase 2 Enhancement)
- [ ] First opened timestamp displayed
- [ ] Tokens used per session tracked
- [ ] Temporal usage graph (tokens over session time)
- [ ] Session history viewable

### Slug Management
- [ ] Delete slug (with confirmation)
- [ ] Deactivate slug without deleting
- [ ] Reactivate deactivated slug
- [ ] Modify entry limit on existing slug

## Notes

- Slugs are the primary sharing mechanism
- Analytics help admin understand how recipients engage
- Consider slug naming conventions or auto-generation
- Token tracking requires integration with chat system
