# Admin Panel

## Authentication

### Access Method

- Admin panel located at root path (`/`)
- HTTPS required for all admin operations
- Single admin account (no multi-user support)

### Login Flow

```
┌─────────────────────────────────────────┐
│            Admin Login                   │
├─────────────────────────────────────────┤
│                                          │
│  ┌────────────────────────────────────┐  │
│  │ Password: [••••••••••••••]         │  │
│  └────────────────────────────────────┘  │
│                                          │
│           [ Login ]                      │
│                                          │
│  Forgot password? Contact system admin   │
│                                          │
└─────────────────────────────────────────┘
```

### Session Management

- Session created after successful login
- Session persists across page loads
- Configurable session timeout
- Logout clears session

### Security Requirements

| Requirement | Implementation |
|-------------|----------------|
| Password storage | Hashed (bcrypt or similar) |
| Transport | HTTPS only |
| Brute force protection | Rate limiting on login attempts |
| Session security | Secure, HttpOnly cookies |

---

## Dashboard

### Overview Display

The dashboard provides a quick view of portfolio status:

```
┌─────────────────────────────────────────────────────────────────┐
│  Admin Dashboard                                    [ Logout ]   │
├─────────────────────────────────────────────────────────────────┤
│                                                                  │
│  ┌──────────────────┐  ┌──────────────────┐  ┌────────────────┐ │
│  │   3 Projects     │  │   5 Active Slugs │  │  Model: Copilot│ │
│  │   2 with demos   │  │   142 total uses │  │                │ │
│  └──────────────────┘  └──────────────────┘  └────────────────┘ │
│                                                                  │
│  Recent Slug Activity                                            │
│  ┌─────────────────────────────────────────────────────────────┐│
│  │ Slug              │ Used    │ Remaining │ Status            ││
│  ├───────────────────┼─────────┼───────────┼───────────────────┤│
│  │ company-x-jan     │ 45/50   │ 5         │ ⚠️ Low            ││
│  │ recruiter-abc     │ 12/100  │ 88        │ ✓ Active          ││
│  │ conference-2024   │ 85/100  │ 15        │ ⚠️ Low            ││
│  └─────────────────────────────────────────────────────────────┘│
│                                                                  │
│  Quick Actions                                                   │
│  [ + New Project ]  [ + New Slug ]  [ Preview Portfolio ]        │
│                                                                  │
└─────────────────────────────────────────────────────────────────┘
```

### Quick Access

- Direct links to project management
- Slug creation shortcut
- Preview mode access

---

## Project Management

### Project List View

```
┌─────────────────────────────────────────────────────────────────┐
│  Projects                                      [ + New Project ] │
├─────────────────────────────────────────────────────────────────┤
│                                                                  │
│  ┌─────────────────────────────────────────────────────────────┐│
│  │ 🖼️ E-Commerce Platform                                       ││
│  │ Full-featured online store with inventory management         ││
│  │ Demo: ✓ Uploaded  │  Docs: 3 files  │  Demo Docs: 1 file    ││
│  │ [ Edit ] [ Manage Demo ] [ Manage Docs ] [ Delete ]          ││
│  └─────────────────────────────────────────────────────────────┘│
│                                                                  │
│  ┌─────────────────────────────────────────────────────────────┐│
│  │ 🖼️ Task Manager                                              ││
│  │ Collaborative task tracking application                      ││
│  │ Demo: ✓ Uploaded  │  Docs: 2 files  │  Demo Docs: 1 file    ││
│  │ [ Edit ] [ Manage Demo ] [ Manage Docs ] [ Delete ]          ││
│  └─────────────────────────────────────────────────────────────┘│
│                                                                  │
└─────────────────────────────────────────────────────────────────┘
```

### Create/Edit Project

```
┌─────────────────────────────────────────────────────────────────┐
│  Create New Project                                              │
├─────────────────────────────────────────────────────────────────┤
│                                                                  │
│  Name *                                                          │
│  ┌─────────────────────────────────────────────────────────────┐│
│  │ E-Commerce Platform                                          ││
│  └─────────────────────────────────────────────────────────────┘│
│                                                                  │
│  Description *                                                   │
│  ┌─────────────────────────────────────────────────────────────┐│
│  │ Full-featured online store with inventory management,        ││
│  │ payment processing, and order tracking.                      ││
│  │                                                              ││
│  └─────────────────────────────────────────────────────────────┘│
│                                                                  │
│  Thumbnail                                                       │
│  [ Choose File ] thumbnail.png                                   │
│                                                                  │
│                              [ Cancel ]  [ Save Project ]        │
│                                                                  │
└─────────────────────────────────────────────────────────────────┘
```

### Delete Confirmation

```
┌─────────────────────────────────────────────┐
│  Delete Project?                             │
├─────────────────────────────────────────────┤
│                                              │
│  Are you sure you want to delete             │
│  "E-Commerce Platform"?                      │
│                                              │
│  This will also delete:                      │
│  • Demo files                                │
│  • Project documentation                     │
│  • Demo documentation                        │
│                                              │
│  This action cannot be undone.               │
│                                              │
│           [ Cancel ]  [ Delete ]             │
│                                              │
└─────────────────────────────────────────────┘
```

---

## Demo File Management

### Upload Interface

```
┌─────────────────────────────────────────────────────────────────┐
│  Manage Demo: E-Commerce Platform                                │
├─────────────────────────────────────────────────────────────────┤
│                                                                  │
│  Current Demo Status: ✓ Uploaded                                 │
│  Entry Page: index.html                                          │
│  Files: 12 files, 245 KB total                                   │
│                                                                  │
│  ─────────────────────────────────────────────────────────────── │
│                                                                  │
│  Upload New Demo                                                 │
│                                                                  │
│  ┌─────────────────────────────────────────────────────────────┐│
│  │                                                              ││
│  │     Drag & drop ZIP file here                                ││
│  │              or                                              ││
│  │         [ Browse Files ]                                     ││
│  │                                                              ││
│  └─────────────────────────────────────────────────────────────┘│
│                                                                  │
│  ⚠️ Uploading will replace the existing demo                     │
│                                                                  │
│  Requirements:                                                   │
│  • ZIP must contain index.html at root                           │
│  • Maximum size: 10 MB                                           │
│  • No external dependencies                                      │
│                                                                  │
│                                           [ Upload Demo ]        │
│                                                                  │
└─────────────────────────────────────────────────────────────────┘
```

### File Browser (Optional)

After upload, optionally show file structure:

```
Demo Files
├── 📄 index.html (entry)
├── 📁 styles/
│   ├── 📄 main.css
│   └── 📄 components.css
├── 📁 pages/
│   ├── 📄 features.html
│   └── 📄 pricing.html
└── 📁 images/
    └── 📄 logo.png
```

---

## Documentation Management

### Two Document Types

```
┌─────────────────────────────────────────────────────────────────┐
│  Manage Documentation: E-Commerce Platform                       │
├─────────────────────────────────────────────────────────────────┤
│                                                                  │
│  ┌─────────────────────────────┐  ┌───────────────────────────┐ │
│  │  Project Documentation      │  │  Demo Documentation       │ │
│  │  (About the real project)   │  │  (About the demo)         │ │
│  ├─────────────────────────────┤  ├───────────────────────────┤ │
│  │                             │  │                           │ │
│  │  📄 overview.md             │  │  📄 demo-guide.md         │ │
│  │  📄 technical-specs.md      │  │                           │ │
│  │  📄 api-reference.md        │  │                           │ │
│  │                             │  │                           │ │
│  │  [ + Add Document ]         │  │  [ + Add Document ]       │ │
│  │                             │  │                           │ │
│  └─────────────────────────────┘  └───────────────────────────┘ │
│                                                                  │
└─────────────────────────────────────────────────────────────────┘
```

### Document Upload

```
┌─────────────────────────────────────────────────────────────────┐
│  Add Project Document                                            │
├─────────────────────────────────────────────────────────────────┤
│                                                                  │
│  Document Type                                                   │
│  ○ Overview    ○ Technical    ○ API Reference    ○ Other        │
│                                                                  │
│  File                                                            │
│  [ Choose File ] technical-specs.md                              │
│                                                                  │
│  Or paste content directly:                                      │
│  ┌─────────────────────────────────────────────────────────────┐│
│  │ # Technical Specifications                                   ││
│  │                                                              ││
│  │ ## Architecture                                              ││
│  │ The application follows a microservices architecture...      ││
│  │                                                              ││
│  └─────────────────────────────────────────────────────────────┘│
│                                                                  │
│                              [ Cancel ]  [ Save Document ]       │
│                                                                  │
└─────────────────────────────────────────────────────────────────┘
```

---

## Slug Management

### Slug List

```
┌─────────────────────────────────────────────────────────────────┐
│  Slug Management                                   [ + New Slug ]│
├─────────────────────────────────────────────────────────────────┤
│                                                                  │
│  ┌─────────────────────────────────────────────────────────────┐│
│  │ Slug              │ Limit │ Used │ Remaining│ Status│Actions││
│  ├───────────────────┼───────┼──────┼──────────┼───────┼───────┤│
│  │ company-x-jan     │ 50    │ 45   │ 5        │Active │ ⚙️ 🗑️ ││
│  │ recruiter-abc     │ 100   │ 12   │ 88       │Active │ ⚙️ 🗑️ ││
│  │ conference-2024   │ 100   │ 100  │ 0        │Exhaust│ ⚙️ 🗑️ ││
│  │ old-link          │ 50    │ 23   │ 27       │Inactive│ ⚙️ 🗑️ ││
│  └─────────────────────────────────────────────────────────────┘│
│                                                                  │
│  Legend: ⚙️ Edit  🗑️ Delete                                      │
│                                                                  │
└─────────────────────────────────────────────────────────────────┘
```

### Create Slug

```
┌─────────────────────────────────────────────────────────────────┐
│  Create New Slug                                                 │
├─────────────────────────────────────────────────────────────────┤
│                                                                  │
│  Slug Value *                                                    │
│  ┌─────────────────────────────────────────────────────────────┐│
│  │ new-company-feb-2024                                         ││
│  └─────────────────────────────────────────────────────────────┘│
│  URL will be: https://portfolio.example.com/new-company-feb-2024│
│                                                                  │
│  Entry Limit *                                                   │
│  ┌─────────────────────────────────────────────────────────────┐│
│  │ 50                                                           ││
│  └─────────────────────────────────────────────────────────────┘│
│  Maximum number of times this link can be used                   │
│                                                                  │
│                              [ Cancel ]  [ Create Slug ]         │
│                                                                  │
└─────────────────────────────────────────────────────────────────┘
```

### Edit Slug

Options available:
- Adjust entry limit (increase or decrease)
- Activate/deactivate slug
- Reset entry counter (optional, with confirmation)

---

## Configuration

### LLM Model Selection

```
┌─────────────────────────────────────────────────────────────────┐
│  Configuration                                                   │
├─────────────────────────────────────────────────────────────────┤
│                                                                  │
│  LLM Model                                                       │
│  ┌─────────────────────────────────────────────────────────────┐│
│  │ ▼ GitHub Copilot                                             ││
│  ├─────────────────────────────────────────────────────────────┤│
│  │   GitHub Copilot                                             ││
│  │   OpenCode ZEN (Low Cost)                                    ││
│  └─────────────────────────────────────────────────────────────┘│
│                                                                  │
│  Current: GitHub Copilot                                         │
│  Note: Changes apply to new visitor sessions                     │
│                                                                  │
│  ─────────────────────────────────────────────────────────────── │
│                                                                  │
│  Greeting Message                                                │
│  ┌─────────────────────────────────────────────────────────────┐│
│  │ Welcome! I'm here to help you explore this portfolio.        ││
│  │ Feel free to browse the projects on the right, or ask me     ││
│  │ anything about the work showcased here.                      ││
│  └─────────────────────────────────────────────────────────────┘│
│  Leave empty for dynamic greeting                                │
│                                                                  │
│                                        [ Save Configuration ]    │
│                                                                  │
└─────────────────────────────────────────────────────────────────┘
```

### Preview Mode

```
┌─────────────────────────────────────────────────────────────────┐
│  Preview Portfolio                                               │
├─────────────────────────────────────────────────────────────────┤
│                                                                  │
│  Preview the portfolio as visitors see it.                       │
│                                                                  │
│  • Uses the current configuration                                │
│  • Does not consume slug entries                                 │
│  • Shows "Preview Mode" indicator                                │
│                                                                  │
│                              [ Launch Preview ]                  │
│                                                                  │
└─────────────────────────────────────────────────────────────────┘
```

Preview opens in new tab with visitor-facing layout and a "Preview Mode" banner.
