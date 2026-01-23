# User Stories

## Visitor Stories

### VS-01: Access Portfolio via Shared Link
**As a** visitor
**I want to** access the portfolio via a shared link
**So that** I can explore the owner's work

**Acceptance Criteria:**
- Given a valid slug URL, the portfolio loads successfully
- The two-panel layout displays correctly
- No authentication is required for visitor access
- The slug is tracked for analytics

---

### VS-02: See Project List on First Load
**As a** visitor
**I want to** see a project list on first load
**So that** I can choose what interests me

**Acceptance Criteria:**
- Project list appears in the right panel immediately on load
- Each project shows name, description, and thumbnail
- Projects are clearly clickable/selectable
- List is visually organized (cards, tiles, or similar)

---

### VS-03: Receive LLM Greeting
**As a** visitor
**I want to** receive a greeting from the LLM chat while browsing projects
**So that** I know the chat is available and feel welcomed

**Acceptance Criteria:**
- Greeting message appears automatically without user input
- Greeting streams in while project list is visible
- Greeting is contextual and inviting
- User can ignore greeting and continue browsing

---

### VS-04: Select Project to View Demo
**As a** visitor
**I want to** select a project to see its interactive demo
**So that** I can experience the project firsthand

**Acceptance Criteria:**
- Clicking a project in the list selects it
- Selection triggers slide animation (list minimizes)
- Selected project's demo loads in the right panel
- Demo is interactive and navigable

---

### VS-05: Chat About Displayed Project
**As a** visitor
**I want to** chat with the LLM about the displayed project
**So that** I can learn more details and ask questions

**Acceptance Criteria:**
- LLM responds with project-specific information
- Responses reference the actual demo being shown
- LLM can answer technical and conceptual questions
- Conversation feels natural and informative

---

### VS-06: Request LLM Demo Walkthrough
**As a** visitor
**I want to** ask the LLM to walk me through a demo
**So that** I can see the project's features demonstrated

**Acceptance Criteria:**
- User can request a demo walkthrough via chat
- LLM navigates through demo pages/states
- LLM explains what it's showing during walkthrough
- Walkthrough pace allows user to follow along

---

### VS-07: See Visual Feedback for LLM Actions
**As a** visitor
**I want to** see visual feedback when LLM is about to interact with the demo
**So that** I understand what's happening and don't feel confused

**Acceptance Criteria:**
- Pulsating circle appears before LLM-triggered actions
- Circle appears at the target location
- Circle is visible for 1 second before action
- Visual feedback is clear but not distracting

---

### VS-08: Navigate Within Demo
**As a** visitor
**I want to** navigate within a demo to explore different states
**So that** I can explore features at my own pace

**Acceptance Criteria:**
- Demo supports multiple pages/states
- User can click links/buttons to navigate
- Navigation events are captured (for LLM context)
- Current state is trackable

---

### VS-09: Switch Between Projects
**As a** visitor
**I want to** switch between projects during my session
**So that** I can compare or explore multiple works

**Acceptance Criteria:**
- Minimized project list allows re-selection
- User can return to full project list
- Switching projects loads the new demo
- Previous conversation context remains (if relevant)

---

### VS-10: Graceful Link Expiration Message
**As a** visitor
**I want to** see a graceful message if the link has expired
**So that** I understand why I cannot access the content

**Acceptance Criteria:**
- Friendly message explains the link has expired
- No access to portfolio content when expired
- Page is clean and professional
- Optional contact information for the owner

---

## Admin Stories

### AS-01: Secure Login
**As an** admin
**I want to** log in securely to manage my portfolio
**So that** only I can make changes

**Acceptance Criteria:**
- Login requires password over HTTPS
- Failed attempts are handled gracefully
- Session persists after successful login
- Logout functionality available

---

### AS-02: Manage Projects
**As an** admin
**I want to** create, edit, and delete projects
**So that** I can keep my portfolio current

**Acceptance Criteria:**
- Create project with name, description, thumbnail
- Edit existing project details
- Delete project with confirmation prompt
- Changes reflect immediately for visitors

---

### AS-03: Upload Demo Files
**As an** admin
**I want to** upload demo files (HTML/CSS) for each project
**So that** visitors can interact with my work

**Acceptance Criteria:**
- Upload individual files or ZIP bundles
- Specify entry HTML file
- Replace existing demo files
- Demo becomes available after upload

---

### AS-04: Upload Project Documentation
**As an** admin
**I want to** upload project documentation that the LLM will reference
**So that** the assistant can accurately discuss my projects

**Acceptance Criteria:**
- Upload documentation files per project
- Multiple documents supported
- Documents searchable by LLM
- Can update/replace documents

---

### AS-05: Upload Demo Documentation
**As an** admin
**I want to** upload demo-specific docs so LLM knows demo limitations
**So that** the assistant sets appropriate expectations

**Acceptance Criteria:**
- Separate upload from project documentation
- Documents describe demo capabilities and limits
- Include interaction hints for LLM
- LLM uses these docs when guiding demo interactions

---

### AS-06: Create Tracking Slugs
**As an** admin
**I want to** create tracking slugs with configurable entry limits
**So that** I can share unique links with controlled access

**Acceptance Criteria:**
- Create new slug with custom value
- Set entry limit per slug
- Slug becomes active immediately
- Invalid/duplicate slugs rejected

---

### AS-07: Monitor Slug Usage
**As an** admin
**I want to** see remaining entries for each slug
**So that** I can track which links are being used

**Acceptance Criteria:**
- Dashboard shows all slugs
- Each slug displays limit and remaining entries
- Visual indication when slugs near exhaustion
- Historical usage data (optional)

---

### AS-08: Configure LLM Model
**As an** admin
**I want to** select which LLM model powers the chat
**So that** I can balance cost and capability

**Acceptance Criteria:**
- Dropdown/selection of supported models
- Cost information visible
- Selection persists in configuration
- New sessions use selected model

---

### AS-09: Preview Visitor Experience
**As an** admin
**I want to** preview how visitors see the portfolio
**So that** I can verify the experience before sharing

**Acceptance Criteria:**
- Preview mode shows visitor view
- Uses same layout and functionality
- Does not consume slug entries
- Clearly marked as preview mode
