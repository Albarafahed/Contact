# 📇 Contacts Management System

![C#](https://img.shields.io/badge/Language-C%23-blue)
![.NET Framework](https://img.shields.io/badge/Framework-.NET%20Framework%204.8-purple)
![SQL Server](https://img.shields.io/badge/Database-SQL%20Server-red)
![Architecture](https://img.shields.io/badge/Architecture-3--Tier-green)
![Data Access](https://img.shields.io/badge/Data%20Access-ADO.NET-orange)
![Git](https://img.shields.io/badge/Version%20Control-Git-orange)

A desktop contact management application built using **C# WinForms**, **SQL Server**, and a **3-Tier Architecture**.

The application allows users to manage contacts, store personal information, assign countries, and perform CRUD operations through separated Presentation, Business, and Data Access layers.

---

# 📑 Table of Contents

* [Features](#-features)
* [Technology Stack](#-technology-stack)
* [Architecture](#-architecture)
* [Database](#-database)
* [Installation](#-installation)
* [Project Structure](#-project-structure)
* [Notes](#-notes)
* [Future Improvements](#-future-improvements)
* [Contact](#-contact)

---

# 🚀 Features

## 👤 Contact Management

* Display all contacts in a DataGridView.
* Select a contact to view its details.
* Add new contacts.
* Edit existing contacts.
* Delete contacts with confirmation.

Contact information includes:

* First Name
* Last Name
* Email
* Phone
* Address
* Date of Birth
* Country
* Image Path

---

## 🌍 Country Support

* Load countries from the database.
* Display countries in the contact Add/Edit form.
* Find CountryID based on selected country name.

---

## 🖼 Image Handling

* Select an image file using OpenFileDialog.
* Store the image file path in the database.
* Display the image using PictureBox when an image path exists.

---

# 🛠 Technology Stack

| Category | Technology |
|----------|------------|
| Language | C# |
| Framework | .NET Framework 4.8 |
| UI | Windows Forms |
| Database | Microsoft SQL Server |
| Data Access | ADO.NET |
| Data Provider | System.Data.SqlClient |
| Architecture | 3-Tier Architecture |
| Version Control | Git & GitHub |

---

# 🏛 Architecture

The application follows a **3-Tier Architecture**:

```
Presentation Layer
        |
        ↓
Business Layer
        |
        ↓
Data Access Layer
        |
        ↓
SQL Server Database
```

---

## Presentation Layer

Project:

```
ContactsPresentationLayer
```

Responsibilities:

* Provides the Windows Forms user interface.
* Handles user interaction.
* Displays contact information.

Main forms:

```
frmListContacts
frmAddEditContact
```

---

## Business Layer

Project:

```
ContactBusinessLayer
```

Responsibilities:

* Contains business objects.
* Handles contact and country operations.

Main classes:

```
clsContact
clsCountry
```

---

## Data Access Layer

Project:

```
ContactsDataAccessLayer
```

Responsibilities:

* Communicates with SQL Server.
* Executes database operations.
* Provides CRUD operations.

Main classes:

```
clsContactData
clsCountryData
clsDataAccessSettings
```

---

# 🔄 Data Access Operations

The Data Access Layer provides CRUD operations for:

## Contacts

* GetAllContacts
* AddNewContact
* UpdateContact
* DeleteContact

## Countries

* GetAllCountries
* AddNewCountry
* UpdateCountry
* DeleteCountry
* FindCountry

---

# 🗄 Database

The application uses:

```
SQL Server Database
```

Database name expected by the application:

```
ContactsDB
```

Tables used:

```
Contacts
Countries
```

Database operations are performed using:

```
ADO.NET
System.Data.SqlClient
```

The repository does not include database creation or migration scripts.

---

# ⚙ Installation

## Requirements

Install:

* Visual Studio
* .NET Framework 4.8
* Microsoft SQL Server

---

## Setup

1. Create or restore the SQL Server database:

```
ContactsDB
```

2. Create the required tables:

```
Contacts
Countries
```

3. Update the connection string in:

```
ContactsDataAccessLayer
└── clsDataAccessSettings.cs
```

4. Open the solution in Visual Studio.

5. Set:

```
ContactsPresentationLayer
```

as the startup project.

6. Build and run the application.

---

# 📂 Project Structure

```
Contacts
│
├── ContactsPresentationLayer
│   ├── Program.cs
│   ├── frmListContacts
│   └── frmAddEditContact
│
├── ContactBusinessLayer
│   ├── clsContact
│   └── clsCountry
│
├── ContactsDataAccessLayer
│   ├── clsContactData
│   ├── clsCountryData
│   └── clsDataAccessSettings
│
└── README.md
```

---

# 📝 Notes

* The application is a desktop Windows Forms application.
* Data persistence is handled through SQL Server.
* The Data Access Layer uses ADO.NET.
* Connection string configuration is stored in the source code.
* No automated tests are included.
* No database creation scripts are included.
* No dedicated user interface exists for managing countries.

---

# 🔮 Future Improvements

Possible improvements based on current limitations:

* Move database configuration outside source code.
* Add automated testing.
* Add a logging mechanism.
* Improve error handling.
* Add a dedicated country management interface.

---

# 📧 Contact

**Albara Fahed Alharissy**

Software Engineer | C# .NET Developer

LinkedIn:

https://www.linkedin.com/in/albara-csharp-developer/

GitHub:

https://github.com/Albarafahed
