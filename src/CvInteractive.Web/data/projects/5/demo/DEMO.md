# Demo Documentation

## Overview

This interactive demo showcases **Docker Metrics for Grafana**, a Grafana plugin suite for lightweight Docker container monitoring. The demo recreates the authentic Grafana dark theme experience with two screens:

1. **Dashboard View** - Main container monitoring dashboard with real-time metrics
2. **Panel Edit View** - Configuration interface for customizing metric display and controls

The demo uses simulated container data with live metric updates to demonstrate the plugin's visualization capabilities.

---

## Screen Map

**IMPORTANT**: The `URL` column contains the exact filename used for `[[NAVIGATE:url=...]]` commands. These must match the actual HTML filenames in the demo.

| URL | Name | Description | Entry Points |
|-----|------|-------------|--------------|
| `index.html` | Dashboard | Main Docker monitoring dashboard showing container cards with metrics, grouped by host | Direct URL (default entry point) |
| `panel-edit.html` | Panel Edit | Configuration screen for customizing metrics, controls, and layout options | Click "Edit" button on dashboard |

---

## Interactive Elements

**IMPORTANT**: The `Selector` column is REQUIRED. These CSS selectors enable the LLM to control the demo via `[[CLICK:selector=...]]` and `[[HIGHLIGHT:selector=...]]` commands. Without exact selectors, demo automation fails.

### Dashboard (index.html)

#### Navbar Elements

| Element | Selector | Action | Result |
|---------|----------|--------|--------|
| Grafana logo | `.navbar-brand` | Click | No action (brand link) |
| Time range picker | `.time-picker-btn` | Click | Opens time range dropdown |
| Time range dropdown | `.time-picker-dropdown` | - | Contains quick range options |
| Time option (e.g., "Last 6 hours") | `.time-option.selected` | Click | Changes displayed time range |
| Refresh button | `.refresh-btn` | Click | Refreshes metrics with spin animation, shows toast |
| Search button | `.navbar-right .icon-btn[title="Search dashboards"]` | Click | No action (placeholder) |
| User avatar | `.user-avatar` | Click | No action (placeholder) |

#### Sidebar Navigation

| Element | Selector | Action | Result |
|---------|----------|--------|--------|
| Home link | `.sidebar-item[title="Home"]` | Click | Expands sidebar, no navigation |
| Dashboards link (active) | `.sidebar-item[title="Dashboards"]` | Click | Expands sidebar |
| Explore link | `.sidebar-item[title="Explore"]` | Click | Expands sidebar |
| Alerting link | `.sidebar-item[title="Alerting"]` | Click | Expands sidebar |
| Administration link | `.sidebar-item[title="Administration"]` | Click | Expands sidebar |

#### Panel Header

| Element | Selector | Action | Result |
|---------|----------|--------|--------|
| Edit button | `.panel-actions .btn-secondary` | Click | Navigates to panel-edit.html |
| Panel menu button | `.panel-menu-btn` | Click | Opens panel context menu |
| View menu item | `.panel-menu-item[data-action="view"]` | Click | Shows "Entering fullscreen" toast |
| Edit menu item | `.panel-menu-item[data-action="edit"]` | Click | Navigates to panel-edit.html |
| Share menu item | `.panel-menu-item[data-action="share"]` | Click | Shows "Share link copied" toast |
| Inspect menu item | `.panel-menu-item[data-action="inspect"]` | Click | Shows "Opening inspector" toast |
| Remove menu item | `.panel-menu-item[data-action="remove"]` | Click | Shows "Removal requires confirmation" toast |

#### Host Groups

| Element | Selector | Action | Result |
|---------|----------|--------|--------|
| Host header (any) | `.host-header` | Click | Collapses/expands host container list |
| Host header - Lan Cache | `#host-lan-cache .host-header` | Click | Toggles Lan Cache group |
| Host header - ServerA | `#host-server-a .host-header` | Click | Toggles ServerA group |
| Host status indicator | `.host-status` | - | Green = online, Red = offline |
| Host version badge | `.host-version` | - | Shows collector version (v1.3.5) |

#### Container Cards

| Element | Selector | Action | Result |
|---------|----------|--------|--------|
| Container card (any) | `.container-card` | - | Contains metrics and controls |
| Container name | `.container-name` | - | Displays container name |
| Container status badge | `.container-status` | - | Shows Running (green) or Stopped (red) |
| Container uptime | `.container-uptime` | - | Shows uptime duration |
| Stop button | `.control-btn.stop` | Click | Shows "Stopping container" toast |
| Start button | `.control-btn.start` | Click | Shows "Starting container" toast |
| Restart button | `.control-btn.restart` | Click | Shows "Restarting container" toast |
| Metric bar (CPU) | `.metric-bar-fill.cpu` | - | Animated progress bar |
| Metric bar (Memory) | `.metric-bar-fill.memory` | - | Animated progress bar |

#### Toast Notifications

| Element | Selector | Action | Result |
|---------|----------|--------|--------|
| Toast container | `#toastContainer` | - | Contains notification toasts |
| Toast notification | `.toast` | - | Auto-dismisses after 3 seconds |

---

### Panel Edit (panel-edit.html)

#### Header Controls

| Element | Selector | Action | Result |
|---------|----------|--------|--------|
| Back button | `.panel-edit-header-left .btn-text` | Click | Returns to dashboard (preserves settings) |
| Discard button | `.panel-edit-header-right .btn-secondary` | Click | Returns to dashboard (discards changes) |
| Apply button | `#saveBtn` | Click | Shows "Settings Applied" toast, returns to dashboard |

#### Preview Area

| Element | Selector | Action | Result |
|---------|----------|--------|--------|
| Preview container | `#previewContainer` | - | Shows live preview of 2 containers |
| Table view button | `.preview-toolbar .btn-text` | Click | No action (placeholder) |
| Fill/Fit/Exact buttons | `.btn-group .btn-secondary` | Click | Visual toggle (no preview change) |

#### Query Tabs

| Element | Selector | Action | Result |
|---------|----------|--------|--------|
| Query tab | `.query-tabs .tab[data-tab="query"]` | Click | Shows query configuration |
| Transform tab | `.query-tabs .tab[data-tab="transform"]` | Click | Shows "No transformations" placeholder |
| Alert tab | `.query-tabs .tab[data-tab="alert"]` | Click | Shows "No alerts" placeholder |

#### Metrics Configuration

| Element | Selector | Action | Result |
|---------|----------|--------|--------|
| Data source dropdown | `.datasource-select .select` | Click | Shows "Docker Metrics" (only option) |
| Metric checkbox (any) | `.metric-checkbox` | Click | Toggles metric selection, updates preview |
| CPU checkbox | `.metric-checkbox[data-metric="cpu"]` | Click | Toggles CPU metric |
| Memory checkbox | `.metric-checkbox[data-metric="mem"]` | Click | Toggles Memory metric |
| Mem% checkbox | `.metric-checkbox[data-metric="mem-pct"]` | Click | Toggles Memory percentage |
| RX checkbox | `.metric-checkbox[data-metric="rx"]` | Click | Toggles network receive |
| TX checkbox | `.metric-checkbox[data-metric="tx"]` | Click | Toggles network transmit |
| Uptime checkbox | `.metric-checkbox[data-metric="up"]` | Click | Toggles uptime display |
| Select All button | `#selectAllMetrics` | Click | Selects all metrics |
| Clear All button | `#clearAllMetrics` | Click | Deselects all metrics |

#### Per-Host Configuration

| Element | Selector | Action | Result |
|---------|----------|--------|--------|
| Config table | `.config-table` | - | Shows host filter settings |
| WL/BL mode toggle | `.mode-toggle .mode-btn` | Click | Toggles whitelist/blacklist mode |

#### Options Sidebar

| Element | Selector | Action | Result |
|---------|----------|--------|--------|
| Options tabs | `.options-tabs .options-tab` | Click | Visual tab switch |
| Visualization type dropdown | `.options-body .select` | Change | No functional change (demo) |
| Strip mode toggle | `[data-toggle="strip-mode"]` | Click | Visual toggle |
| Containers per row input | `.input-number[value="3"]` | Change | No functional change |
| Metrics per row input | `.input-number` | Change | No functional change |
| Enable controls toggle | `[data-toggle="enable-controls"]` | Click | Toggles control buttons in preview |
| Action chips (Start, Stop, etc.) | `.chip[data-chip]` | Click | Toggles allowed actions |
| Confirm dangerous toggle | `[data-toggle="confirm-dangerous"]` | Click | Visual toggle |

#### Collapsible Sections

| Element | Selector | Action | Result |
|---------|----------|--------|--------|
| Section header (any) | `.section-header` | Click | Collapses/expands section |
| Default Metrics section | `.section:has([data-metric])` | - | Contains metric checkboxes |
| Visualization section | `.section:has(.form-label:contains("Type"))` | - | Contains visualization dropdown |
| Layout section | `.options-body .section:nth-child(2)` | - | Contains layout options |
| Controls section | `.section:has([data-toggle="enable-controls"])` | - | Contains control settings |

---

## Limitations vs Real Project

| Demo Shows | Real Project Does |
|------------|-------------------|
| Static mock data for 2 hosts, 9 containers | Connects to real Docker hosts via collector agents |
| Simulated metric updates (random variation) | Real-time metrics from Docker API (CPU, memory, network, disk) |
| Toast notifications for actions | Actual container control (start, stop, restart, pause, unpause) |
| Settings preserved via URL parameters | Settings persisted in Grafana panel configuration |
| Single visualization type (cards) | Multiple visualization options (grid, list, table) |
| No authentication | Grafana authentication integration |
| 6-hour simulated history | 6-hour in-memory metric cache from collector |
| No PSI pressure metrics | PSI pressure metrics on Linux cgroup v2 hosts |
| No health check status | Container health status display |
| Hardcoded per-host configuration | Per-host container filtering (whitelist/blacklist) |

---

## Recommended Walkthrough

The LLM uses these action commands to control the demo:
- `[[NAVIGATE:url=filename.html]]` - Navigate to a page
- `[[CLICK:selector=.css-selector]]` - Click an element
- `[[HIGHLIGHT:selector=.css-selector|duration=2000]]` - Highlight an element

### Step 1: Dashboard Overview
**Screen**: Dashboard (`index.html`)
**Action**: None (initial view)
**Highlight**: `.panel`
**Narration hint**: "This is the Docker Metrics dashboard showing real-time container monitoring. You can see containers grouped by Docker host, each displaying resource usage metrics."

### Step 2: Host Group Structure
**Screen**: Dashboard (`index.html`)
**Action**: None
**Highlight**: `.host-header`
**Narration hint**: "Containers are organized by Docker host. Each host shows its name, collector version, and container count. The green dot indicates the host is online and reporting metrics."

### Step 3: Container Card Details
**Screen**: Dashboard (`index.html`)
**Action**: None
**Highlight**: `.container-card`
**Narration hint**: "Each container card shows the name, running status, uptime, and selected metrics like CPU and memory usage. The progress bars give a quick visual indication of resource consumption."

### Step 4: Container Controls
**Screen**: Dashboard (`index.html`)
**Action**: Click a control button
**Selector**: `.control-btn.restart`
**Highlight**: `.container-controls`
**Narration hint**: "Control buttons let you manage containers directly from the dashboard. In the real plugin, clicking these would actually stop, start, or restart containers on the Docker host."

### Step 5: Refresh Metrics
**Screen**: Dashboard (`index.html`)
**Action**: Click refresh button
**Selector**: `.refresh-btn`
**Highlight**: `.refresh-btn`
**Narration hint**: "The refresh button updates all metrics immediately. Notice the spin animation and the toast notification confirming the update."

### Step 6: Time Range Picker
**Screen**: Dashboard (`index.html`)
**Action**: Click time picker
**Selector**: `.time-picker-btn`
**Highlight**: `.time-picker`
**Narration hint**: "The time range picker lets you select how much history to display. The collector maintains a 6-hour in-memory cache, so you can view historical trends without needing a separate database."

### Step 7: Navigate to Panel Edit
**Screen**: Dashboard (`index.html`)
**Action**: Click Edit button
**Selector**: `.panel-actions .btn-secondary`
**Narration hint**: "Let's explore the configuration options. The Edit button opens the panel editor where you can customize which metrics are displayed and how containers are controlled."

### Step 8: Metrics Selection
**Screen**: Panel Edit (`panel-edit.html`)
**Action**: None (auto-navigated)
**Highlight**: `#metricsGrid`
**Narration hint**: "In the query section, you can select which metrics to display on each container card. The preview updates in real-time as you toggle metrics on and off."

### Step 9: Toggle a Metric
**Screen**: Panel Edit (`panel-edit.html`)
**Action**: Click a metric checkbox
**Selector**: `.metric-checkbox[data-metric="dskr"]`
**Highlight**: `#previewContainer`
**Narration hint**: "Watch the preview update when you toggle metrics. This demonstrates the plugin's flexibility in showing only the information you care about."

### Step 10: Control Settings
**Screen**: Panel Edit (`panel-edit.html`)
**Action**: None
**Highlight**: `[data-toggle="enable-controls"]`
**Narration hint**: "The Controls section lets you enable or disable container management buttons. You can also restrict which actions are allowed - useful for shared dashboards where you might want to allow restarts but not stops."

### Step 11: Action Chips
**Screen**: Panel Edit (`panel-edit.html`)
**Action**: Click an action chip
**Selector**: `.chip[data-chip="kill"]`
**Highlight**: `.chips-container`
**Narration hint**: "Action chips let you precisely control which container operations are available. The 'Confirm dangerous' toggle adds a safety prompt before destructive actions like stop or kill."

### Step 12: Apply and Return
**Screen**: Panel Edit (`panel-edit.html`)
**Action**: Click Apply button
**Selector**: `#saveBtn`
**Narration hint**: "Click Apply to save your configuration and return to the dashboard. In the real plugin, these settings would be persisted in Grafana's panel configuration."

---

## LLM Guidance

### On greeting
"Welcome to the Docker Metrics for Grafana demo! This showcases a lightweight monitoring solution for Docker containers that integrates directly into Grafana dashboards. You're looking at a simulated dashboard with mock container data. Would you like me to walk you through the features, or is there something specific you'd like to explore?"

### On navigation
When transitioning between screens, explain what the user will see:
- **Dashboard to Panel Edit**: "Opening the panel editor where you can customize metrics, controls, and layout options. The preview shows how your changes will look on the actual dashboard."
- **Panel Edit to Dashboard**: "Returning to the dashboard view with your configuration applied. Notice how the container cards now reflect your metric selections."

### On questions about missing features
When visitors ask about functionality not in the demo, explain the limitation clearly:

**"Can I actually stop a container?"**
"In this demo, clicking control buttons shows a notification but doesn't affect real containers. In the actual plugin, these buttons send commands to the collector agent, which then controls containers via the Docker API."

**"Where's the sparkline graphs?"**
"The sparkline graphs showing historical trends are available in the real plugin. This demo focuses on the core card layout and configuration UI. The actual plugin renders SVG sparklines with 6 hours of historical data."

**"Does it support multiple Docker hosts?"**
"Yes! This demo shows two simulated hosts (Lan Cache and ServerA). In production, you'd configure each Docker host's collector agent URL in the Grafana data source settings."

**"What about alerts?"**
"Container alerting is handled through Grafana's native alerting system. You can create alert rules based on the metrics provided by this plugin, such as alerting when CPU exceeds 80% or memory usage is high."

**"Can I filter specific containers?"**
"The real plugin supports per-host container filtering using whitelist or blacklist patterns. You can see the configuration UI in the panel editor's 'Per-Host Configuration' table, though the filtering isn't functional in this demo."
