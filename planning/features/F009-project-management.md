# F009 - Project Management

## Priority

**Core**

## User Stories

- As an admin, I want to create new projects, so that I can add work to my portfolio.
- As an admin, I want to edit existing projects, so that I can update information.
- As an admin, I want to delete projects, so that I can remove outdated work.
- As an admin, I want to upload demo packages, so that visitors can interact with my projects.
- As an admin, I want to upload project documentation, so that the LLM can discuss my projects accurately.

## Dependencies

- **Requires**: F008 (Admin Authentication)
- **Enables**: F003 (Demo Panel), F007 (Documentation System), F013 (Documentation-Only Projects)

## Acceptance Criteria

### Project CRUD
- [ ] Create project with name, description, thumbnail
- [ ] Edit existing project details
- [ ] Delete project with confirmation prompt
- [ ] Changes reflect immediately for visitors
- [ ] Project list displays in admin dashboard

### Demo Package Upload
- [ ] Upload ZIP containing: `index.html`, assets, styles, `DEMO.md`
- [ ] Specify entry file (defaults to `index.html`)
- [ ] Validate ZIP structure on upload
- [ ] Replace existing demo package
- [ ] Demo becomes available after upload

### Project Documentation Upload
- [ ] Upload ZIP containing multiple `.md` files
- [ ] Replace existing project documentation
- [ ] Validate ZIP contains at least one `.md` file
- [ ] Documentation becomes queryable after upload

### Validation
- [ ] Project name is required
- [ ] Demo package must contain `index.html`
- [ ] Demo package must contain `DEMO.md`
- [ ] Appropriate error messages for invalid uploads

## Notes

- Demo package and project docs are separate uploads
- A project can have docs without a demo (see F013)
- A project should not have a demo without docs (DEMO.md is required)
- Consider file size limits for uploads
- Consider supported file types within demo package (html, css, js, images)
