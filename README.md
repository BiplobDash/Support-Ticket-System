# 🎫 Support Ticket Management System

A role-based Support Ticket Management System built with **ASP.NET Core Web API**, **Entity Framework Core**, and **PostgreSQL**.

The system helps organizations manage customer support requests efficiently by allowing customers to create tickets, support agents to handle requests, and administrators to manage ticket assignments and priorities.

## 🚀 Key Features

### 👤 User Management
- User registration and login.
- Role-based access control (Customer, Support Agent, Admin).
- User profile management.
- Secure authentication and authorization.

### 🎫 Ticket Management
- Create support tickets with title, description, and category.
- Attach files and screenshots to tickets.
- View submitted tickets.
- Cancel unresolved tickets.
- Accept or reject assigned tickets.
- View ticket details and history.

### 📊 Ticket Status & Priority
- Track ticket status:
  - Open
  - In Progress
  - Resolved
  - Closed
- Set ticket priority:
  - Low
  - Medium
  - High
- Update ticket status and priority.

### 💬 Communication
- Customer and support agent replies.
- Full conversation history.
- Ticket-based communication.

### 🔄 Ticket Assignment
- Admin can assign tickets to support agents.
- Support agents can reassign tickets to other agents.
- Agents can manage their assigned tickets.

### 🔔 Notifications
- Notifications when ticket status changes.
- Notifications when an agent replies.
- Notifications when a new ticket is assigned.

### ⭐ Rating & Feedback
- Customers can rate their support experience after ticket resolution.

### 📜 Ticket History
- Customers can view their previous tickets.
- Agents can view previously handled tickets.
- Admins can monitor all tickets.

## 🛠️ Technology Stack

| Technology | Purpose |
|---|---|
| C# | Programming Language |
| ASP.NET Core Web API | Backend Framework |
| Entity Framework Core | ORM |
| PostgreSQL | Database |
| ASP.NET Core Identity | User Management |
| JWT Authentication | Authentication |
| REST API | API Communication |

## 🏗️ Project Architecture

The project follows a layered architecture to maintain separation of concerns, maintainability, and scalability.

```text
SupportTicketSystem/
│
├── SupportTicketSystem.API/
│   ├── Controllers/
│   ├── Middleware/
│   └── Program.cs
│
├── SupportTicketSystem.Application/
│   ├── DTOs/
│   ├── Interfaces/
│   ├── Services/
│   └── Validators/
│
├── SupportTicketSystem.Domain/
│   ├── Entities/
│   ├── Enums/
│   └── Common/
│
└── SupportTicketSystem.Infrastructure/
    ├── Persistence/
    ├── Repositories/
    └── Configurations/
```

*Note: Update the folder structure according to the actual project implementation.*

## 👥 User Roles

| Role | Permissions |
|---|---|
| Customer | Create, view, cancel tickets and reply |
| Support Agent | Manage assigned tickets, reply and update status |
| Admin | Manage users, assign tickets and monitor all tickets |

## ⚙️ Getting Started

### Prerequisites

- .NET SDK
- PostgreSQL
- Visual Studio or JetBrains Rider
- Git

### 1. Clone the Repository

```bash
git clone https://github.com/YOUR_USERNAME/SupportTicketSystem.git
```

### 2. Navigate to the Project

```bash
cd SupportTicketSystem
```

### 3. Configure Database Connection

Configure your PostgreSQL connection string using .NET User Secrets or environment variables.

### 4. Apply Database Migrations

```bash
dotnet ef database update
```

### 5. Run the Application

```bash
dotnet run --project SupportTicketSystem.API
```

## 🔐 Security

- Role-based authorization.
- Secure authentication.
- Protected API endpoints.
- Input validation.
- Proper access control for ticket operations.

## 🗺️ Future Improvements

- Real-time notifications using SignalR.
- Email notifications.
- Advanced ticket filtering and searching.
- Dashboard with ticket analytics.
- File storage integration.
- Unit and integration testing.

## 👨‍💻 Author

**Biplob Dash**

Computer Science & Engineering Student | .NET Backend Developer

- GitHub: [BiplobDash](https://github.com/BiplobDash)

---

⭐ If you find this project useful, consider giving it a star!

