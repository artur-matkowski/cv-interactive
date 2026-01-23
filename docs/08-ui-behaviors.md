# UI Behaviors

## Initial Load (Visitor)

### Sequence

```
┌─────────────────────────────────────────────────────────────────┐
│                        Initial Load Flow                         │
├─────────────────────────────────────────────────────────────────┤
│                                                                  │
│  1. Page request with slug                                       │
│     └─► Validate slug (check exists, not exhausted)              │
│         └─► If invalid: Show expiration message                  │
│         └─► If valid: Increment counter, continue                │
│                                                                  │
│  2. Render two-panel layout                                      │
│     ┌────────────────────┬─────────────────────────┐             │
│     │   Chat Panel       │   Demo Panel            │             │
│     │   (initializing)   │   (loading projects)    │             │
│     └────────────────────┴─────────────────────────┘             │
│                                                                  │
│  3. Parallel initialization                                      │
│     ├─► Load project list → Display in Demo Panel                │
│     └─► Request LLM greeting → Stream to Chat Panel              │
│                                                                  │
│  4. Ready state                                                  │
│     ┌────────────────────┬─────────────────────────┐             │
│     │   Greeting message │   Project list visible  │             │
│     │   displayed        │   (clickable cards)     │             │
│     └────────────────────┴─────────────────────────┘             │
│                                                                  │
└─────────────────────────────────────────────────────────────────┘
```

### Visual State Progression

**State 1: Loading**
```
┌─────────────────────────────┬───────────────────────────────────┐
│                             │                                   │
│     [Loading spinner]       │       [Loading spinner]           │
│                             │                                   │
└─────────────────────────────┴───────────────────────────────────┘
```

**State 2: Content Appearing**
```
┌─────────────────────────────┬───────────────────────────────────┐
│                             │   ┌─────────┐  ┌─────────┐        │
│  Hello! Welcome to...       │   │Project 1│  │Project 2│        │
│  █ (streaming)              │   └─────────┘  └─────────┘        │
│                             │   ┌─────────┐  ┌─────────┐        │
│                             │   │Project 3│  │Project 4│        │
│                             │   └─────────┘  └─────────┘        │
│                             │                                   │
│  ┌───────────────────────┐  │                                   │
│  │ Type a message...     │  │                                   │
│  └───────────────────────┘  │                                   │
└─────────────────────────────┴───────────────────────────────────┘
```

---

## Project Selection

### Selection Methods

| Method | Trigger | Handling |
|--------|---------|----------|
| Click | User clicks project card | Immediate selection |
| Chat | User asks LLM (e.g., "show me the e-commerce project") | LLM calls `select_project` tool |

### Animation Sequence

**Step 1: Selection initiated**
```
User clicks project OR LLM calls select_project
```

**Step 2: List begins slide animation**
```
┌─────────────────────────────┬───────────────────────────────────┐
│                             │ ←←←←←←←←←←←←←←←←←←←               │
│  [Chat conversation]        │   ┌─────────┐  ┌─────────┐        │
│                             │   │   ✓     │  │Project 2│  →→→   │
│                             │   └─────────┘  └─────────┘        │
│                             │                                   │
└─────────────────────────────┴───────────────────────────────────┘
```

**Step 3: List minimizes to breadcrumb**
```
┌─────────────────────────────┬───────────────────────────────────┐
│                             │ ┌──┐                              │
│  [Chat conversation]        │ │📋│  ┌─────────────────────────┐ │
│                             │ │  │  │                         │ │
│                             │ │  │  │    Selected Project     │ │
│                             │ │  │  │    Demo Content         │ │
│                             │ │  │  │                         │ │
│                             │ └──┘  └─────────────────────────┘ │
└─────────────────────────────┴───────────────────────────────────┘
  Minimized list (clickable)     Demo panel
```

### Minimized List Behavior

- Shows small icons/thumbnails of all projects
- Current project highlighted
- Click any icon to switch projects
- Click expand button to return to full list view

---

## LLM Demo Interaction

### Trigger Flow

```
┌─────────────────────────────────────────────────────────────────┐
│                    LLM Demo Interaction Flow                     │
├─────────────────────────────────────────────────────────────────┤
│                                                                  │
│  1. LLM decides to interact with demo                            │
│     (via navigate_demo or similar tool)                          │
│                                                                  │
│  2. System calculates target coordinates                         │
│                                                                  │
│  3. Pulsating circle appears at target                           │
│                                                                  │
│  4. Circle pulses for 1 second                                   │
│     └─► User sees where action will occur                        │
│                                                                  │
│  5. Action executes                                              │
│     └─► Navigation, click simulation, etc.                       │
│                                                                  │
│  6. Circle fades out                                             │
│                                                                  │
│  7. LLM continues explanation in chat                            │
│                                                                  │
└─────────────────────────────────────────────────────────────────┘
```

### Pulsating Indicator Visual

```
Frame 1 (0ms)           Frame 2 (250ms)         Frame 3 (500ms)
    ○                       ◎                       ○
  Small                   Expanded                Small

Frame 4 (750ms)         Frame 5 (1000ms)
    ◎                   [Action executes]
  Expanded              Circle fades
```

### Timing

| Phase | Duration |
|-------|----------|
| Circle appears | Instant |
| Pulse animation | 1000ms (2 full pulses) |
| Action execution | After pulse completes |
| Fade out | 200ms |

---

## Context Shrink Indicator

### Purpose

Inform user that conversation context has been summarized without disrupting flow.

### Visual Options

**Option A: Brief Toast**
```
┌─────────────────────────────┐
│                             │
│  [Chat messages...]         │
│                             │
│  ┌─────────────────────┐    │
│  │ 💬 Context refreshed│    │   ← Toast appears briefly
│  └─────────────────────┘    │
│                             │
│  [More chat messages...]    │
│                             │
└─────────────────────────────┘
```

**Option B: Inline Indicator**
```
┌─────────────────────────────┐
│                             │
│  [Earlier messages...]      │
│                             │
│  ─ ─ ─ ─ ─ ─ ─ ─ ─ ─ ─ ─   │   ← Subtle divider line
│                             │
│  [New messages continue]    │
│                             │
└─────────────────────────────┘
```

**Option C: Small Icon**
```
┌─────────────────────────────┐
│                             │
│  [Chat messages...]         │
│                    🔄       │   ← Small icon in corner
│                             │
└─────────────────────────────┘
```

### Behavior

- Appears momentarily (2-3 seconds)
- Does not require user action
- Does not block conversation
- Optional: Click to see "What happened?" tooltip

---

## Entry Limit Exhausted

### Display

When slug has reached its entry limit:

```
┌─────────────────────────────────────────────────────────────────┐
│                                                                  │
│                                                                  │
│                                                                  │
│                      🔒                                          │
│                                                                  │
│              This link has expired                               │
│                                                                  │
│    The shared link you're trying to access is no longer          │
│    available. This may happen when a link reaches its            │
│    usage limit.                                                  │
│                                                                  │
│                                                                  │
│    If you'd like to view this portfolio, please contact          │
│    the owner for a new link.                                     │
│                                                                  │
│                        [owner@email.com]  (optional)             │
│                                                                  │
│                                                                  │
│                                                                  │
└─────────────────────────────────────────────────────────────────┘
```

### Characteristics

- Full page display (no two-panel layout)
- Clean, professional appearance
- Friendly, non-technical language
- Optional contact information (configurable by admin)
- No access to any portfolio content

---

## State Transitions Summary

### Application States

```
┌──────────────────────────────────────────────────────────────────┐
│                                                                   │
│  ┌─────────┐    valid slug    ┌─────────────┐                    │
│  │ Loading │ ───────────────► │ Initialized │                    │
│  └─────────┘                  └─────────────┘                    │
│       │                             │                             │
│       │ invalid/exhausted           │ greeting + projects load    │
│       ▼                             ▼                             │
│  ┌─────────────┐              ┌─────────────┐                    │
│  │  Blocked    │              │   Ready     │                    │
│  │  (expired)  │              │ (browsing)  │                    │
│  └─────────────┘              └─────────────┘                    │
│                                     │                             │
│                                     │ select project              │
│                                     ▼                             │
│                               ┌─────────────┐                    │
│                               │   Viewing   │◄──────┐            │
│                               │   Demo      │       │            │
│                               └─────────────┘       │            │
│                                     │               │            │
│                                     │ select        │            │
│                                     │ different     │            │
│                                     │ project       │            │
│                                     └───────────────┘            │
│                                                                   │
└──────────────────────────────────────────────────────────────────┘
```

### Demo Panel States

| State | Display | User Actions |
|-------|---------|--------------|
| Project List (Full) | Grid/list of all projects | Click to select, scroll |
| Project List (Minimized) | Small icon strip | Click to select, expand |
| Demo View | Selected project HTML | Navigate, interact, click |

### Chat Panel States

| State | Display | User Actions |
|-------|---------|--------------|
| Initializing | Loading indicator | Wait |
| Greeting | Streaming greeting message | Watch, wait, or type |
| Conversing | Message history + input | Type, send, read |
| Processing | User message + loading | Wait for response |

---

## Responsive Behavior

### Breakpoints (Conceptual)

| Viewport | Layout |
|----------|--------|
| Desktop (>1024px) | Two-panel side-by-side |
| Tablet (768-1024px) | Two-panel, narrower panels |
| Mobile (<768px) | Stacked or tabbed panels |

### Mobile Considerations

- Chat and Demo may be separate tabs/views
- Swipe to switch between panels
- LLM demo interactions may need modified indicator
- Project list may be full-width
