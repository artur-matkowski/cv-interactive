# Use Cases

## Home Lab Dashboard Integration

**Actor**: Home Lab enthusiast with existing Grafana setup

**Goal**: Add Docker container monitoring to existing dashboard showing sensor data, network stats, and other metrics

**Flow**:
1. Deploy collector agent container on Docker host
2. Install panel and datasource plugins in Grafana
3. Add datasource with collector URL
4. Create new panel using Docker Metrics visualization
5. Configure which containers and metrics to display
6. Place panel alongside existing sensor/database panels

**Outcome**: Single unified dashboard showing all home lab metrics. No context-switching between monitoring tools. Docker container status visible alongside room temperature, NAS health, and other home lab metrics.

---

## Multi-Host Container Monitoring

**Actor**: Self-hoster running services across multiple machines

**Goal**: Monitor all Docker containers from a central Grafana instance

**Flow**:
1. Deploy collector agent on each Docker host (Host A, Host B, Host C)
2. Configure datasource with all collector URLs
3. Create dashboard panel
4. View containers grouped by host with host health badges
5. Expand/collapse host sections as needed
6. Drill into specific containers via sparkline trends

**Outcome**: Central visibility into entire container infrastructure. Quickly identify which host has problems. Compare resource usage across hosts.

---

## Container Incident Response

**Actor**: Developer or operator responding to alert

**Goal**: Diagnose and remediate container issue without leaving Grafana

**Flow**:
1. Receive alert (from separate alerting system)
2. Open Docker Metrics panel
3. Locate affected container (visual state indicator shows red)
4. Review sparklines for recent trends (memory growing? CPU spiking?)
5. Click restart button on container card
6. Confirm action in dialog
7. Watch spinner until container restarts
8. Verify container returns to healthy state (green indicator)

**Outcome**: Incident resolved in under a minute without opening terminal or SSH. Action documented in dashboard interaction history.

---

## Public Dashboard for Shared Infrastructure

**Actor**: Community server admin sharing status with users

**Goal**: Display container status publicly without exposing control capabilities

**Flow**:
1. Configure datasource in Grafana (not panel direct mode)
2. Create dashboard using datasource queries
3. Disable container control buttons in panel options
4. Share dashboard publicly via Grafana's sharing feature
5. Users view real-time container status
6. Control actions remain unavailable (datasource mode only)

**Outcome**: Transparent status page for community. Users see if services are running. No risk of unauthorized container manipulation.

---

## Resource Capacity Planning

**Actor**: Home Lab operator planning hardware upgrades

**Goal**: Understand resource utilization trends to justify upgrades

**Flow**:
1. Open Docker Metrics dashboard
2. Set time range to past week
3. Review memory usage sparklines across all containers
4. Identify containers consistently near memory limits
5. Check CPU pressure metrics (PSI) for contention
6. Note which hosts show highest utilization
7. Export or screenshot for planning document

**Outcome**: Data-driven upgrade decisions. Evidence for which resources are constrained. Avoid over-provisioning by understanding actual usage patterns.

---

## Development Environment Monitoring

**Actor**: Developer running local Docker Compose stack

**Goal**: Monitor resource usage of development containers during testing

**Flow**:
1. Start collector agent alongside development stack
2. Open Grafana dashboard during load testing
3. Watch real-time resource consumption
4. Identify containers with memory leaks (growing sparkline)
5. Spot CPU-intensive containers during specific operations
6. Pause non-essential containers to free resources
7. Resume containers when testing completes

**Outcome**: Performance insights during development. Catch resource issues before production deployment. Optimize container resource limits based on observed usage.

---

## Quick Health Check

**Actor**: Any user with Grafana access

**Goal**: Verify all containers are running after maintenance or restart

**Flow**:
1. Open Docker Metrics panel
2. Scan container cards for state indicators
3. Green badges = running and healthy
4. Yellow badges = starting or paused (investigate)
5. Red badges = stopped or unhealthy (action needed)
6. Click to start any stopped containers
7. Confirm all containers show green

**Outcome**: 10-second health verification. Visual scan faster than `docker ps` across multiple hosts. Immediate remediation without switching tools.
