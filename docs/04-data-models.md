# Data Models

## Entity Relationship Diagram

```
┌─────────────────┐       ┌─────────────────┐
│     Project     │       │      Demo       │
├─────────────────┤       ├─────────────────┤
│ id              │───┐   │ id              │
│ name            │   │   │ project_id      │◄──┐
│ description     │   │   │ entry_html_path │   │
│ thumbnail       │   │   │ assets_bundle   │   │
│ created_at      │   │   └─────────────────┘   │
│ updated_at      │   │                         │
└─────────────────┘   │   ┌─────────────────┐   │
                      │   │ ProjectDocument │   │
                      │   ├─────────────────┤   │
                      ├──►│ id              │   │
                      │   │ project_id      │───┤
                      │   │ filename        │   │
                      │   │ content         │   │
                      │   │ doc_type        │   │
                      │   └─────────────────┘   │
                      │                         │
                      │   ┌─────────────────┐   │
                      │   │  DemoDocument   │   │
                      │   ├─────────────────┤   │
                      └──►│ id              │   │
                          │ project_id      │───┘
                          │ filename        │
                          │ content         │
                          └─────────────────┘

┌─────────────────┐       ┌─────────────────┐
│      Slug       │       │   AdminConfig   │
├─────────────────┤       ├─────────────────┤
│ id              │       │ id              │
│ slug_value      │       │ key             │
│ entry_limit     │       │ value           │
│ current_entries │       └─────────────────┘
│ created_at      │
│ active          │
└─────────────────┘
```

## Model Definitions

### Project

Represents a portfolio project that can be showcased to visitors.

| Field | Type | Constraints | Description |
|-------|------|-------------|-------------|
| id | UUID/Integer | Primary Key | Unique identifier |
| name | String | Required, Max 255 | Display name of the project |
| description | Text | Required | Brief description shown in project list |
| thumbnail | String | Optional | Path or URL to thumbnail image |
| created_at | Timestamp | Auto-generated | Record creation time |
| updated_at | Timestamp | Auto-updated | Last modification time |

**Relationships:**
- has_one: Demo
- has_many: ProjectDocuments
- has_many: DemoDocuments

**Indexes:**
- Primary key on `id`
- Index on `created_at` for ordering

---

### Demo

Contains the demo files and configuration for a project.

| Field | Type | Constraints | Description |
|-------|------|-------------|-------------|
| id | UUID/Integer | Primary Key | Unique identifier |
| project_id | UUID/Integer | Foreign Key, Unique | Associated project |
| entry_html_path | String | Required | Relative path to entry HTML file |
| assets_bundle | String | Optional | Path to assets storage location |

**Relationships:**
- belongs_to: Project

**Notes:**
- Demo consists of static HTML files with relative navigation
- All files stored in assets_bundle directory
- entry_html_path is relative to assets_bundle

**Indexes:**
- Primary key on `id`
- Unique index on `project_id`

---

### ProjectDocument

Documentation about the actual project (not the demo).

| Field | Type | Constraints | Description |
|-------|------|-------------|-------------|
| id | UUID/Integer | Primary Key | Unique identifier |
| project_id | UUID/Integer | Foreign Key | Associated project |
| filename | String | Required | Original filename |
| content | Text | Required | Document content (searchable) |
| doc_type | String | Optional | Category (e.g., "overview", "technical") |

**Relationships:**
- belongs_to: Project

**Purpose:**
- Describes what the real/full project does
- Used by LLM to answer questions about the project
- May include technical details, features, architecture

**Indexes:**
- Primary key on `id`
- Index on `project_id`
- Full-text index on `content` (for search)

---

### DemoDocument

Documentation about the demo's capabilities and limitations.

| Field | Type | Constraints | Description |
|-------|------|-------------|-------------|
| id | UUID/Integer | Primary Key | Unique identifier |
| project_id | UUID/Integer | Foreign Key | Associated project |
| filename | String | Required | Original filename |
| content | Text | Required | Document content (searchable) |

**Relationships:**
- belongs_to: Project

**Purpose:**
- Describes what the limited demo can and cannot show
- Includes interaction hints for the LLM
- Helps LLM set appropriate expectations

**Content Guidelines:**
- List available demo pages/states
- Describe navigation paths
- Note limitations compared to full project
- Provide suggested walkthrough sequences

**Indexes:**
- Primary key on `id`
- Index on `project_id`
- Full-text index on `content` (for search)

---

### Slug

Tracking slugs for visitor access control.

| Field | Type | Constraints | Description |
|-------|------|-------------|-------------|
| id | UUID/Integer | Primary Key | Unique identifier |
| slug_value | String | Required, Unique | URL slug (e.g., "company-x-2024") |
| entry_limit | Integer | Required, Min 1 | Maximum allowed entries |
| current_entries | Integer | Default 0 | Current entry count |
| created_at | Timestamp | Auto-generated | Record creation time |
| active | Boolean | Default true | Whether slug is active |

**Validation Rules:**
- slug_value: alphanumeric with hyphens, no spaces
- entry_limit: positive integer
- current_entries: non-negative, <= entry_limit

**Methods (conceptual):**
- `is_exhausted()`: returns current_entries >= entry_limit
- `increment()`: increases current_entries by 1
- `remaining()`: returns entry_limit - current_entries

**Indexes:**
- Primary key on `id`
- Unique index on `slug_value`
- Index on `active` for filtering

---

### AdminConfig

Key-value store for admin configuration settings.

| Field | Type | Constraints | Description |
|-------|------|-------------|-------------|
| id | UUID/Integer | Primary Key | Unique identifier |
| key | String | Required, Unique | Configuration key |
| value | Text | Required | Configuration value |

**Known Keys:**

| Key | Description | Example Value |
|-----|-------------|---------------|
| llm_model | Selected LLM model identifier | "github-copilot" |
| greeting_message | Template for visitor greeting | "Welcome! I'm here to guide..." |
| admin_password_hash | Hashed admin password | (bcrypt hash) |

**Indexes:**
- Primary key on `id`
- Unique index on `key`

---

## Data Integrity Rules

### Cascade Behaviors

| Parent | Child | On Delete |
|--------|-------|-----------|
| Project | Demo | Cascade |
| Project | ProjectDocument | Cascade |
| Project | DemoDocument | Cascade |

### Business Rules

1. **Project-Demo Relationship**: Each project has at most one demo
2. **Slug Uniqueness**: No two slugs can have the same slug_value
3. **Entry Limit Enforcement**: Slugs cannot be accessed when exhausted
4. **Document Association**: Documents must belong to an existing project

### Soft Delete Considerations

For production use, consider implementing soft deletes:
- Add `deleted_at` timestamp to Project and Slug
- Filter out deleted records in normal queries
- Allow recovery of accidentally deleted items
