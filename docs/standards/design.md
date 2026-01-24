# Design Standards

## Design Source of Truth

The canonical design files are located in `/design/`. Each subdirectory contains:
- `screen.png` — Visual reference
- `code.html` — Reference HTML implementation

When implementing UI changes, always reference these design files to ensure visual consistency.

## Design System

### Colors

| Token | Value | Usage |
|-------|-------|-------|
| `primary` | `#1392ec` | Primary actions, links, accents |
| `background-dark` | `#101a22` | Main background (dark mode) |
| `background-light` | `#f6f7f8` | Main background (light mode) |
| Panel dark | `#111518` | Chat panel, footer backgrounds |
| Border | `#283239` | Panel borders, dividers |
| Text muted | `#9dadb9` | Secondary text, placeholders |

### Typography

- **Font family**: Inter (via Google Fonts)
- **Weights**: 400 (normal), 500 (medium), 600 (semibold), 700 (bold), 800-900 (black/heavy)

### Framework

- **Tailwind CSS** via CDN with custom config
- **Material Symbols** for icons (Outlined variant)

### Dark Mode

The application uses dark mode by default. The `dark` class is applied to the `<html>` element.

## Page Mapping

| Page | Design Reference |
|------|------------------|
| `/` (Admin) | `admin_slug_analytics_dashboard/` |
| `/{slug}` (Visitor) | `visitor_dashboard_-_project_selection/` |
| `/expired` | `access_expired_notification/` |
| Demo View | `project_demo_interactive_view/` |
| Admin Projects | `admin_project_management/` |

## Implementation Notes

- All styling uses Tailwind utility classes inline in Razor components
- `wwwroot/app.css` contains only Blazor framework styles (error UI, validation)
- No separate component CSS files — Tailwind handles all styling
