# 📇 Contacts Management System

![C#](https://img.shields.io/badge/Language-C%23-blue)
![.NET](https://img.shields.io/badge/Framework-.NET%208-purple)
![WinForms](https://img.shields.io/badge/UI-Windows%20Forms-green)
![Entity Framework Core](https://img.shields.io/badge/ORM-Entity%20Framework%20Core-success)
![SQL Server](https://img.shields.io/badge/Database-SQL%20Server-red)
![Architecture](https://img.shields.io/badge/Architecture-Layered-orange)
![Repository Pattern](https://img.shields.io/badge/Pattern-Repository-yellow)
![Dependency Injection](https://img.shields.io/badge/Dependency%20Injection-Microsoft.Extensions-blueviolet)
![Database First](https://img.shields.io/badge/Database%20First-EF%20Core-success)
![SOLID](https://img.shields.io/badge/Design-SOLID-informational)
![DTO](https://img.shields.io/badge/DTO-Contracts-blue)
![Git](https://img.shields.io/badge/Version%20Control-Git-orange)

A desktop contact management application built with **C#**, **.NET 8**, **Windows Forms**, **Entity Framework Core (Database First)**, and **SQL Server** using a modern layered architecture.

The application demonstrates how to build a maintainable desktop application by separating responsibilities into multiple projects using the **Repository Pattern**, **Service Layer**, **Dependency Injection**, and **DTOs (Contracts)**.

---

# 📸 Application Preview

## 📋 Contacts List

<p align="center">
<img src="Images/frmListContacts.png" width="900">
</p>

---

## ➕ Add Contact

<p align="center">
<img src="Images/frmAddContact.png" width="900">
</p>

---

## ✏️ Edit Contact

<p align="center">
<img src="Images/frmEdiContact.png" width="900">
</p>

---

# 📑 Table of Contents

- Features
- Screenshots
- Technology Stack
- Architecture
- Solution Projects
- Dependency Injection
- Repository Pattern
- Contracts (DTOs)
- Entity Framework Core
- Database
- Installation
- Running the Project
- Project Structure
- Notes
- Future Improvements
- Learning Objectives
- Author
- License

---
# ✨ Key Concepts

This project demonstrates the implementation of several software engineering concepts commonly used in modern .NET applications.

- Layered Architecture
- Repository Pattern
- Service Layer
- Dependency Injection
- Entity Framework Core
- Database First Approach
- Data Transfer Objects (DTOs)
- Reflection-based Dependency Registration
- Constructor Injection
- Asynchronous Programming
- LINQ Queries
- WinForms Navigation Service
- Separation of Concerns (SoC)
- SOLID Principles

# 🚀 Features

## 👥 Contact Management

Manage contacts through a simple desktop interface.

### Features

- Display all contacts
- Add new contacts
- Edit existing contacts
- Delete contacts
- View contact details
- Store profile images
- Country selection

---

## 🌍 Country Management

Each contact is linked to a country stored in the database.

### Features

- Load countries from SQL Server
- Select country while creating contacts
- Update country information for existing contacts

---

## 🖼 Image Support

Each contact can have a profile picture.

### Features

- Browse images from disk
- Save image path to the database
- Display saved images
- Remove assigned image

---

## 🧱 Modern Architecture

Unlike the original version of the project, this version follows a modern layered architecture.

### Features

- Repository Pattern
- Service Layer
- Dependency Injection
- DTOs (Contracts)
- Entity Framework Core
- Database First
- Automatic Dependency Registration
- WinForms Navigation Service

---

# 🖼 Screenshots

## 📋 Contacts List

<p align="center">
<img src="Images/frmListContacts.png" width="850">
</p>

---

## ➕ Add Contact

<p align="center">
<img src="Images/frmAddContact.png" width="850">
</p>

---

## ✏️ Edit Contact

<p align="center">
<img src="Images/frmEdiContact.png" width="850">
</p>

---

# 🛠 Technology Stack

| Category | Technology |
|-----------|------------|
| Language | C# |
| Framework | .NET 8 |
| UI | Windows Forms |
| ORM | Entity Framework Core |
| Database | Microsoft SQL Server |
| Database Approach | Database First |
| Dependency Injection | Microsoft.Extensions.DependencyInjection |
| Configuration | Microsoft.Extensions.Configuration |
| Architecture | Layered Architecture |
| Pattern | Repository Pattern |
| IDE | Visual Studio 2022 |
| Version Control | Git & GitHub |

---

# 🏛 Architecture

The application follows a **Layered Architecture**, where each project has a single responsibility. This separation makes the application easier to maintain, extend, and test.

<p align="center">
<img src="Images/Architecture.png" width="850">
</p>


```text
                         +------------------------------------------------+
                         |          Presentation Layer                    |
                         | ContactsSystem.Presentation.WinForms           |
                         +------------------------+-----------------------+
                                                  │
                                                  ▼
                         +------------------------------------------------+
                         |               Service Layer                    |
                         |        ContactsSystem.Services                 |
                         +------------------------+-----------------------+
                                                  │
                                                  ▼
                         +------------------------------------------------+
                         |             Repository Layer                   |
                         |       ContactsSystem.Repository                |
                         +------------------------+-----------------------+
                                                  │
                                                  ▼
                         +------------------------------------------------+
                         |      Entity Framework Core Layer               |
                         |         ContactsSystem.EFCore                  |
                         +------------------------+-----------------------+
                                                  │
                                                  ▼
                         +------------------------------------------------+
                         |                SQL Server                      |
                         |                 ContactsDB                     |
                         +------------------------------------------------+

                   ▲
                   │
       +-----------------------------+
       |     ContactsSystem.Contracts|
       |        (DTOs / Contracts)   |
       +-----------------------------+

                   ▲
                   │
       +-----------------------------+
       |   ContactsSystem.Bootstrapper|
       | Dependency Injection Setup   |
       +-----------------------------+
```

---

## Architecture Overview

The solution is organized into independent projects, each responsible for a specific part of the application.

| Project | Responsibility |
|---------|----------------|
| **ContactsSystem.Presentation.WinForms** | Windows Forms user interface and navigation |
| **ContactsSystem.Services** | Business logic and application rules |
| **ContactsSystem.Repository** | Data access using the Repository Pattern |
| **ContactsSystem.EFCore** | Entity Framework Core DbContext and entity models |
| **ContactsSystem.Contracts** | Data Transfer Objects (DTOs) shared between layers |
| **ContactsSystem.Bootstrapper** | Dependency Injection and application configuration |

---

## Data Flow

Every request follows the same flow:

```text
User
   │
   ▼
Windows Forms
   │
   ▼
Services
   │
   ▼
Repositories
   │
   ▼
Entity Framework Core
   │
   ▼
SQL Server
```

The Presentation layer never communicates directly with Entity Framework Core or SQL Server. All communication passes through the Service and Repository layers, ensuring a clean separation of concerns.

---

## Design Principles

The project follows several software engineering principles:

- Single Responsibility Principle (SRP)
- Dependency Inversion Principle (DIP)
- Separation of Concerns (SoC)
- Constructor Dependency Injection
- Repository Pattern
- Layered Architecture
- DTO-based communication between layers

---

## Why this Architecture?

Separating responsibilities into dedicated projects provides several benefits:

- Better maintainability
- Easier testing
- Lower coupling
- Clear separation of concerns
- Easier scalability
- Reusable business logic
- Cleaner presentation layer

The user interface is completely isolated from the data access implementation, making future changes significantly easier.

---

# 🖥 ContactsSystem.Presentation.WinForms

The Presentation project contains the application's user interface.

### Responsibilities

- Display application screens
- Handle user interaction
- Input validation
- Call the Service Layer
- Navigate between forms
- Display messages to the user

### Main Forms

```text
frmListContacts
frmAddEditContact
```

### Navigation

The project uses a custom **Form Navigator** registered through Dependency Injection.

Instead of creating forms directly:

```csharp
new frmAddEditContact(...)
```

forms are created through the DI container:

```csharp
_navigator.ShowDialog<frmAddEditContact>(contactId);
```

This keeps the presentation layer loosely coupled and allows constructor injection inside every form.

---

# ⚙️ ContactsSystem.Bootstrapper

The Bootstrapper project is responsible for configuring the application's infrastructure.

### Responsibilities

- Register DbContext
- Register repositories
- Register services
- Configure Dependency Injection
- Read configuration
- Automatically register implementations

Instead of manually writing:

```csharp
services.AddScoped<IContactRepository, ContactRepository>();
services.AddScoped<ICountryRepository, CountryRepository>();
```

repositories and services are registered automatically using reflection.

This makes the application easier to maintain as it grows.

---

# 🧠 ContactsSystem.Services

The Services project contains the application's business logic.

### Responsibilities

- Validate business rules
- Coordinate repositories
- Perform CRUD operations
- Convert entities to DTOs
- Keep the UI independent from data access

### Main Services

```text
ContactService
CountryService
```

The Presentation layer communicates only with the Services layer.

It has no knowledge of Entity Framework Core or SQL Server.

---

# 🗄 ContactsSystem.Repository

The Repository project is responsible for all database operations.

### Responsibilities

- Query SQL Server
- Add records
- Update records
- Delete records
- Retrieve entities
- Map entities to DTOs

### Repository Interfaces

```text
IContactRepository
ICountryRepository
```

### Repository Implementations

```text
ContactRepository
CountryRepository
```

The Services layer depends only on repository interfaces, not concrete implementations.

This follows the Dependency Inversion Principle.

---

# 📄 ContactsSystem.Contracts

The Contracts project contains all Data Transfer Objects (DTOs).

DTOs are used to transfer data between layers without exposing Entity Framework entities.

### Contact DTOs

```text
ContactDto
CreateContactDto
```

### Country DTOs

```text
CountryDto
```

Using DTOs provides several benefits:

- Keeps Entity Framework isolated
- Prevents exposing database entities
- Simplifies data transfer
- Makes validation easier
- Improves maintainability

---

# 🗃 ContactsSystem.EFCore

The EFCore project contains the database implementation.

### Responsibilities

- DbContext
- Entity Classes
- Entity Relationships
- SQL Server Connection
- Database Configuration

### Main Classes

```text
ContactsDbContext
```

### Entities

```text
Contact
Country
```

This project is the only project that knows about Entity Framework Core.

---

# 🗄 Database

The application uses:

```text
Microsoft SQL Server
```

Database name:

```text
ContactsDB
```

### Main Tables

```text
Contacts
Countries
```

The database stores:

- Contact information
- Countries
- Profile image paths

---

# 🏗 Entity Framework Core

This project follows the **Database First** approach.

The database schema is created first, and Entity Framework Core generates the DbContext and entity classes.

Benefits of Database First include:

- Ideal for existing databases
- Easy synchronization with SQL Server
- Automatic entity generation
- Navigation properties
- LINQ support
- Change Tracking
- Async database operations

---

# 🗂 Repository Pattern

All database operations are implemented using the Repository Pattern.

Instead of calling Entity Framework directly from the UI:

```text
Presentation
    ↓
Repository
```

the application follows this flow:

```text
Presentation
      ↓
Services
      ↓
Repository
      ↓
Entity Framework Core
      ↓
SQL Server
```

This improves maintainability and testability while keeping responsibilities separated.

---

# 💉 Dependency Injection

The application uses Microsoft's built-in Dependency Injection container.

Services are registered during application startup.

Examples include:

- DbContext
- Repositories
- Services
- Forms
- Navigation service

Constructor Injection is used throughout the solution, eliminating the need for manually creating dependencies.

---

# ⚙ Installation

## Requirements

Before running the application, make sure you have:

- Windows
- Visual Studio 2022 (or newer)
- .NET 8 SDK
- Microsoft SQL Server
- SQL Server Management Studio (SSMS)

---

## Setup

### 1. Clone the repository

```bash
git clone https://github.com/Albarafahed/Contact.git
```

---

### 2. Open the solution

```text
Contacts.sln
```

---

### 3. Create the database

Execute the SQL script included with the project to create the **ContactsDB** database.

---

### 4. Configure the connection string

Open:

```text
ContactsSystem.Presentation.WinForms
    └── appsettings.json
```

Update the connection string to match your SQL Server instance.

Example:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=ContactsDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

---

### 5. Build and run

Build the solution and start the application.

---

# ▶ Running the Project

After completing the setup:

1. Build the solution.
2. Set **ContactsSystem.Presentation.WinForms** as the Startup Project.
3. Press **F5**.

Application startup flow:

```text
Program.cs
      │
      ▼
Dependency Injection
      │
      ▼
frmListContacts
```

---

# 📂 Project Structure

```text
Contacts
│
├── ContactsSystem.Presentation.WinForms
│   ├── Navigation
│   ├── Program.cs
│   ├── appsettings.json
│   ├── frmListContacts
│   └── frmAddEditContact
│
├── ContactsSystem.Bootstrapper
│   ├── ServiceCollectionExtensions.cs
│   └── ServiceCollectionAutoRegistration.cs
│
├── ContactsSystem.Services
│   ├── ContactService.cs
│   └── CountryService.cs
│
├── ContactsSystem.Repository
│   ├── Interfaces
│   │   ├── IContactRepository.cs
│   │   └── ICountryRepository.cs
│   │
│   └── Repositories
│       ├── ContactRepository.cs
│       └── CountryRepository.cs
│
├── ContactsSystem.Contracts
│   ├── Contacts
│   │   ├── ContactDto.cs
│   │   └── CreateContactDto.cs
│   │
│   └── Countries
│       └── CountryDto.cs
│
├── ContactsSystem.EFCore
│   ├── ContactsDbContext.cs
│   ├── Data
│   │   └── DbContextFactory.cs
│   │
│   └── Entities
│       ├── Contact.cs
│       └── Country.cs
│
├── Images
│   ├── frmListContacts.png
│   ├── frmAddContact.png
│   └── frmEdiContact.png
│
└── README.md
```

---

# 📝 Notes

- Built with **.NET 8** and **Windows Forms**.
- Uses **Entity Framework Core** with the **Database First** approach.
- Follows a layered architecture with clear separation of concerns.
- Implements the **Repository Pattern** to isolate data access.
- Uses **Dependency Injection** throughout the application.
- Stores profile images as file paths in the database.
- Uses asynchronous database operations where appropriate.

---

# 🔒 Security Notes

Current implementation:

- Uses Entity Framework Core to execute parameterized SQL queries.
- Stores the connection string in `appsettings.json`.
- Database access is encapsulated within repositories.
- UI never communicates directly with the database.

Possible improvements:

- Encrypt sensitive configuration values.
- Add centralized exception logging.
- Secure image storage.
- Introduce authentication and authorization.

---

# ⚠ Current Limitations

The project is intentionally kept simple for learning purposes.

Current limitations include:

- No search functionality.
- No filtering by country.
- No pagination.
- No logging framework.
- No unit tests.
- No authentication system.
- Images are stored as file paths.
- Countries can only be managed directly from the database.

---

# 🚀 Future Improvements

## User Experience

- Search contacts
- Filter by country
- Sort contacts
- Pagination
- Dark mode
- Better validation messages

---

## Features

- Export to Excel
- Export to PDF
- Print contacts
- Import/Export CSV
- Drag & Drop image upload
- Multiple phone numbers
- Favorite contacts

---

## Architecture

- Unit of Work Pattern
- AutoMapper
- FluentValidation
- MediatR (CQRS)
- Generic Repository
- Global Exception Handling
- Logging with Serilog

---

## Database

- Soft Delete
- Audit Fields
- Optimistic Concurrency
- Seed Data
- Database Migrations

---

## Testing

- Unit Tests
- Integration Tests
- Repository Tests
- Service Layer Tests

---

# 📚 Learning Objectives

This project demonstrates practical experience with:

- C#
- .NET 8
- Windows Forms
- Entity Framework Core
- Database First
- SQL Server
- LINQ
- Async Programming
- Dependency Injection
- Repository Pattern
- Service Layer
- DTO (Data Transfer Object)
- Layered Architecture
- SOLID Principles
- Clean Code
- CRUD Operations
- Reflection-based Service Registration
- Git & GitHub

---

# 👤 Author

**Albara Fahed Alharissy**

.NET Developer

- GitHub: https://github.com/Albarafahed
- LinkedIn: https://www.linkedin.com/in/albara-csharp-developer/

---

# ⭐ Support

If you found this project useful, consider giving it a **⭐ Star** on GitHub.

Feedback, suggestions, and contributions are always welcome.

---

# 📄 License

This repository currently does not include a license file.

Feel free to use this project for learning and educational purposes.