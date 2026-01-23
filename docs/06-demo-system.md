# Demo System

## Demo Structure

### File Organization

Each project demo is a self-contained bundle of static files:

```
demo/
├── index.html          # Entry point (required)
├── styles/
│   ├── main.css
│   └── components.css
├── pages/
│   ├── features.html
│   ├── pricing.html
│   └── contact.html
├── images/
│   ├── logo.png
│   └── screenshots/
│       ├── dashboard.png
│       └── settings.png
└── assets/
    └── icons.svg
```

### Entry Point

- Every demo must have an `index.html` file
- This is the first page loaded when a project is selected
- Path configured via `Demo.entry_html_path`

### Navigation

- Pages link to each other using relative paths
- Example: `<a href="pages/features.html">Features</a>`
- All navigation stays within the demo sandbox

### Styling

- CSS can be external files or inline styles
- External stylesheets use relative paths
- No external CDN dependencies allowed

### JavaScript (Optional)

- JavaScript execution is optional
- Useful for animations, transitions, interactive elements
- Cannot make external API calls
- Cannot access parent window

---

## Demo States

### State Definition

Each HTML page represents one state of the demo:

```
┌─────────────────────────────────────────────────────────────┐
│                      Demo States                             │
├─────────────────────────────────────────────────────────────┤
│                                                              │
│  index.html ──────► features.html ──────► feature-detail.html│
│       │                   │                                  │
│       │                   ▼                                  │
│       │             pricing.html                             │
│       │                   │                                  │
│       ▼                   ▼                                  │
│  about.html         contact.html                             │
│                                                              │
└─────────────────────────────────────────────────────────────┘
```

### State Tracking

- Current state = current page path relative to demo root
- State changes when navigation occurs
- System tracks: `{ current_page: "pages/features.html" }`

### State Transitions

| From | Action | To |
|------|--------|-----|
| index.html | Click "Features" link | pages/features.html |
| pages/features.html | Click "Back" link | index.html |
| pages/features.html | Click "Pricing" link | pages/pricing.html |

---

## Interaction Capture

### Captured Events

The demo panel captures and forwards these user interactions:

| Event Type | Data Captured | Example |
|------------|---------------|---------|
| Click | Element identifier, coordinates, text content | Clicked "Add to Cart" button |
| Navigation | Source page, target page | Navigated from index.html to features.html |
| Hover (optional) | Element identifier, duration | Hovered over pricing card for 3s |

### Event Format

Events are formatted for LLM context injection:

```javascript
{
  type: "click",
  element: {
    tag: "button",
    id: "add-to-cart",
    class: "btn-primary",
    text: "Add to Cart"
  },
  page: "products.html",
  coordinates: { x: 450, y: 320 },
  timestamp: "2024-01-15T10:30:00Z"
}
```

### Forwarding to LLM

Captured events are transformed into context strings:

```
[USER_ACTION] Clicked on "Add to Cart" button (id: add-to-cart) in products.html
```

---

## LLM Control Interface

### Navigation API

The demo exposes an internal API for LLM-triggered navigation:

```
Demo Controller API
├── navigate(target: string)      # Navigate to page
├── getState()                    # Get current state
├── getAvailableTargets()         # List clickable elements
└── highlightElement(id: string)  # Highlight element (visual)
```

### Pulsating Circle Indicator

When LLM triggers an action, a visual indicator prepares the user:

```
┌─────────────────────────────────────────┐
│                                         │
│     ┌─────────────────────────┐         │
│     │                         │         │
│     │    Demo Content         │         │
│     │                         │         │
│     │         ◉ ← Pulsating   │         │
│     │           indicator     │         │
│     │    [Click Target]       │         │
│     │                         │         │
│     └─────────────────────────┘         │
│                                         │
└─────────────────────────────────────────┘
```

### Indicator Behavior

1. **Appearance**: Circle appears at target coordinates
2. **Animation**: Pulses (scale up/down) for visibility
3. **Duration**: Displays for 1 second
4. **Execution**: After 1 second, action executes
5. **Disappearance**: Circle fades out

### Indicator Styling (Conceptual)

```
- Color: Semi-transparent accent color
- Size: ~40px diameter
- Animation: Scale 1.0 → 1.3 → 1.0 (repeating)
- Pulse rate: ~2 pulses per second
- Border: Subtle ring effect
```

---

## Demo Packaging

### Upload Options

Demos can be uploaded to the admin panel as:

1. **ZIP Archive**: Bundle containing all demo files
2. **Individual Files**: Upload files one at a time

### ZIP Structure Requirements

```
my-project-demo.zip
├── index.html        # Required at root
├── [other files]     # Any structure allowed
└── [subdirectories]  # Preserve relative paths
```

### Processing Steps

1. **Upload**: Admin uploads ZIP or files
2. **Validation**: System checks for index.html
3. **Extraction**: ZIP extracted to project storage
4. **Association**: Demo linked to project record
5. **Availability**: Demo becomes available immediately

### Storage

```
/app/demos/
├── proj-123/
│   ├── index.html
│   ├── styles/
│   └── pages/
├── proj-456/
│   ├── index.html
│   └── ...
```

### Replacing Demos

- New upload replaces existing demo
- Old files are removed
- No versioning (single active demo per project)

---

## Security Considerations

### Sandboxing

Demos run in a sandboxed context:

- No access to parent window
- No access to cookies/localStorage of main app
- No external network requests
- No script injection into main app

### Content Security

| Allowed | Blocked |
|---------|---------|
| Inline styles | External CDN resources |
| Inline scripts (within demo) | Parent window access |
| Relative asset loading | External API calls |
| CSS animations | Cookie access |
| Local navigation | localStorage of main app |

### File Validation

On upload, files are validated:

- HTML files scanned for dangerous patterns
- Script tags checked for external sources
- No server-side code (PHP, etc.) allowed
- Maximum file size limits enforced

---

## Demo Documentation Integration

### Purpose

Demo documentation tells the LLM:
- What the demo can show
- What the demo cannot show (limitations)
- Recommended walkthrough paths
- Interaction hints

### Example Demo Doc

```markdown
# E-Commerce Demo Guide

## Available Pages
- index.html: Product listing with 6 sample products
- product.html: Single product detail view
- cart.html: Shopping cart with sample items
- checkout.html: Checkout form (non-functional submit)

## Limitations
- No actual purchase processing
- Search bar is visual only
- User accounts not functional

## Recommended Walkthrough
1. Start at index.html (product grid)
2. Click any product to show product.html
3. Click "Add to Cart" to demonstrate cart.html
4. Show checkout.html as final step

## Interaction Hints
- "Add to Cart" buttons work on all products
- Cart quantity can be adjusted
- "Proceed to Checkout" navigates to checkout.html
- Form validation is visual only
```

### LLM Usage

The LLM queries demo docs to:
- Know what to demonstrate
- Set appropriate expectations
- Suggest meaningful interactions
- Avoid promising features the demo can't show
