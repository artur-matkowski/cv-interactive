# Feature Roadmap

## Phase 0: Walking Skeleton

See [walking-skeleton.md](walking-skeleton.md)

**Deliverable:** Server runs, routes respond, two-panel layout renders, smoke test passes.

---

## Phase 1: Core Features

| Order | Feature | Rationale |
|-------|---------|-----------|
| 1 | [F008 - Admin Authentication](features/F008-admin-authentication.md) | Enables all admin operations |
| 2 | [F009 - Project Management](features/F009-project-management.md) | Enables content creation (CRUD + uploads) |
| 3 | [F007 - Documentation System](features/F007-documentation-system.md) | Enables doc uploads + LLM queries |
| 4 | [F001 - Slug Access System](features/F001-slug-access-system.md) | Enables visitor routing + entry limits |
| 5 | [F003 - Demo Panel](features/F003-demo-panel.md) | Renders uploaded demos, captures events |
| 6 | [F004 - Chat Interface](features/F004-chat-interface.md) | Messaging + streaming responses |

**End of Phase 1:** Admin can log in, create projects, upload demos and docs. Visitors can access via slug, view demo, and chat with LLM.

---

## Phase 2: Must Features (Enhanced Experience)

| Order | Feature | Dependencies |
|-------|---------|--------------|
| 1 | [F010 - Slug Management](features/F010-slug-management.md) | F008, F001 |
| 2 | [F002 - Project List Display](features/F002-project-list-display.md) | F003 |
| 3 | [F013 - Documentation-Only Projects](features/F013-documentation-only-projects.md) | F009 |
| 4 | [F005 - LLM Proactive Behavior](features/F005-llm-proactive-behavior.md) | F004, F003 |
| 5 | [F006 - LLM Demo Control](features/F006-llm-demo-control.md) | F004, F003 |
| 6 | F004+ Context Shrinking | F004 |
| 7 | F001+ Full Slug Analytics | F001, F010 |

**End of Phase 2:** Full visitor experience with proactive LLM, guided walkthroughs, proper UI, and comprehensive admin analytics.

---

## Phase 3: Optional Features

| Feature | Notes |
|---------|-------|
| [F011 - LLM Configuration](features/F011-llm-configuration.md) | Add when supporting multiple providers |
| [F012 - Admin Preview](features/F012-admin-preview.md) | Add when testing flow becomes cumbersome |

---

## Visual Roadmap

```
Walking Skeleton
      |
      v
+-----------------------------------------------------------+
| PHASE 1: Core                                             |
| F008 Auth -> F009 Projects -> F007 Docs -> F001 Slugs     |
|           -> F003 Demo -> F004 Chat                       |
+-----------------------------------------------------------+
      |
      v
+-----------------------------------------------------------+
| PHASE 2: Must                                             |
| F010 Slug Mgmt -> F002 Project List -> F013 Doc-Only      |
| F005 Proactive LLM -> F006 Demo Control                   |
| F004+ Context Shrink -> F001+ Analytics                   |
+-----------------------------------------------------------+
      |
      v
+-----------------------------------------------------------+
| PHASE 3: Optional                                         |
| F011 LLM Config, F012 Admin Preview                       |
+-----------------------------------------------------------+
```

---

## Iteration Notes

- Each feature should be fully functional before moving to the next
- Core features establish the MVP
- Must features create the differentiated experience
- Optional features add polish and flexibility
