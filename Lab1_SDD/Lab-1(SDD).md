# Laboratory Work 1
## Designing a Messaging System

### **🔹 Variant 10 — Moderation & Reporting**
Focus: business logic and governance

Additional requirements:
- Users can report messages
- Moderators can hide or review content

Key questions:
- Soft delete vs hard delete
- Audit trail and role separation

---
## Part 1 — Component Diagram

### Required components
- Client
- Backend API
- Message Service
- Database
- Delivery mechanism
### Additional
- Moderation Sevice
- Report Service
- Auth / Role-based Access Control (RBAC)
- Audit Log Service

```mermaid
graph LR
  Client --> API
  ModeratorClient --> API

  API --> AuthService
  API --> MessageService
  API --> ReportService
  API --> ModerationService

  MessageService --> MessageDB[(Messages DB)]
  ReportService --> ReportDB[(Reports DB)]
  ModerationService --> MessageDB
  ModerationService --> AuditLogService

  MessageService --> Queue
  Queue --> DeliveryService
  DeliveryService --> Client

  AuditLogService --> AuditDB[(Audit Log DB)]
```

---

## Part 2 — Sequence Diagram

### Scenario
User A **sends message**
User B **reports it**
Moderator **hides the message**

```mermaid
sequenceDiagram
  participant A as User A
  participant B as User B
  participant API
  participant Msg as Message Service
  participant Report as Report Service
  participant Mod as Moderation Service
  participant DB
  participant Audit

  A->>API: POST /messages
  API->>Msg: createMessage()
  Msg->>DB: save(message)

  B->>API: POST /reports
  API->>Report: createReport()
  Report->>DB: save(report)

  Moderator->>API: Review report
  API->>Mod: reviewReport()
  Mod->>DB: update message (hidden=true)
  Mod->>Audit: log moderation action
```

---

## Part 3 — State Diagram

### Object
`Report`

### Task
Describe the **report lifecycle**

```mermaid
stateDiagram-v2
  [*] --> Created
  Created --> UnderReview
  UnderReview --> Approved
  UnderReview --> Rejected
  Approved --> ActionTaken
  ActionTaken --> Closed
  Rejected --> Closed
```

---

## Part 4 — ADR (Architecture Decision Record)

```markdown
# ADR-001: Use Soft Delete for Moderated Messages

## Status
Accepted

## Context
Users can report messages. Moderators may need to hide inappropriate content.
The system must support audit trail and possible appeal process.

## Decision
We use soft delete (hidden flag) instead of hard delete.

Messages are marked as:
- hidden=true
- hiddenByModerator=true

They remain stored in the database.

## Alternatives
- Hard delete (physically remove message)
- Archive to separate table

## Consequences

+ Enables audit trail
+ Allows appeals
+ Preserves evidence
+ Supports legal compliance

- Increased storage usage
- More complex queries (must filter hidden content)
```
