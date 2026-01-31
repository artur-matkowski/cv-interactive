# Demo Documentation

## Overview

This demo showcases the Docker Metrics for Grafana panel plugin interface. It demonstrates the container monitoring dashboard and panel configuration experience without requiring a real Grafana instance or Docker hosts.

## Screen Map

| Screen ID | Name | Description | Entry Points |
|-----------|------|-------------|--------------|
| index | Dashboard | Main monitoring view showing containers grouped by Docker host with live metrics, sparklines, and control buttons | Direct URL (`index.html`) |
| panel-edit | Panel Editor | Grafana-style panel configuration interface for customizing metrics, layout, and container controls | Click "Edit" button on dashboard |

## Interactive Elements

### Dashboard Screen (index.html)

| Element | Location | Action | Result |
|---------|----------|--------|--------|
| Sidebar items | Left sidebar | Click | Expands sidebar to show labels; click outside to collapse |
| Time range picker | Top navbar | Click | Opens dropdown with time range options (visual only) |
| Refresh button | Top navbar | Click | Spins icon, updates metrics with random variation, shows success toast |
| Edit button | Panel header | Click | Navigates to panel-edit.html with current settings preserved |
| Panel menu (3 dots) | Panel header | Click | Opens dropdown with View, Edit, Share, Inspect, Remove options |
| Host group header | Container grid | Click | Collapses/expands the host's container list |
| Stop button | Container card (running) | Click | Shows "Stopping Container" toast notification |
| Start button | Container card (stopped) | Click | Shows "Starting Container" toast notification |
| Restart button | Container card | Click | Shows "Restarting Container" toast notification |

### Panel Editor Screen (panel-edit.html)

| Element | Location | Action | Result |
|---------|----------|--------|--------|
| Back button | Editor header | Click | Returns to dashboard with settings preserved |
| Discard button | Editor header | Click | Returns to dashboard (settings still preserved via URL) |
| Apply button | Editor header | Click | Shows "Settings Applied" toast, returns to dashboard |
| Metric checkboxes | Query section | Click | Toggles metric visibility; preview updates immediately |
| Select All / Clear All | Query section | Click | Selects or clears all metric checkboxes |
| Mode toggle (WL/BL) | Per-Host Config | Click | Switches between whitelist and blacklist mode (visual only) |
| Query/Transform/Alert tabs | Query section | Click | Switches tab content (Transform and Alert show placeholder) |
| Visualization type dropdown | Options pane | Change | Visual only (Docker Grid/List/Table options shown) |
| Strip mode toggle | Options pane | Click | Toggles strip mode setting |
| Containers per row | Options pane | Change | Accepts 1-6, affects layout (visual only in demo) |
| Metrics per row | Options pane | Change | Accepts 1-4, affects layout (visual only in demo) |
| Enable controls toggle | Options pane | Click | Shows/hides container control buttons in preview |
| Action chips | Options pane | Click | Toggles which actions appear on container cards |
| Confirm dangerous toggle | Options pane | Click | Toggles confirmation setting (visual only) |
| Collapsible sections | Options pane | Click header | Collapses/expands section content |

## State Persistence

Settings are passed between pages via URL parameters. When you:
- Toggle metrics on/off
- Enable/disable controls
- Change allowed actions

These changes are encoded in the URL and preserved when navigating between dashboard and editor. This simulates how a real Grafana panel would persist configuration.

## Limitations vs Real Project

| Demo Shows | Real Project Does |
|------------|-------------------|
| Static container data with random metric updates | Real-time metrics from Docker API via collector agent |
| Toast notifications for control actions | Actual container start/stop/restart via REST API |
| Time range picker (visual only) | Queries historical data within selected time range |
| Two hardcoded Docker hosts | Configurable multi-host setup via datasource |
| Generated sparkline data | Real historical time-series data (6-hour cache) |
| Per-host config table (visual only) | Functional container whitelist/blacklist filtering |
| Simulated 2.5s metric refresh | Configurable refresh interval with real data |
| No health status indicators | Container health checks (healthy/unhealthy/starting) |
| No PSI pressure metrics shown | CPU, memory, and I/O pressure from cgroups v2 |

## Recommended Walkthrough

### Step 1: Dashboard Overview
**Screen**: Dashboard (index.html)
**Highlight**: Container cards displaying CPU, Memory, Network metrics with color-coded bars
**Narration hint**: "This is the main Docker monitoring dashboard. Each card represents a running container with live resource metrics. Notice how containers are grouped by Docker host."

### Step 2: Live Updates
**Action**: Click the refresh button in the top navbar
**Highlight**: Spinning refresh icon and updated metric values
**Narration hint**: "The dashboard updates metrics automatically every 2.5 seconds. You can also manually refresh using this button. In the real plugin, this pulls fresh data from all connected Docker hosts."

### Step 3: Host Group Interaction
**Action**: Click on a host header (e.g., "ServerA")
**Highlight**: Collapsing animation hiding containers
**Narration hint**: "Host groups can be collapsed to focus on specific servers. This is useful when monitoring many containers across multiple hosts."

### Step 4: Container Controls
**Action**: Click a Stop or Restart button on any container
**Highlight**: Toast notification appearing
**Narration hint**: "Container controls let you manage Docker directly from Grafana. In the real plugin, this sends commands to the collector agent which executes them via the Docker API."

### Step 5: Enter Panel Editor
**Action**: Click the "Edit" button in the panel header
**Highlight**: Transition to panel-edit.html
**Narration hint**: "Let's customize what metrics are displayed. This editor follows Grafana's native panel editing pattern."

### Step 6: Configure Metrics
**Action**: Toggle some metric checkboxes (e.g., disable RX/TX, enable DskR/DskW)
**Highlight**: Preview updating in real-time
**Narration hint**: "You can select exactly which metrics appear on container cards. The preview updates immediately so you can see the result before saving."

### Step 7: Configure Controls
**Action**: Toggle "Enable controls" off, then on. Toggle some action chips.
**Highlight**: Control buttons appearing/disappearing in preview
**Narration hint**: "For public dashboards, you might want to disable container controls. For admin views, you can enable specific actions like restart while blocking dangerous ones like kill."

### Step 8: Apply Changes
**Action**: Click "Apply" button
**Highlight**: Toast notification and return to dashboard with new settings
**Narration hint**: "Changes are applied and you're back on the dashboard with your customized view. In the real plugin, these settings persist in Grafana's dashboard JSON."

## LLM Guidance

### On greeting
"This demo shows the Docker Metrics for Grafana plugin interface. You can explore the dashboard showing container metrics, try the container control buttons, and customize the display in the panel editor. What would you like to see first?"

### On navigation
When moving between screens, explain what the user is seeing: "You're now in the panel editor where you can customize which metrics appear and configure container controls."

### On questions about missing features
For features not in the demo: "In the demo, [feature] is simulated with a notification. In the real plugin, this would [actual behavior]. For example, clicking 'Stop' shows a toast here, but the real plugin sends a stop command through the collector agent to Docker."

### On technical questions
Refer to project documentation for deep technical questions: "The demo shows the UI experience. For technical details about how [topic] works in the real plugin, I can explain based on the project architecture documentation."

### On container data
"The containers shown are sample data representing a typical home lab setup. The metrics update with random variation to simulate live monitoring. In production, these would be real values from your Docker hosts."
