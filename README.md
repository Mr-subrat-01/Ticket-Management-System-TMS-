# Ticket Management System (TMS)

A multi-role ticket management platform built with ASP.NET Core and SQL Server.

## Features
- **Role-Based Access Control (RBAC):** Three distinct roles: Admin, Developer, and End User.
- **Secure Authentication:** Secure login system to protect user data and ensure authorized access.
- **Interactive Dashboard:** High-level overview and analytics of ticket statuses and project metrics.
- **Complete Ticket Lifecycle:** End-to-end management from creation, assignment, and resolution to final review.
- **Detailed Ticket View:** In-depth view of individual tickets with status tracking.
- **Ticket Management:** View tickets list in pagination view.
- **User & Project Management:** Admin capabilities to manage system users, roles, and associated projects.
- **Developer Workflow:** Developers can easily pick up, track, and resolve assigned tickets.
- **End User Portal:** End Users can seamlessly raise new tickets and track the progress of their reported issues.

## Tech Stack
- Backend: ASP.NET Core, C#, Web API
- Database: SQL Server
- Frontend: Angular / HTML, CSS

## Getting Started

### Prerequisites
- .NET 8 SDK
- SQL Server
- Visual Studio 2022

### Setup
1. Clone the repository
   git clone https://github.com/Mr-subrat-01/Ticket-Management-System-TMS-.git
2. Update the connection string in appsettings.json
3. Run database migrations
   dotnet ef database update
4. Run the project
   dotnet run

## Screenshots

### Login Page
![Login](Screenshots/login.png)

### Dashboard
![Dashboard](Screenshots/dashbaord.png)

### Tickets List
![Tickets](Screenshots/tickets.png)

### Ticket Details
![Ticket Details](Screenshots/ticket-details.png)

### User Management
![User Management](Screenshots/users.png)