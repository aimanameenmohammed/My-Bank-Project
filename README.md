# 🏦 Bank Project — V2.2.0

<div align="center">

## 💳 Complete Desktop Bank Management System

**C# • .NET Framework • Windows Forms • ADO.NET • SQL Server • Three-Tier Architecture**

<br>

[![C#](https://img.shields.io/badge/C%23-.NET-512BD4?style=for-the-badge&logo=csharp&logoColor=white)](https://learn.microsoft.com/en-us/dotnet/csharp/)
[![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.7.2-512BD4?style=for-the-badge&logo=.net&logoColor=white)](https://dotnet.microsoft.com/)
[![Windows Forms](https://img.shields.io/badge/Windows%20Forms-0078D4?style=for-the-badge&logo=windows&logoColor=white)](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/)
[![ADO.NET](https://img.shields.io/badge/ADO.NET-Data%20Access-orange?style=for-the-badge)](https://learn.microsoft.com/en-us/dotnet/framework/data/adonet/)
[![SQL Server](https://img.shields.io/badge/SQL%20Server-Database-red?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)](https://www.microsoft.com/en-us/sql-server)
[![Architecture](https://img.shields.io/badge/Architecture-Three--Tier-success?style=for-the-badge)](#-architecture)
[![License](https://img.shields.io/badge/License-MIT-green?style=for-the-badge)](LICENSE)

<br>

**A major evolution of the Bank Project — rebuilt in C# and upgraded from file-based storage to a database-driven banking system using SQL Server, ADO.NET, and Three-Tier Architecture.**

</div>

---

## 🧭 Table of Contents

- [📖 About The Project](#-about-the-project)
- [🚀 What's New in V2.2.0](#-whats-new-in-v220)
- [✨ Features](#-features)
  - [👤 Client Management](#-client-management)
  - [👥 User Management](#-user-management)
  - [💰 Banking Transactions](#-banking-transactions)
  - [💱 Currency Management](#-currency-management)
  - [🔄 Currency Exchange](#-currency-exchange)
  - [🔐 Authentication & Login History](#-authentication--login-history)
  - [🛡️ Permissions & Authorization](#️-permissions--authorization)
- [🏗️ Architecture](#️-architecture)
- [🔄 Application Flow](#-application-flow)
- [🗄️ Database](#️-database)
- [⚡ Automatic Database Initialization](#-automatic-database-initialization)
- [🛠️ Technologies](#️-technologies)
- [📂 Project Structure](#-project-structure)
- [📸 Screenshots](#-screenshots)
- [🎥 Project Demonstration](#-project-demonstration)
- [🚀 Getting Started](#-getting-started)
- [🔐 Demo Login](#-demo-login)
- [📦 Dependencies](#-dependencies)
- [🧠 Concepts Applied](#-concepts-applied)
- [🎯 Project Goals](#-project-goals)
- [🔄 Project Evolution](#-project-evolution)
- [📅 Development Timeline](#-development-timeline)
- [🎓 Learning Journey](#-learning-journey)
- [🔮 Future Improvements](#-future-improvements)
- [🙏 Special Thanks](#-special-thanks)
- [📄 License](#-license)
- [👨‍💻 Author](#-author)

---

# 📖 About The Project

**Bank Project V2.2.0** is a complete desktop banking management system developed using:

- **C#**
- **.NET Framework 4.7.2**
- **Windows Forms**
- **ADO.NET**
- **SQL Server**
- **Three-Tier Architecture**

This version represents a major milestone in the evolution of the Bank Project.

The project evolved from earlier C++ versions and was later rebuilt using C#. In V2.1.0, the project was implemented as a C# Windows Forms application using file-based storage.

In **V2.2.0**, the system takes a major step forward by introducing **SQL Server**, **ADO.NET**, and **Three-Tier Architecture**.

The application brings together client management, user management, authentication, permissions, banking transactions, currency management, currency exchange, and login history in one structured desktop system.

---

# 🚀 What's New in V2.2.0

V2.2.0 is a major architectural and database upgrade rather than simply a visual update.

### 🔄 From V2.1.0

```text
C#
 │
 ▼
Windows Forms
 │
 ▼
OOP
 │
 ▼
File-Based Storage
````

### 🚀 To V2.2.0

```text
C#
 │
 ▼
Windows Forms
 │
 ▼
Three-Tier Architecture
 │
 ├── Presentation Layer
 │
 ├── Business Layer
 │
 └── Data Access Layer
          │
          ▼
       ADO.NET
          │
          ▼
      SQL Server
```

### 🔥 Major Improvements

* 🗄️ Migrated from file-based storage to SQL Server
* 🔌 Added database access using ADO.NET
* 🏗️ Implemented Three-Tier Architecture
* 🧩 Separated Presentation, Business, and Data Access responsibilities
* 🔐 Database-driven authentication
* 👤 Database-driven client management
* 👥 Database-driven user management
* 💰 Database-backed banking transactions
* 💱 Database-backed currency management
* 🔄 Currency exchange history
* 📝 Login history
* 🗑️ Soft Delete for clients
* 🟢 Activate / Deactivate users
* 🛡️ Permission-based access
* ⚡ Automatic database initialization

---

# ✨ Features

## 👤 Client Management

The system provides complete client management functionality.

### Includes

* ➕ Add clients
* 📋 Display clients
* ✏️ Update client information
* 🔎 Search clients
* 🗑️ Soft Delete clients
* 🧾 Preserve historical records
* 🔢 Validate unique information
* 🖼️ Manage client images

### Soft Delete

Instead of permanently deleting important client information, the system uses a logical deletion approach.

This helps preserve historical records and transaction-related information while preventing deleted clients from being treated as active records.

---

# 👥 User Management

The system provides complete management of application users.

### Includes

* ➕ Add users
* 📋 Display users
* ✏️ Update users
* 🟢 Activate users
* 🔴 Deactivate users
* 🔐 Manage permissions
* 👤 Track the current logged-in user

### User Status

```text
🟢 Active
🔴 Inactive
```

An inactive user cannot continue using the application as an active authenticated user.

---

# 💰 Banking Transactions

The core banking module supports the main financial operations.

## 💵 Deposit

Allows funds to be added to a client's account.

```text
Client
  ↓
Account
  ↓
Deposit Amount
  ↓
Validate
  ↓
Update Balance
```

---

## 💸 Withdraw

Allows funds to be withdrawn from a client's account.

The system validates the available balance before completing the operation.

```text
Client
  ↓
Account
  ↓
Withdraw Amount
  ↓
Check Balance
  ↓
Update Balance
```

---

## 🔁 Transfer

Allows money to be transferred between clients.

```text
Sender
   │
   ▼
Validate Balance
   │
   ▼
Transfer Amount
   │
   ├──────────────┐
   ▼              ▼
Decrease       Increase
Sender         Receiver
Balance        Balance
   │              │
   └──────┬───────┘
          ▼
   Save Transfer
      History
```

Transfer information is stored in the database to preserve transaction history.

---

# 💱 Currency Management

The system provides database-driven currency management.

### Currency Information

Each currency can contain:

* 🌍 Country
* 💱 Currency Name
* 🔤 Currency Code
* 💵 Buy Rate
* 💰 Sell Rate

### Management Operations

* ➕ Add currencies
* 📋 Display currencies
* ✏️ Update currency information
* 🔎 Search currencies
* 💵 Manage Buy Rate
* 💰 Manage Sell Rate

---

# 🔄 Currency Exchange

The system supports currency exchange operations.

### Includes

* 💵 Buy Currency
* 💰 Sell Currency
* 🧮 Calculate exchanged amounts
* 🧾 Record exchange operations
* 📚 Maintain exchange history

Exchange operations are stored in the database so historical currency transactions can be preserved.

---

# 🔐 Authentication & Login History

The authentication system is connected to the SQL Server database.

### Login Features

* 🔑 Username authentication
* 🔒 Password validation
* 🟢 Active user validation
* 👤 Current user tracking
* 📝 Login history
* 🕒 Login date and time

The login history module helps record authentication activity inside the application.

---

# 🛡️ Permissions & Authorization

The application uses permission-based access control.

Users can have different permissions depending on their assigned access.

### Protected Areas

```text
👤 Manage Clients
👥 Manage Users
📝 Login Register
💰 Transactions
💱 Currency Exchange
```

The application checks the current user's permissions before allowing access to protected modules.

---

# 🏗️ Architecture

V2.2.0 follows **Three-Tier Architecture** to separate responsibilities and keep the application organized, maintainable, and easier to extend.

```mermaid
flowchart TD

    UI["🖥️ Presentation Layer<br/>Windows Forms"]

    BL["⚙️ Business Layer<br/>Business Logic"]

    DAL["🗄️ Data Access Layer<br/>ADO.NET"]

    DB[("💾 SQL Server<br/>BankProject Database")]

    UI --> BL
    BL --> DAL
    DAL --> DB
```

---

## 🖥️ Presentation Layer

Responsible for:

* Windows Forms
* User Interface
* User interaction
* Input handling
* Displaying information
* Calling Business Layer methods

```text
Project/
```

---

## ⚙️ Business Layer

Responsible for:

* Business rules
* Application logic
* Validation
* Processing operations
* Connecting the UI with the Data Access Layer

```text
BusinessLayer/
```

---

## 🗄️ Data Access Layer

Responsible for:

* SQL Server communication
* ADO.NET
* SQL queries
* CRUD operations
* Database operations
* Database initialization

```text
DataAccessLayer/
```

---

# 🔄 Application Flow

A typical operation follows this flow:

```text
User
 │
 ▼
Presentation Layer
 │
 ▼
Business Layer
 │
 ▼
Data Access Layer
 │
 ▼
ADO.NET
 │
 ▼
SQL Server
 │
 ▼
Database
```

For example, a deposit operation:

```text
User
 │
 ▼
Deposit Form
 │
 ▼
Business Logic
 │
 ▼
Validate Deposit
 │
 ▼
Data Access Layer
 │
 ▼
ADO.NET
 │
 ▼
SQL Server
 │
 ▼
Update Account Balance
```

This separation keeps database operations away from the user interface and business rules.

---

# 🗄️ Database

The application uses:

## SQL Server

Database name:

```text
BankProject
```

The database script is included in:

```text
Database/
└── BankProject.sql
```

The database is designed to support the different modules of the banking system, including:

* 👤 Persons
* 👤 Clients
* 👥 Users
* 🌍 Countries
* 💱 Currencies
* 🔄 Currency Exchange
* 📝 Login Register
* 💰 Transactions
* 🔁 Transfers

The database uses relational database concepts such as:

* Primary Keys
* Foreign Keys
* Relationships
* Constraints
* Identity Columns
* CRUD Operations
* SQL Queries

---

# ⚡ Automatic Database Initialization

One of the important improvements in V2.2.0 is the automatic database initialization mechanism.

When the application starts, it checks whether the required database exists.

```text
Application Starts
       │
       ▼
Check SQL Server
       │
       ▼
Does BankProject Exist?
      / \
    YES  NO
    │     │
    │     ▼
    │  Execute SQL Script
    │     │
    │     ▼
    │  Create Database
    │     │
    │     ▼
    │  Initialize Data
    │
    ▼
Start Application
```

This makes the project easier to set up after cloning the repository.

The included SQL script can be used to create the required database structure and initial data.

---

# 🛠️ Technologies

| Technology                  | Purpose                   |
| :-------------------------- | :------------------------ |
| **C#**                      | Main programming language |
| **.NET Framework 4.7.2**    | Application framework     |
| **Windows Forms**           | Desktop User Interface    |
| **ADO.NET**                 | Database access           |
| **SQL Server**              | Relational database       |
| **T-SQL**                   | Database scripting        |
| **Three-Tier Architecture** | Application architecture  |
| **Guna UI2**                | UI components             |
| **FontAwesome.Sharp**       | Icons                     |
| **Visual Studio**           | Development environment   |
| **Git**                     | Version control           |
| **GitHub**                  | Repository hosting        |

---

# 📂 Project Structure

```text
My-Bank-Project-V2.2.0/
│
├── 📁 BusinessLayer/
│   ├── clsClients.cs
│   ├── clsCountry.cs
│   ├── clsCurrencyExchange.cs
│   ├── clsCurrencyExchangeHistories.cs
│   ├── clsLoginRegister.cs
│   ├── clsPersons.cs
│   ├── clsTransactions.cs
│   ├── clsTransferLogs.cs
│   └── clsUsers.cs
│
├── 📁 DataAccessLayer/
│   ├── DatabaseInitializer.cs
│   ├── DataAccessSettings.cs
│   ├── clsCountryDataAccess.cs
│   ├── clsCurrencyExchangeHistoryDataAccess.cs
│   ├── clsCurrencyExchangesDataAccess.cs
│   ├── clsDataAcessClients.cs
│   ├── clsLoginRegisterDataAccess.cs
│   ├── clsPersonsDataAccess.cs
│   ├── clsTransactionsDataAccess.cs
│   ├── clsTransferDataAccess.cs
│   └── clsUsersDataAccesscs.cs
│
├── 📁 Database/
│   └── BankProject.sql
│
├── 📁 Project/
│   ├── 📁 Images/
│   ├── 📁 Resources/
│   ├── 📁 Properties/
│   ├── App.config
│   ├── packages.config
│   └── Windows Forms
│
├── 📁 docs/
│   └── 📁 Images/
│
├── 📁 packages/
│   ├── FontAwesome.Sharp.6.6.0/
│   └── Guna.UI2.WinForms.2.0.4.8/
│
├── 📄 .gitignore
├── 📄 LICENSE
├── 📄 BankProject.sln
├── 📄 MyProjectBankWithDatabase1.sln
└── 📄 README.md
```

---

# 📸 Screenshots

<details>
<summary>▶️ <strong>View All Screenshots</strong></summary>

<br>

### 🔐 Login

![Login](docs/Images/Login.png)

---

### 👤 Manage Clients

![Manage Clients](docs/Images/ManageClient.png)

---

### 👥 Manage Users

![Manage Users](docs/Images/ManageUsers.png)

---

### 💱 Currency Management

![Currency Management](docs/Images/CurrencyManagement.png)

---

### 💳 Transactions Management

![Transactions Management](docs/Images/TransactionsManagementScreen.png)

---

### 🏠 Main Menu

![Main Menu](docs/Images/MainMenuScreen.png)

---

### ➕ Add User

![Add User](docs/Images/AddUserScreen.png)

---

### 📝 Login Register

![Login Register](docs/Images/LoginRegister.png)

</details>

---

# 🎥 Project Demonstration

The project was also presented on LinkedIn, showcasing the development and implementation of **Bank Project V2.2.0** and its transition to a database-driven architecture using **C#, ADO.NET, SQL Server, and Three-Tier Architecture**.

<div align="center">

### 🔗 View the Project Demonstration

<a href="https://www.linkedin.com/posts/aiman-ameen-2548673a8_csharp-dotnet-winforms-activity-7491265475604119552-ZKV0" target="_blank">

**🚀 View Bank Project V2.2.0 on LinkedIn**

</a>

</div>

---

---

# 🚀 Getting Started

## 1️⃣ Requirements

Before running the project, make sure you have:

* Windows
* Visual Studio
* .NET Framework 4.7.2 Developer Pack
* SQL Server
* Git

SQL Server Management Studio is recommended for inspecting and managing the database.

---

## 2️⃣ Clone the Repository

```bash
git clone https://github.com/aimanameenmohammed/My-Bank-Project-V2.2.0.git
```

Then:

```bash
cd My-Bank-Project-V2.2.0
```

---

## 3️⃣ Open the Solution

Open the solution in Visual Studio:

```text
BankProject.sln
```

If multiple solution files are present, use the solution containing the complete application structure and project references.

---

## 4️⃣ Restore Dependencies

If Visual Studio does not automatically restore the required packages:

```text
Right Click Solution
        ↓
Restore NuGet Packages
```

---

## 5️⃣ Configure SQL Server

Make sure SQL Server is installed and running.

Check the database connection configuration inside the Data Access Layer and make sure it matches your local SQL Server environment.

> ⚠️ Never use real production credentials in a public repository.

---

## 6️⃣ Build the Solution

In Visual Studio:

```text
Build
   ↓
Rebuild Solution
```

Make sure the solution builds successfully.

---

## 7️⃣ Run the Application

Press:

```text
F5
```

or:

```text
Debug
   ↓
Start Debugging
```

The application should start from the Login screen.

---

# 🔐 Demo Login

Use the demo account configured in the project for local testing.

```text
Username: Aiman
Password: 123
```

> ⚠️ This account is intended for demonstration and local testing only.

---

# 📦 Dependencies

## Guna UI2

```text
Guna.UI2.WinForms
Version: 2.0.4.8
```

## FontAwesome.Sharp

```text
FontAwesome.Sharp
Version: 6.6.0
```

The project configuration contains the required package information.

---

# 🧠 Concepts Applied

V2.2.0 combines several important software development concepts.

### 💻 Programming

* C#
* Object-Oriented Programming
* Classes & Objects
* Encapsulation
* Abstraction
* Static Members
* Collections
* Enums

### 🗄️ Database

* SQL Server
* T-SQL
* Tables
* Primary Keys
* Foreign Keys
* Relationships
* Constraints
* Identity Columns
* CRUD Operations
* Database Initialization

### 🔌 Data Access

* ADO.NET
* SQL Commands
* Parameterized Queries
* Data Access Layer
* Separation of Database Logic

### 🏗️ Architecture

* Three-Tier Architecture
* Separation of Concerns
* Presentation Layer
* Business Layer
* Data Access Layer

### 🔐 Security & Access

* Authentication
* Authorization
* User Permissions
* Active / Inactive Users
* Login History

### 💰 Banking Logic

* Deposits
* Withdrawals
* Transfers
* Currency Exchange
* Exchange History
* Balance Management

---

# 🎯 Project Goals

The main goals of V2.2.0 were:

### 1️⃣ Move from Files to Database

Replace file-based persistence with a relational SQL Server database.

### 2️⃣ Learn ADO.NET

Practice connecting a C# application to SQL Server and performing database operations.

### 3️⃣ Apply Three-Tier Architecture

Separate the application into:

```text
Presentation
     ↓
Business
     ↓
Data Access
     ↓
Database
```

### 4️⃣ Improve Maintainability

Separating responsibilities makes the application easier to:

* Maintain
* Debug
* Extend
* Understand
* Improve

### 5️⃣ Build a Realistic Banking Application

Combine programming, database development, architecture, authentication, authorization, and financial operations in one practical project.

---

# 🔄 Project Evolution

V2.2.0 is part of a larger Bank Project development journey.

```text
                         🏦 BANK PROJECT
                                │
                                ▼
                       ┌─────────────────┐
                       │   C++ V1.0.0    │
                       └────────┬────────┘
                                │
                                ▼
                       ┌─────────────────┐
                       │   C++ V1.1.0    │
                       └────────┬────────┘
                                │
                                ▼
                       ┌─────────────────┐
                       │   C++ V1.2.0    │
                       └────────┬────────┘
                                │
                                ▼
                       ┌─────────────────┐
                       │   C++ V2.0.0    │
                       └────────┬────────┘
                                │
                                │ 🔄 Rebuilt in C#
                                ▼
                       ┌─────────────────┐
                       │   C# V2.1.0     │
                       │ Windows Forms   │
                       │ File Storage    │
                       └────────┬────────┘
                                │
                                │ 🚀 Major Upgrade
                                ▼
                       ┌─────────────────┐
                       │   C# V2.2.0     │
                       │ Windows Forms   │
                       │ ADO.NET         │
                       │ SQL Server      │
                       │ Three-Tier      │
                       └─────────────────┘
```

### ⬅️ Previous Version

**Bank Project V2.1.0**

C# • Windows Forms • OOP • File-Based Storage

[⬅️ View Bank Project V2.1.0](https://github.com/aimanameenmohammed/Bank-Project-V2.1.0)

### 🟢 Current Version

**Bank Project V2.2.0**

C# • Windows Forms • ADO.NET • SQL Server • Three-Tier Architecture

[🏦 View Bank Project V2.2.0](https://github.com/aimanameenmohammed/My-Bank-Project-V2.2.0)

---

# 📅 Development Timeline

The projects were developed at different times and later uploaded to GitHub.

| Version    | Technology |      Development Period     |
| :--------- | :--------: | :-------------------------: |
| **V1.0.0** |     C++    | **2025/12/01 → 2025/12/04** |
| **V1.1.0** |     C++    | **2025/12/05 → 2025/12/10** |
| **V1.2.0** |     C++    | **2026/01/05 → 2026/01/10** |
| **V2.0.0** |     C++    | **2026/02/05 → 2026/02/20** |
| **V2.1.0** |     C#     |      Previous C# stage      |
| **V2.2.0** |     C#     | Database-driven final stage |

> **Development dates represent the actual development period of each version, not the date on which the project was uploaded to GitHub.**

---

# 🎓 Learning Journey

V2.2.0 represents an important step in my software development journey.

The project demonstrates the transition from practicing individual programming concepts to combining them into a complete application.

The development approach can be summarized as:

```text
Learn
  ↓
Understand
  ↓
Practice
  ↓
Build
  ↓
Debug
  ↓
Refactor
  ↓
Improve
  ↓
Build Again
```

Through this project, I practiced:

* C#
* C++
* Object-Oriented Programming
* Windows Forms
* SQL Server
* ADO.NET
* Three-Tier Architecture
* Database Design
* CRUD Operations
* Authentication
* Authorization
* Financial Transactions
* Currency Exchange
* Data Validation
* Clean Code
* Separation of Concerns
* Debugging
* Problem Solving

---

# 🔮 Future Improvements

Although V2.2.0 represents the final stage of this Bank Project series, the knowledge gained from the project provides a strong foundation for future applications.

Possible future directions include:

* 🧪 Automated Testing
* 📊 Advanced Reporting
* 📄 PDF Reports
* 📈 Data Visualization
* 🔐 Stronger Security
* 🌐 Web-Based Applications
* ☁️ Cloud-Based Systems
* 🏗️ Modern Application Architectures
* 📱 Cross-Platform Applications

---

# 🙏 Special Thanks

A special thanks and appreciation goes to:

## Dr. Mohammed Abu-Hadhoud

for his valuable teaching, practical programming content, and the **Programming Advices** roadmap.

The project-based learning approach played an important role in transforming programming concepts into practical software applications.

---

# 📄 License

This project is licensed under the **MIT License**.

[📄 View the LICENSE file](LICENSE)

---

# ⭐ Support The Project

If you found this project useful or interesting:

⭐ **Give the repository a star**

🍴 **Fork the project**

🐛 **Open an issue**

💡 **Suggest an improvement**

---

# 👨‍💻 Author

<div align="center">

## **Aiman Ameen Mohammed**

**Software Developer | C# | C++ | .NET | Database Development**

<br>

This project is part of my ongoing programming journey focused on learning through practical projects, building real applications, solving problems, and continuously improving software development skills.

<br>

[![GitHub](https://img.shields.io/badge/GitHub-aimanameenmohammed-181717?style=for-the-badge\&logo=github\&logoColor=white)](https://github.com/aimanameenmohammed)

[![LinkedIn](https://img.shields.io/badge/LinkedIn-Aiman%20Ameen%20Mohammed-0A66C2?style=for-the-badge\&logo=linkedin\&logoColor=white)](https://www.linkedin.com/in/aiman-ameen-2548673a8/)

</div>

---

<div align="center">

## 🏦 Bank Project V2.2.0

### From File-Based Storage → Database-Driven Architecture

**C# • ADO.NET • SQL Server • Three-Tier Architecture**

<br>

**Learn • Build • Debug • Improve**

<br><br>

[⬅️ V2.1.0](https://github.com/aimanameenmohammed/Bank-Project-V2.1.0)
  •  
[🏦 GitHub Profile](https://github.com/aimanameenmohammed)
  •  
[📄 LICENSE](LICENSE)

<br><br>

<a href="#-bank-project--v220">⬆️ Back to Top</a>

</div>
