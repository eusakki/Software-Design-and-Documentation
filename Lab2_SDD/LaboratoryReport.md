# MessengerApp

## Laboratory Work 2  
### Messenger Implementation

Course: Software Design and Documentation

---

# Project Description

MessengerApp is a minimal messenger system implemented using ASP.NET Core Web API and SQLite.

The project demonstrates:
- modular software architecture
- REST API development
- message persistence
- integration testing
- API testing with Postman
- basic moderation/reporting functionality

The system is based on the design created in Laboratory Work 1.

---

# Implemented Features

## Core Features
- Create users
- Create conversations
- Send messages
- Retrieve message history
- SQLite database persistence
- Swagger API documentation

## Moderation Features
- Report messages
- Hide inappropriate messages
- Soft delete approach (`hidden=true`)

---

# Technologies Used

- C#
- ASP.NET Core Web API
- Entity Framework Core
- SQLite
- Swagger
- xUnit
- Postman

---

# Project Structure

```text
MessengerApp/
│
├── Controllers/
│   ├── UsersController.cs
│   ├── ConversationsController.cs
│   ├── MessagesController.cs
│   ├── ReportsController.cs
│   └── ModerationController.cs
│
├── Models/
│   ├── User.cs
│   ├── Conversation.cs
│   ├── Message.cs
│   └── Report.cs
│
├── Services/
│   ├── MessageService.cs
│   ├── ReportService.cs
│   └── ModerationService.cs
│
├── Data/
│   └── AppDbContext.cs
│
├── Tests/
│   └── IntegrationTest.cs
│
├── Migrations/
│
├── Program.cs
├── messenger.db
└── README.md
