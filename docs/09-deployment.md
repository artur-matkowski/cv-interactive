# Deployment

## Docker Requirements

### Single Container Design

The application is packaged as a single Docker image containing all necessary components:

- Application server
- Static file serving
- Database migrations
- File upload handling

### Multi-Stage Build

Recommended Dockerfile structure (conceptual):

```dockerfile
# Stage 1: Build
FROM base-image AS builder
# Install dependencies
# Build application
# Prepare assets

# Stage 2: Runtime
FROM runtime-image AS runtime
# Copy built application
# Configure runtime environment
# Set entrypoint

EXPOSE 443
```

### Environment Variables

| Variable | Required | Description | Example |
|----------|----------|-------------|---------|
| DATABASE_URL | Yes | PostgreSQL connection string | <DATABASE_URL_REDACTED> |
| LLM_API_KEY | Yes | API key for LLM provider | sk-... |
| ADMIN_PASSWORD | Yes | Initial admin password (hashed on first run) | secure-password-here |
| SECRET_KEY | Yes | Application secret for sessions | random-64-char-string |
| ALLOWED_HOSTS | No | Allowed hostnames | portfolio.example.com |
| TLS_CERT_PATH | No | Path to TLS certificate | /certs/cert.pem |
| TLS_KEY_PATH | No | Path to TLS private key | /certs/key.pem |

---

## Docker Compose Structure

### Basic Configuration

```yaml
version: '3.8'

services:
  app:
    image: ghcr.io/{owner}/cv-interactive:latest
    container_name: cv-interactive-app
    environment:
      - DATABASE_URL=postgres://portfolio:${DB_PASSWORD}@db:${DB_PORT}/portfolio
      - LLM_API_KEY=${LLM_API_KEY}
      - ADMIN_PASSWORD=${ADMIN_PASSWORD}
      - SECRET_KEY=${SECRET_KEY}
    ports:
      - "443:443"
      - "80:80"  # Optional: redirect to HTTPS
    volumes:
      - demo_uploads:/app/demos
      - doc_uploads:/app/docs
      - certs:/app/certs:ro
    depends_on:
      db:
        condition: service_healthy
    restart: unless-stopped
    healthcheck:
      test: ["CMD", "curl", "-f", "http://localhost:8080/health"]
      interval: 30s
      timeout: 10s
      retries: 3

  db:
    image: postgres:15-alpine
    container_name: cv-interactive-db
    environment:
      - POSTGRES_USER=portfolio
      - POSTGRES_PASSWORD=${DB_PASSWORD}
      - POSTGRES_DB=portfolio
    volumes:
      - pgdata:/var/lib/postgresql/data
    restart: unless-stopped
    healthcheck:
      test: ["CMD-SHELL", "pg_isready -U portfolio"]
      interval: 10s
      timeout: 5s
      retries: 5

volumes:
  demo_uploads:
    driver: local
  doc_uploads:
    driver: local
  pgdata:
    driver: local
  certs:
    driver: local
```

### Environment File (.env)

```bash
# Database
DB_PASSWORD=secure-database-password

# Application
ADMIN_PASSWORD=initial-admin-password
SECRET_KEY=generate-a-64-character-random-string-here
LLM_API_KEY=your-llm-provider-api-key

# Optional
ALLOWED_HOSTS=portfolio.example.com,www.portfolio.example.com
```

---

## Database

### PostgreSQL Configuration

- **Version**: 15 or later recommended
- **Extensions**: None required by default
- **Character Set**: UTF-8

### Migrations

Migrations are handled automatically on application startup:

```
Application Start
      │
      ▼
Check database connection
      │
      ▼
Run pending migrations
      │
      ▼
Start application server
```

### Backup Strategy

```bash
# Backup command (run from host)
docker exec cv-interactive-db pg_dump -U portfolio portfolio > backup.sql

# Restore command
docker exec -i cv-interactive-db psql -U portfolio portfolio < backup.sql
```

### Persistent Volume

Database data is stored in the `pgdata` volume:

```yaml
volumes:
  pgdata:
    driver: local
    # For production, consider using a managed volume or external storage
```

---

## File Storage

### Demo Files

Static demo files are stored in a persistent volume:

```
/app/demos/
├── proj-abc123/
│   ├── index.html
│   ├── styles/
│   └── pages/
├── proj-def456/
│   └── ...
```

### Documentation Files

Documentation can be stored in:

**Option A: File System (Volume)**
```
/app/docs/
├── proj-abc123/
│   ├── project/
│   │   ├── overview.md
│   │   └── technical.md
│   └── demo/
│       └── guide.md
```

**Option B: Database (BLOB)**
- Stored in `content` column of document tables
- No separate volume needed
- Simpler backup (single database dump)

### Volume Mounts

```yaml
volumes:
  - demo_uploads:/app/demos    # Demo HTML/CSS files
  - doc_uploads:/app/docs      # Documentation files (if using file system)
```

---

## HTTPS Configuration

### Option 1: Application-Level TLS

The application handles TLS termination directly:

```yaml
environment:
  - TLS_CERT_PATH=/app/certs/cert.pem
  - TLS_KEY_PATH=/app/certs/key.pem
volumes:
  - ./certs:/app/certs:ro
```

### Option 2: Reverse Proxy (Recommended)

Use a reverse proxy like Traefik, Nginx, or Caddy:

```yaml
services:
  traefik:
    image: traefik:v2.10
    command:
      - "--providers.docker=true"
      - "--entrypoints.websecure.address=:443"
      - "--certificatesresolvers.letsencrypt.acme.email=admin@example.com"
      - "--certificatesresolvers.letsencrypt.acme.storage=/letsencrypt/acme.json"
      - "--certificatesresolvers.letsencrypt.acme.httpchallenge.entrypoint=web"
    ports:
      - "80:80"
      - "443:443"
    volumes:
      - /var/run/docker.sock:/var/run/docker.sock:ro
      - letsencrypt:/letsencrypt

  app:
    image: ghcr.io/{owner}/cv-interactive:latest
    labels:
      - "traefik.enable=true"
      - "traefik.http.routers.app.rule=Host(`portfolio.example.com`)"
      - "traefik.http.routers.app.tls.certresolver=letsencrypt"
    # ... rest of config
```

### Let's Encrypt

For automatic certificate management:

1. Use Traefik, Caddy, or certbot
2. Ensure domain DNS points to server
3. Configure HTTP challenge or DNS challenge
4. Certificates auto-renew

---

## Production Checklist

### Before Deployment

- [ ] Generate strong SECRET_KEY (64+ random characters)
- [ ] Set secure ADMIN_PASSWORD
- [ ] Configure LLM_API_KEY
- [ ] Set up database password
- [ ] Configure domain and DNS
- [ ] Obtain or configure TLS certificates

### After Deployment

- [ ] Verify HTTPS is working
- [ ] Test admin login
- [ ] Create first project and demo
- [ ] Create test slug
- [ ] Test visitor access via slug
- [ ] Verify LLM chat functionality
- [ ] Test demo interactions
- [ ] Set up database backups
- [ ] Configure monitoring (optional)

### Security Hardening

- [ ] Firewall: Only expose ports 80, 443
- [ ] Database: Not exposed externally
- [ ] Volumes: Proper permissions set
- [ ] Secrets: Not committed to version control
- [ ] Updates: Plan for regular image updates

---

## Scaling Considerations

### Single Instance (Default)

The default configuration runs a single application instance, suitable for:
- Personal portfolios
- Low to moderate traffic
- Simple deployment

### Horizontal Scaling (Advanced)

For higher availability:

```yaml
services:
  app:
    deploy:
      replicas: 3
    # Requires:
    # - Shared session storage (Redis)
    # - Shared file storage (S3, NFS)
    # - Load balancer
```

### Resource Recommendations

| Component | Minimum | Recommended |
|-----------|---------|-------------|
| App CPU | 0.5 cores | 1 core |
| App Memory | 512 MB | 1 GB |
| DB CPU | 0.25 cores | 0.5 cores |
| DB Memory | 256 MB | 512 MB |
| Disk (DB) | 1 GB | 5 GB |
| Disk (Files) | 1 GB | 10 GB |
