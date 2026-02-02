# Architecture

## System Overview

Docker Metrics for Grafana uses a distributed architecture with three components: a collector agent running on each Docker host, and two Grafana plugins (panel and datasource) that consume and visualize the collected metrics.

```
Docker Host 1                    Docker Host 2
┌─────────────────────┐         ┌─────────────────────┐
│  Docker Daemon      │         │  Docker Daemon      │
│    ↓                │         │    ↓                │
│  Collector Agent    │         │  Collector Agent    │
│  (port 5000)        │         │  (port 5000)        │
└─────────────────────┘         └─────────────────────┘
         ↓                               ↓
         └───────────┬───────────────────┘
                     ↓
         ┌───────────────────────┐
         │   Grafana Server      │
         │  ┌─────────────────┐  │
         │  │ Datasource      │  │  ← Aggregates multi-host data
         │  │ Plugin (Go)     │  │
         │  └─────────────────┘  │
         │  ┌─────────────────┐  │
         │  │ Panel Plugin    │  │  ← Visualizes metrics + controls
         │  │ (React)         │  │
         │  └─────────────────┘  │
         └───────────────────────┘
```

## Components

| Component | Technology | Responsibility | Deployment |
|-----------|------------|----------------|------------|
| **Collector Agent** | C# .NET 8, ASP.NET Core | Poll Docker API, cache metrics, expose REST API, execute container actions | One per Docker host |
| **Datasource Plugin** | Go backend + TypeScript frontend | Query collectors, aggregate multi-host data, proxy requests through Grafana backend | Installed in Grafana |
| **Panel Plugin** | React + TypeScript | Render container cards with sparklines, provide control buttons, handle user interactions | Installed in Grafana |

## Data Flow

### Metrics Collection (Every 10 seconds)

1. **Collector polls Docker** via Unix socket (`/var/run/docker.sock`)
2. **Docker returns stats** - CPU, memory, network I/O, disk I/O per container
3. **Collector parses and stores** in thread-safe in-memory cache
4. **Cache retains 6 hours** of historical data per container

### Dashboard Query (On refresh or time range change)

1. **Grafana triggers query** based on dashboard refresh interval
2. **Datasource plugin** receives query with time range and metric selections
3. **Datasource calls collectors** via HTTP (one request per configured host)
4. **Collectors return filtered metrics** matching time range and field projection
5. **Datasource aggregates responses** into Grafana DataFrame format
6. **Panel plugin receives data** and renders container cards with sparklines

### Container Control (User action)

1. **User clicks control button** (start/stop/restart/pause/unpause)
2. **Panel shows confirmation dialog** for destructive actions
3. **Panel calls collector API** directly (bypasses datasource for auth reasons)
4. **Collector executes Docker command** via Docker SDK
5. **Panel polls container status** until operation completes (30s timeout)
6. **UI updates** to reflect new container state

## Operating Modes

### Private Mode (Direct Panel Access)

- Panel connects directly to collector agents
- Enables container control actions
- Requires network access from browser to collectors
- Best for: Private dashboards, local networks

### Public Mode (Datasource Proxy)

- Queries go through Grafana's backend proxy
- Solves mixed-content (HTTPS→HTTP) issues
- Read-only metrics only (no container control)
- Best for: Publicly shared dashboards

## External Dependencies

| Dependency | Purpose | Required |
|------------|---------|----------|
| Docker socket (`/var/run/docker.sock`) | Container stats and control | Yes |
| cgroup v2 filesystem (`/sys/fs/cgroup`) | PSI pressure metrics | Optional |
| Grafana 11.6.0+ | Plugin host environment | Yes |

## Constraints

| Constraint | Reason | Mitigation |
|------------|--------|------------|
| **6-hour metric retention** | In-memory storage, no database | Sufficient for real-time monitoring use case |
| **10-second polling interval** | Balance freshness vs Docker API load | Adequate for container monitoring |
| **Unix socket only** | Security (no TCP Docker API exposure) | Standard Docker setup, no additional config |
| **Permissive CORS** | Simplify development and home lab use | Not intended for internet-facing deployments |
