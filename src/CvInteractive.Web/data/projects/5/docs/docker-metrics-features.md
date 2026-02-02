# Features

## Real-Time Metric Visualization

**What it does**: Displays container resource usage as compact cards with embedded sparkline graphs showing recent trends.

**How it works**: The panel receives time-series data from the datasource, calculates rates for I/O metrics (bytes/second), and renders SVG sparklines inline with each metric value. Sparklines show the last 6 hours of data with automatic scaling.

**User benefit**: At-a-glance understanding of container health without clicking into detail views. The sparkline reveals trends (is memory growing? is CPU spiking?) that a single number cannot show.

---

## Dense Multi-Host Layout

**What it does**: Groups containers by Docker host and displays them in a configurable grid layout with adjustable containers-per-row and metrics-per-row settings.

**How it works**: The panel groups incoming data by hostname, renders collapsible host sections with health badges, and lays out container cards using CSS grid. Users can configure 1-6 containers per row and select which metrics to display.

**User benefit**: Monitor dozens of containers across multiple hosts in a single dashboard panel. Customize density to match screen size and information needs.

---

## Container Control Actions

**What it does**: Provides start, stop, restart, pause, and unpause buttons directly on each container card.

**How it works**: Control buttons trigger confirmation dialogs for destructive actions, then call the collector's REST API. The panel shows a spinner and polls container status until the operation completes or times out (30 seconds).

**User benefit**: Manage containers without leaving Grafana or opening a terminal. Quick recovery actions during incident response.

---

## Dual Sparklines for Network Traffic

**What it does**: Displays network receive (RX) and transmit (TX) as a dual-axis sparkline, with RX below the baseline and TX above.

**How it works**: The panel renders two mirrored SVG paths sharing a center axis. Values are scaled independently and displayed with dynamic units (KB/s or MB/s based on magnitude).

**User benefit**: Visualize bidirectional network activity in minimal space. Instantly see traffic asymmetry (e.g., download-heavy vs upload-heavy workloads).

---

## Container State Indicators

**What it does**: Shows container state (running, paused, exited, etc.) and health status (healthy, unhealthy, starting) with color-coded badges and animations.

**How it works**: State is parsed from Docker API responses. Visual indicators use green for running/healthy, yellow for paused/starting, red for unhealthy/exited. Unhealthy containers display a pulsing animation to draw attention.

**User benefit**: Immediate visual feedback on container problems. No need to scan logs or run `docker ps` to find stopped containers.

---

## PSI Pressure Metrics (Linux cgroup v2)

**What it does**: Displays CPU, memory, and I/O pressure metrics from Linux Pressure Stall Information, showing resource contention over 10s, 60s, and 300s windows.

**How it works**: The collector reads `/sys/fs/cgroup/.../cpu.pressure`, `memory.pressure`, and `io.pressure` files for each container's cgroup. These metrics indicate the percentage of time tasks are stalled waiting for resources.

**User benefit**: Detect resource contention that doesn't show in raw CPU/memory percentages. A container may use only 50% CPU but experience 80% CPU pressure if competing with other containers.

---

## Configurable Metric Selection

**What it does**: Allows users to select which metrics appear on container cards via panel options and per-host configuration.

**How it works**: Panel options include checkboxes for each metric type. The datasource supports field projection in queries, only fetching selected metrics to reduce bandwidth. Per-host configuration can override global settings.

**User benefit**: Reduce visual noise by hiding irrelevant metrics. Optimize query performance by not fetching unused data.

---

## Multi-Host Aggregation

**What it does**: The datasource plugin queries multiple collector agents and merges results into a unified dataset.

**How it works**: Datasource configuration stores a list of collector URLs. On query, the Go backend makes parallel HTTP requests to all collectors, combines responses, and returns a single DataFrame with hostname prefixes.

**User benefit**: Single dashboard panel monitors entire infrastructure. Add new Docker hosts by adding collector URL to datasource config.
