# F012 - Admin Preview

## Priority

**Optional**

## User Stories

- As an admin, I want to preview how visitors see the portfolio, so that I can verify the experience before sharing.
- As an admin, I want the preview to not consume slug entries, so that I can test freely.

## Dependencies

- **Requires**: F001 (Slug Access System), F003 (Demo Panel), F004 (Chat Interface), F008 (Admin Authentication)
- **Enables**: None directly (quality assurance capability)

## Acceptance Criteria

- [ ] Preview mode accessible from admin panel
- [ ] Preview shows exact visitor view
- [ ] All visitor functionality works in preview
- [ ] Preview does not consume slug entries
- [ ] Preview does not affect analytics
- [ ] Preview is clearly marked (admin knows they're in preview mode)
- [ ] Easy exit from preview back to admin panel

## Notes

- Useful for verifying changes before sharing links
- Alternative: admin can create a "testing" slug with high entry limit
- Preview mode should use same rendering as visitor mode
- Consider: preview specific project vs full portfolio
