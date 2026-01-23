# LLM Integration

## LLM Middleware ("Semi Code-Assistant")

### Purpose

The LLM Middleware serves as the bridge between the chat interface and the LLM provider. It handles:

- Message routing and formatting
- Tool/function calling execution
- Context management and token tracking
- User action injection from demo interactions

### Architecture Position

```
┌─────────────┐     ┌──────────────────┐     ┌──────────────┐
│ Chat        │────>│ LLM Middleware   │────>│ LLM Provider │
│ Interface   │<────│                  │<────│ (API)        │
└─────────────┘     └──────────────────┘     └──────────────┘
                            │
                            ▼
                    ┌──────────────────┐
                    │ Demo Controller  │
                    │ Document Store   │
                    └──────────────────┘
```

---

## Available Tools

### navigate_demo

Navigates the demo panel to a specified page or state.

**Input:**
```
{
  "target": string  // Target page path or state identifier
}
```

**Behavior:**
1. Triggers pulsating circle indicator at target location
2. Waits 1 second for visual feedback
3. Executes navigation to target

**Output:**
```
{
  "success": boolean,
  "new_state": string,      // New page/state identifier
  "error": string | null    // Error message if failed
}
```

**Example:**
```
Input:  { "target": "features.html" }
Output: { "success": true, "new_state": "features.html", "error": null }
```

---

### get_demo_state

Returns the current state of the demo panel.

**Input:**
```
{}  // No parameters required
```

**Output:**
```
{
  "project_id": string,           // Currently selected project
  "current_page": string,         // Current HTML page/state
  "available_navigations": [      // Clickable elements/links
    {
      "element": string,          // Element identifier
      "target": string,           // Navigation target
      "label": string             // Display text
    }
  ]
}
```

**Example:**
```
Output: {
  "project_id": "proj-123",
  "current_page": "index.html",
  "available_navigations": [
    { "element": "nav-features", "target": "features.html", "label": "Features" },
    { "element": "nav-pricing", "target": "pricing.html", "label": "Pricing" }
  ]
}
```

---

### query_project_docs

Searches project documentation for relevant information.

**Input:**
```
{
  "project_id": string,  // Target project
  "query": string        // Search query
}
```

**Output:**
```
{
  "excerpts": [
    {
      "filename": string,   // Source document
      "content": string,    // Relevant excerpt
      "relevance": float    // Relevance score (0-1)
    }
  ],
  "total_matches": number
}
```

**Example:**
```
Input:  { "project_id": "proj-123", "query": "authentication flow" }
Output: {
  "excerpts": [
    {
      "filename": "technical-overview.md",
      "content": "The authentication flow uses OAuth 2.0 with JWT tokens...",
      "relevance": 0.92
    }
  ],
  "total_matches": 3
}
```

---

### query_demo_docs

Searches demo-specific documentation for interaction guidance.

**Input:**
```
{
  "project_id": string,  // Target project
  "query": string        // Search query
}
```

**Output:**
```
{
  "excerpts": [
    {
      "filename": string,   // Source document
      "content": string,    // Relevant excerpt
      "relevance": float    // Relevance score (0-1)
    }
  ],
  "interaction_hints": [    // Specific guidance for LLM
    string
  ]
}
```

**Example:**
```
Input:  { "project_id": "proj-123", "query": "login demo" }
Output: {
  "excerpts": [
    {
      "filename": "demo-guide.md",
      "content": "The login demo shows a simplified flow. Use credentials demo/demo...",
      "relevance": 0.88
    }
  ],
  "interaction_hints": [
    "Navigate to login.html first",
    "Demo credentials are pre-filled",
    "Success redirects to dashboard.html"
  ]
}
```

---

### list_projects

Returns all available projects with summaries.

**Input:**
```
{}  // No parameters required
```

**Output:**
```
{
  "projects": [
    {
      "id": string,
      "name": string,
      "description": string,
      "thumbnail": string | null,
      "has_demo": boolean
    }
  ]
}
```

**Example:**
```
Output: {
  "projects": [
    {
      "id": "proj-123",
      "name": "E-Commerce Platform",
      "description": "Full-featured online store with inventory management",
      "thumbnail": "/thumbnails/ecommerce.png",
      "has_demo": true
    },
    {
      "id": "proj-456",
      "name": "Task Manager",
      "description": "Collaborative task tracking application",
      "thumbnail": "/thumbnails/taskman.png",
      "has_demo": true
    }
  ]
}
```

---

### select_project

Changes the displayed project and loads its demo.

**Input:**
```
{
  "project_id": string  // Project to select
}
```

**Behavior:**
1. Triggers project list minimization animation
2. Loads selected project's demo
3. Updates demo state

**Output:**
```
{
  "success": boolean,
  "project": {
    "id": string,
    "name": string
  },
  "demo_state": {
    "current_page": string,
    "available_navigations": [...]
  },
  "error": string | null
}
```

---

## Context Injection

### User Actions from Demo

When users interact with the demo, their actions are captured and injected into the LLM context as system messages.

**Format:**
```
[USER_ACTION] Clicked on {element_description} in {page_name}
[USER_ACTION] Navigated to {page_name}
[USER_ACTION] Scrolled to {section} in {page_name}
```

**Examples:**
```
[USER_ACTION] Clicked on "Add to Cart" button in products.html
[USER_ACTION] Navigated to checkout.html
[USER_ACTION] Clicked on "Features" navigation link in index.html
```

### Injection Timing

- Actions are queued and batched if multiple occur rapidly
- Injected before the next user message is processed
- Included in the conversation context sent to LLM

---

## Context Management

### Token Tracking

The middleware maintains an approximate token count of the conversation:

```
┌─────────────────────────────────────────┐
│ Context Token Tracking                  │
├─────────────────────────────────────────┤
│ System prompt tokens:      ~500         │
│ Conversation tokens:       ~18,500      │
│ Injected context:          ~800         │
│ ─────────────────────────────────────── │
│ Total:                     ~19,800      │
│ Threshold:                 20,000       │
│ Status:                    APPROACHING  │
└─────────────────────────────────────────┘
```

### Shrinking Process

When token count reaches 20,000:

1. **Trigger summarization**: Send conversation to LLM for summarization
2. **Create summary**: Compress conversation history into key points
3. **Replace context**: Swap full history with summary
4. **Signal UI**: Send indicator event to chat interface
5. **Continue**: Resume conversation with compressed context

### Summary Format

```
[CONTEXT SUMMARY]
- Visitor is exploring the E-Commerce Platform project
- Discussed: product catalog, search functionality, checkout flow
- Demonstrated: product listing page, cart operations
- Current state: viewing checkout.html
- Visitor interested in: payment integration details
[END SUMMARY]
```

### UI Indicator

- Subtle icon or brief toast notification
- Appears momentarily when shrinking occurs
- Does not interrupt conversation flow
- Example: small "context refreshed" indicator

---

## Greeting Flow

### Trigger

- Automatically initiated on page load
- Before any user input
- Runs in parallel with project list display

### Process

1. Check for configured greeting template in AdminConfig
2. If template exists, use as base for LLM prompt
3. Generate contextual greeting via LLM
4. Stream greeting to chat interface

### Greeting Context

The greeting LLM call includes:
- List of available projects
- Current date/time (for contextual references)
- Any custom instructions from admin

### Example Greeting

```
Hello! Welcome to [Owner's] portfolio. I'm here to help you explore
some interesting projects. You can browse the project list on the right,
or just ask me about anything that catches your eye.

Would you like me to give you a quick overview, or is there something
specific you're looking for?
```

---

## Error Handling

### Tool Execution Errors

| Error Type | Handling | User-Facing Message |
|------------|----------|---------------------|
| Invalid project_id | Return error in tool result | LLM explains project not found |
| Navigation target not found | Return error with available targets | LLM suggests valid options |
| Document query fails | Return empty results | LLM acknowledges limited info |
| Demo not loaded | Return current state as "no_demo" | LLM offers to help select project |

### Provider Errors

| Error Type | Handling |
|------------|----------|
| Rate limit | Queue and retry with backoff |
| Timeout | Retry once, then show error message |
| Auth failure | Log error, show generic error to user |
| Model unavailable | Fall back to configured backup or show error |
