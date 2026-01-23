# Feature Specifications

## F1: LLM Chat Interface

### Description
A conversational interface occupying the left panel where visitors interact with an AI assistant.

### Requirements

| ID | Requirement | Priority |
|----|-------------|----------|
| F1.1 | Chat window displays in left panel | Must |
| F1.2 | Message input field at bottom of chat | Must |
| F1.3 | Streaming response display (tokens appear as generated) | Must |
| F1.4 | Greeting message sent automatically on first load | Must |
| F1.5 | Greeting runs in parallel with project list display | Must |
| F1.6 | Context shrinking triggered at 20k tokens | Must |
| F1.7 | Subtle indicator shown when context shrinking occurs | Must |
| F1.8 | Conversation continues seamlessly after shrinking | Must |
| F1.9 | Message history persists during session | Must |

### Acceptance Criteria
- [ ] Chat panel renders correctly on all supported viewports
- [ ] User can type and send messages
- [ ] LLM responses stream in real-time
- [ ] Greeting appears without user prompt
- [ ] Context shrinking is transparent to user experience

---

## F2: Project Demo Panel

### Description
The right panel area that displays either the project selection list or an interactive demo of the selected project.

### Requirements

| ID | Requirement | Priority |
|----|-------------|----------|
| F2.1 | Panel occupies right side of two-panel layout | Must |
| F2.2 | Initially displays project list (cards/tiles) | Must |
| F2.3 | Loads selected project demo (static HTML/CSS) | Must |
| F2.4 | Supports navigation between demo subpages/states | Must |
| F2.5 | Demo renders in sandboxed context | Must |
| F2.6 | No JavaScript execution required (optional for animations) | Must |
| F2.7 | No external backend calls from demos | Must |

### Acceptance Criteria
- [ ] Project list displays all available projects
- [ ] Clicking a project loads its demo
- [ ] Demo HTML renders correctly
- [ ] Navigation within demo works
- [ ] Demo cannot access parent window or make external calls

---

## F3: Bidirectional Communication

### Description
Two-way communication between the LLM and the demo panel, enabling contextual awareness and remote control.

### Requirements

| ID | Requirement | Priority |
|----|-------------|----------|
| F3.1 | User click events in demo forwarded to LLM as context | Must |
| F3.2 | User navigation events in demo forwarded to LLM | Must |
| F3.3 | LLM can invoke tools to navigate demo | Must |
| F3.4 | LLM can query current demo state | Must |
| F3.5 | Pulsating circle indicator before LLM-triggered actions | Must |
| F3.6 | Indicator displays for 1 second before action executes | Must |
| F3.7 | Indicator appears at target click coordinates | Must |

### Acceptance Criteria
- [ ] LLM receives context about user demo interactions
- [ ] LLM can successfully navigate demo pages
- [ ] Visual indicator appears before LLM actions
- [ ] 1-second delay is consistent
- [ ] Actions execute correctly after indicator

---

## F4: Project Selection

### Description
Mechanism for selecting which project demo to display.

### Requirements

| ID | Requirement | Priority |
|----|-------------|----------|
| F4.1 | Project list shown on initial page load | Must |
| F4.2 | Selection via clicking in project list | Must |
| F4.3 | Selection via asking LLM (conversational) | Must |
| F4.4 | Animation: list slides right and minimizes | Must |
| F4.5 | Minimized list serves as visual breadcrumb | Must |
| F4.6 | Ability to return to full project list | Must |
| F4.7 | Switching between projects supported | Must |

### Acceptance Criteria
- [ ] Project list visible on first load
- [ ] Click selection works immediately
- [ ] LLM can select projects via tool
- [ ] Slide animation executes smoothly
- [ ] Minimized state allows project switching
- [ ] User can expand back to full list

---

## F5: Slug System

### Description
Tracking system using unique URL slugs with configurable access limits.

### Requirements

| ID | Requirement | Priority |
|----|-------------|----------|
| F5.1 | Each slug is a unique identifier | Must |
| F5.2 | Slug URL provides access to same portfolio content | Must |
| F5.3 | Configurable entry limit per slug | Must |
| F5.4 | Entry counter tracks visits per slug | Must |
| F5.5 | Counter visible in admin view | Must |
| F5.6 | Graceful block message when limit exhausted | Must |
| F5.7 | Blocked page shows friendly expiration message | Must |
| F5.8 | Optional contact information on block page | Should |

### Acceptance Criteria
- [ ] Unique slugs can be created
- [ ] Same content accessible via different slugs
- [ ] Entry limits enforced correctly
- [ ] Counter increments on each visit
- [ ] Admin can view remaining entries
- [ ] Exhausted slugs show graceful message

---

## F6: LLM Model Selection

### Description
Admin ability to configure which LLM model powers the chat interface.

### Requirements

| ID | Requirement | Priority |
|----|-------------|----------|
| F6.1 | Admin can select LLM model from supported list | Must |
| F6.2 | Cost control mechanism available | Must |
| F6.3 | Support for GitHub Copilot integration | Must |
| F6.4 | Support for OpenCode ZEN (low-cost) | Must |
| F6.5 | Model change takes effect for new sessions | Must |

### Acceptance Criteria
- [ ] Model selection UI in admin panel
- [ ] Selected model persists in configuration
- [ ] New visitor sessions use configured model
- [ ] Cost-related information visible to admin

---

## F7: Admin Panel

### Description
Administrative interface for managing all aspects of the portfolio.

### Requirements

| ID | Requirement | Priority |
|----|-------------|----------|
| F7.1 | HTTPS password authentication | Must |
| F7.2 | Single admin account | Must |
| F7.3 | Session-based authentication after login | Must |
| F7.4 | Project CRUD operations | Must |
| F7.5 | Demo file upload (HTML/CSS bundles) | Must |
| F7.6 | Project documentation upload | Must |
| F7.7 | Demo documentation upload (separate from project docs) | Must |
| F7.8 | Slug management with entry limits | Must |
| F7.9 | LLM model configuration | Must |
| F7.10 | Visitor experience preview | Should |

### Acceptance Criteria
- [ ] Admin can log in with password over HTTPS
- [ ] Session persists across page loads
- [ ] All CRUD operations work for projects
- [ ] Files upload and store correctly
- [ ] Both document types uploadable separately
- [ ] Slugs created with configurable limits
- [ ] Model selection persists
- [ ] Preview mode shows visitor perspective

---

## F8: Documentation Query System

### Description
System for the LLM to access uploaded documentation when discussing projects.

### Requirements

| ID | Requirement | Priority |
|----|-------------|----------|
| F8.1 | Two document types per project supported | Must |
| F8.2 | Project documentation: describes real project | Must |
| F8.3 | Demo documentation: describes demo capabilities/limits | Must |
| F8.4 | LLM queries documents live during conversation | Must |
| F8.5 | Documents pre-baked and uploaded via admin | Must |
| F8.6 | Query returns relevant excerpts | Must |
| F8.7 | Demo docs include LLM interaction hints | Must |

### Acceptance Criteria
- [ ] Both document types uploadable per project
- [ ] LLM can query project documentation
- [ ] LLM can query demo documentation
- [ ] Queries return relevant content
- [ ] LLM uses docs to inform responses
