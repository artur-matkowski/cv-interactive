# Technical Details

## Tech Stack

| Layer | Technology | Version | Purpose |
|-------|------------|---------|---------|
| **Collector Backend** | C# / .NET | 8.0 | Metrics collection service |
| **Collector Framework** | ASP.NET Core Minimal APIs | 8.0 | REST API endpoints |
| **Docker Integration** | Docker.DotNet SDK | Latest | Docker socket communication |
| **Datasource Backend** | Go | 1.21+ | Grafana backend plugin |
| **Datasource SDK** | grafana-plugin-sdk-go | Latest | Query handling, health checks |
| **Plugin Frontend** | TypeScript | 5.9.2 | Type-safe UI code |
| **UI Framework** | React | 18.3.0 | Component rendering |
| **Grafana UI Library** | @grafana/ui | 11.6.0 | Native Grafana components |
| **Build Tool** | Webpack | 5.x | Bundle plugins |
| **Go Build** | Mage | Latest | Cross-platform Go builds |

## Code Organization

```
grafan-docker/
├── docker-metrics-collector/          # C# Collector Agent
│   └── DockerMetricsCollector/
│       ├── Program.cs                 # Entry point, REST endpoints
│       ├── Services/
│       │   ├── CollectorService.cs    # 10s polling loop
│       │   ├── LocalDockerClient.cs   # Docker socket wrapper
│       │   ├── MetricsCache.cs        # Thread-safe storage
│       │   └── PsiReader.cs           # cgroup v2 pressure metrics
│       └── Models/
│           ├── ContainerMetrics.cs    # Metric data structure
│           └── ContainerInfo.cs       # Container metadata
│
├── <REDACTED>-dockermetrics-datasource/ # Go + TypeScript Datasource
│   ├── src/                           # TypeScript frontend
│   │   ├── datasource.ts              # Query execution
│   │   ├── components/
│   │   │   ├── ConfigEditor.tsx       # Host configuration UI
│   │   │   └── QueryEditor.tsx        # Query builder UI
│   │   └── types.ts                   # Shared interfaces
│   └── pkg/                           # Go backend
│       ├── main.go                    # Plugin entry
│       └── plugin/
│           └── datasource.go          # Query handler, HTTP client
│
├── <REDACTED>-dockermetrics-panel/      # React Panel Plugin
│   └── src/
│       ├── components/
│       │   ├── SimplePanel.tsx        # Main panel (1100+ lines)
│       │   ├── ContainerControls.tsx  # Action buttons
│       │   └── VersionInfoEditor.tsx  # About panel
│       ├── hooks/
│       │   └── useContainerControl.ts # Control action logic
│       └── utils/
│           └── datasource.ts          # Data normalization
│
└── deploy/
    └── docker-compose.agent.yml       # Production deployment
```

## Notable Implementations

### Thread-Safe Metrics Cache

The collector uses `ConcurrentDictionary<string, List<ContainerMetrics>>` for lock-free reads during high-frequency dashboard queries while the background polling service writes new data.

```csharp
// Simplified cache structure
ConcurrentDictionary<containerId, List<ContainerMetrics>> _cache;

// Atomic read with time-range filtering
public List<ContainerMetrics> GetMetrics(string containerId, DateTime from, DateTime to)
{
    if (_cache.TryGetValue(containerId, out var metrics))
        return metrics.Where(m => m.Timestamp >= from && m.Timestamp <= to).ToList();
    return new List<ContainerMetrics>();
}
```

### Dual Sparkline Rendering

Network RX/TX visualization uses mirrored SVG paths sharing a baseline, creating a compact bidirectional graph.

```typescript
// RX path (below baseline)
const rxPath = `M ${points.map((p, i) =>
  `${i * xStep} ${baseline + (p.rx / maxRx) * halfHeight}`
).join(' L ')}`;

// TX path (above baseline, inverted)
const txPath = `M ${points.map((p, i) =>
  `${i * xStep} ${baseline - (p.tx / maxTx) * halfHeight}`
).join(' L ')}`;
```

### Container State Machine

Precise state tracking with explicit enum values maps directly to Docker's state model:

```typescript
enum ContainerState {
  Undefined = 0,
  Invalid = 1,
  Created = 2,
  Running = 3,
  Paused = 4,
  Restarting = 5,
  Removing = 6,
  Exited = 7,
  Dead = 8
}
```

### Dynamic Unit Formatting

Network speed automatically switches between KB/s and MB/s based on magnitude:

```typescript
function formatNetworkSpeed(bytesPerSecond: number): string {
  const kbps = bytesPerSecond / 1024;
  if (kbps >= 1024) {
    return `${(kbps / 1024).toFixed(1)} MB/s`;
  }
  return `${kbps.toFixed(1)} KB/s`;
}
```

## API Endpoints (Collector)

| Endpoint | Method | Purpose |
|----------|--------|---------|
| `/api/info` | GET | Health check, version info |
| `/api/containers` | GET | List containers with metadata |
| `/api/metrics` | GET | Query metrics with filtering |
| `/api/containers/{id}/status` | GET | Single container state |
| `/api/containers/{id}/start` | POST | Start container |
| `/api/containers/{id}/stop` | POST | Stop container |
| `/api/containers/{id}/restart` | POST | Restart container |
| `/api/containers/{id}/pause` | POST | Pause container |
| `/api/containers/{id}/unpause` | POST | Unpause container |

## Metrics Query Parameters

| Parameter | Type | Description |
|-----------|------|-------------|
| `containerIds` | string[] | Filter to specific containers |
| `fields` | string[] | Field projection (cpu, memory, network, etc.) |
| `from` | ISO8601 | Start of time range |
| `to` | ISO8601 | End of time range |
| `limit` | int | Maximum data points per container |

## Performance Considerations

| Aspect | Implementation | Rationale |
|--------|----------------|-----------|
| **Polling interval** | 10 seconds | Balances freshness with Docker API load |
| **Cache retention** | 6 hours | Sufficient for monitoring without memory pressure |
| **Field projection** | Query-time filtering | Reduces network transfer for large deployments |
| **Parallel host queries** | Go goroutines | Minimizes multi-host query latency |
| **Sparkline resolution** | Client-side downsampling | Adapts to panel width |
