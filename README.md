# 📇 Contacts Management System

![C#](https://img.shields.io/badge/Language-C%23-blue)
![.NET Framework](https://img.shields.io/badge/Framework-.NET%20Framework%204.8-purple)
![WinForms](https://img.shields.io/badge/UI-Windows%20Forms-green)
![SQL Server](https://img.shields.io/badge/Database-SQL%20Server-red)
![Architecture](https://img.shields.io/badge/Architecture-3--Tier-orange)
![ADO.NET](https://img.shields.io/badge/Data%20Access-ADO.NET-yellow)
![Git](https://img.shields.io/badge/Version%20Control-Git-orange)

A desktop contact management application built using **C# WinForms**, **.NET Framework 4.8**, **SQL Server**, and a **3-Tier Architecture**.

The application allows users to manage contacts, including personal information, country selection, and profile images through a clean desktop interface.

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
- Database
- Installation
- Project Structure
- Notes
- Future Improvements
- Contact

---

# 🚀 Features

## 👥 Contact Management

Manage all contacts stored in the database.

Features

- Display all contacts
- Add new contacts
- Update existing contacts
- Delete contacts
- Store contact images
- Display contact details

---

## 🌍 Country Management

Each contact is linked to a country.

Features

- Load countries from the database
- Select country while creating or editing contacts

---

## 🖼 Image Support

The application supports profile pictures.

Features

- Select image from local storage
- Store image path in the database
- Display contact image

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
|----------|------------|
| Language | C# |
| Framework | .NET Framework 4.8 |
| UI | Windows Forms |
| Database | Microsoft SQL Server |
| Data Access | ADO.NET |
| SQL Provider | System.Data.SqlClient |
| Architecture | 3-Tier Architecture |
| IDE | Visual Studio |
| Version Control | Git & GitHub |

---

# 🏛 Architecture

The project follows a classic **3-Tier Architecture**.

```text
           +---------------------------+
           |   Presentation Layer      |
           | ContactsPresentationLayer |
           +-------------+-------------+
                         |
                         ▼
           +---------------------------+
           |    Business Layer         |
           | ContactBusinessLayer      |
           +-------------+-------------+
                         |
                         ▼
           +---------------------------+
           |   Data Access Layer       |
           | ContactsDataAccessLayer   |
           +-------------+-------------+
                         |
                         ▼
           +---------------------------+
           |       SQL Server          |
           |       ContactsDB          |
           +---------------------------+
```

---

## 🖥 Presentation Layer

Project

```text
ContactsPresentationLayer
```

Responsibilities

- Windows Forms interface
- User interaction
- Input validation
- Display contacts
- Manage contact forms

Main Forms

```text
frmListContacts
frmAddEditContact
```

---

## ⚙️ Business Layer

Project

```text
ContactBusinessLayer
```

Responsibilities

- Business logic
- Contact validation
- CRUD operations
- Country management

Main Classes

```text
clsContact
clsCountry
```

---

## 🗄 Data Access Layer

Project

```text
ContactsDataAccessLayer
```

Responsibilities

- SQL Server communication
- Execute CRUD operations
- Retrieve contacts
- Retrieve countries
- Database connection management

Main Classes

```text
clsContactDataAccess
clsCountryData
clsDataAccessSettings
```

---

# 🗄 Database

The application uses

```text
Microsoft SQL Server
```

Database

```text
ContactsDB
```

Main Tables

```text
Contacts
Countries
```

The application stores

- Contact information
- Country information
- Image paths
---

# ⚙ Installation

## Requirements

Before running the application, make sure you have:

- Windows
- Visual Studio 2022 (or newer)
- .NET Framework 4.8 Developer Pack
- Microsoft SQL Server
- SQL Server Management Studio (SSMS)

---

## Setup

1. Clone the repository.

```bash
git clone https://github.com/Albarafahed/Contact.git
```

2. Open the solution.

```text
Contacts.sln
```

3. Create the database.

The repository includes a SQL Server database script.

```text
Database
└── ContactsDB.sql
```

Open the script using **SQL Server Management Studio (SSMS)** and execute it to create the **ContactsDB** database.

> If your repository does **not** include a database script, remove this step and create the database manually.

4. Configure the connection string.

Open:

```text
ContactsDataAccessLayer
└── clsDataAccessSettings.cs
```

Update the connection string to match your SQL Server instance.

5. Build and run the solution.

---

# ▶ Running the Project

After completing the installation:

- Build the solution.
- Set **ContactsPresentationLayer** as the Startup Project.
- Press **F5** (or click **Start**) to launch the application.

The application starts from:

```text
Program.cs
      │
      ▼
frmListContacts
```

---

# 📂 Project Structure

```text
Contacts
│
├── ContactsPresentationLayer
│   ├── frmListContacts
│   ├── frmAddEditContact
│   ├── Program.cs
│   └── App.config
│
├── ContactBusinessLayer
│   ├── clsContact
│   └── clsCountry
│
├── ContactsDataAccessLayer
│   ├── clsContactDataAccess
│   ├── clsCountryData
│   └── clsDataAccessSettings
│
├── Database
│   └── ContactsDB.sql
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

- Desktop Windows Forms application.
- Uses Microsoft SQL Server.
- Built using a 3-Tier Architecture.
- Uses ADO.NET for database access.
- Stores contact images as file paths.
- CRUD operations are implemented using parameterized SQL queries.

---

# 🔒 Security Notes

Current implementation:

- Uses parameterized SQL queries to reduce SQL injection risks.
- Database connection information is stored in the Data Access Layer.

Possible improvements:

- Move the connection string to **App.config**.
- Encrypt sensitive configuration values.
- Improve exception logging.

---

# ⚠ Known Limitations

Current limitations include:

- No automated tests.
- No logging framework.
- No installer package.
- Connection string is stored in source code.
- Contact images are referenced by file path only.
- No user authentication system.
- No UI for managing countries.

---

# 🚀 Future Improvements

Possible future enhancements:

### Features

- Search contacts.
- Filter by country.
- Export contacts to Excel.
- Export contacts to PDF.
- Print contact list.
- Import/Export CSV.

---

### Architecture

- Implement Repository Pattern.
- Add Dependency Injection.
- Improve exception handling.

---

### Database

- Add database migration scripts.
- Include sample data.
- Move connection string to configuration.

---

### Development

- Unit Testing.
- Integration Testing.
- Logging using Serilog or NLog.

---

# 📷 Images

Application screenshots are stored in:

```text
Images
│
├── frmListContacts.png
├── frmAddContact.png
└── frmEdiContact.png
```

---

# 📚 Learning Objectives

This project demonstrates practical experience with:

- C#
- Windows Forms
- Object-Oriented Programming (OOP)
- ADO.NET
- SQL Server
- CRUD Operations
- 3-Tier Architecture
- Desktop Application Development

---

# 👤 Author

**Albara Fahed Alharissy**

.NET Developer

- GitHub: https://github.com/Albarafahed
- LinkedIn: https://www.linkedin.com/in/albara-csharp-developer/

---

# ⭐ Support

If you found this project useful, consider giving it a **⭐ Star** on GitHub.

---

# 📄 License

This repository does not currently include a LICENSE file.