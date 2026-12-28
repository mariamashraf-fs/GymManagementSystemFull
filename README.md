# Gym Management System

A full-stack **ASP.NET Core MVC** web application for managing gym operations, including staff authentication, members, memberships, trainers, plans, and sessions.

> Built as a course project during the **Full Stack .NET Web Development Diploma** at **Route Academy**.

## Features & Modules
- **Authentication & Authorization:** Staff login, role-based access control, forgot/reset password flow, and initial admin data seeding using ASP.NET Core Identity.
- **Members & Memberships:** Manage member profiles, membership plans, and member photo uploads.
- **Trainers & Sessions:** Organize trainers, schedules, and gym sessions.
- **Dashboard:** Staff dashboard for viewing and managing core gym data.
- **Secure File Handling:** Uploaded member photos are stored outside `wwwroot` (using `ContentRootPath`) and validated for file size (max 5 MB) and allowed extensions (`.jpg`, `.png`, `.jpeg`), then served via stream.
- **Email Service:** SMTP email configuration support for password reset notifications.

## Tech Stack
- **Backend:** ASP.NET Core MVC, C#, Entity Framework Core
- **Database:** SQL Server (Code-First with Migrations & Data Seeding)
- **Authentication:** ASP.NET Core Identity
- **Frontend:** Razor Views, HTML5, CSS3, Bootstrap, Bootstrap Icons, jQuery Validation
- **Architecture & Patterns:** Layered structure using Repositories, Services, ViewModels, and Mapping Profiles

## Project Structure

```text
GymManagementSystemFull/
├── Configurations/         # EF Core entity configurations
├── Contexts/               # Application DbContext
├── Controllers/            # MVC Controllers (Account, Members, Trainers, etc.)
├── DataSeeding/            # Initial roles & admin seeding
├── Entities/               # Domain entities
├── Extensions/             # Service registration extensions
├── MailHelpers/            # Email sending helpers
├── Migrations/             # EF Core migrations
├── Models/                 # Shared models
├── Profiles/               # Object mapping profiles
├── Repositories/           # Data access implementations & contracts
├── Services/               # Business logic & AttachmentService
├── Settings/               # Strongly-typed configuration settings (e.g. MailSettings)
├── Templates/              # Email/HTML templates
├── ViewModels/             # UI ViewModels with validation
├── Views/                  # Razor Views & shared layouts
└── wwwroot/                # Static assets (CSS, JS, images, Bootstrap & Icons)
```

## Getting Started

### Prerequisites
- .NET 9 SDK
- SQL Server
- EF Core CLI (`dotnet tool install --global dotnet-ef`)

### Setup
1. Clone the repository:
   ```bash
   git clone https://github.com/mariamashraf-fs/GymManagementSystemFull.git
   ```
2. Set your SQL Server connection string in `appsettings.Development.json` (default is `.\SQLEXPRESS`).
3. Configure mail settings using **User Secrets**.
4. From the web project folder (`GymManagementSystemFull`), run:
   ```bash
   dotnet ef database update
   dotnet run
   ```
