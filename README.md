# 🏦 Bank Management System

<p align="center">

### 💳 A Complete Desktop Banking Management System

**Built with C# • .NET Framework • ADO.NET • SQL Server • Three-Tier Architecture**

<br>

[![C#](https://img.shields.io/badge/C%23-.NET-blue?logo=csharp)](https://learn.microsoft.com/en-us/dotnet/csharp/)
[![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.7.2-purple)](https://dotnet.microsoft.com/)
[![SQL Server](https://img.shields.io/badge/SQL%20Server-Database-red?logo=microsoftsqlserver)](https://www.microsoft.com/en-us/sql-server)
[![ADO.NET](https://img.shields.io/badge/Data%20Access-ADO.NET-orange)](https://learn.microsoft.com/en-us/dotnet/framework/data/adonet/)
[![Architecture](https://img.shields.io/badge/Architecture-Three--Tier-success)](#-architecture)
[![UI](https://img.shields.io/badge/UI-WinForms-blueviolet)](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/)
[![License](https://img.shields.io/badge/License-MIT-green)](LICENSE)

</p>

---

## 📌 Table of Contents

* [📖 About The Project](#-about-the-project)
* [✨ Features](#-features)
* [🖼️ Screenshots](#️-screenshots)
* [🏗️ Architecture](#️-architecture)
* [🔄 Application Flow](#-application-flow)
* [🗄️ Database](#️-database)
* [🛠️ Technologies](#️-technologies)
* [📂 Project Structure](#-project-structure)
* [🚀 Getting Started](#-getting-started)
* [🔐 Demo Login](#-demo-login)
* [⚙️ Database Configuration](#️-database-configuration)
* [📦 Dependencies](#-dependencies)
* [🧠 Concepts Applied](#-concepts-applied)
* [🎯 Project Goals](#-project-goals)
* [🔮 Future Improvements](#-future-improvements)
* [🙏 Special Thanks](#-special-thanks)
* [📄 License](#-license)

---

# 📖 About The Project

**Bank Management System** is a complete desktop banking application developed using **C# Windows Forms**, **ADO.NET**, and **SQL Server**.

The project was created as a practical implementation of programming, Object-Oriented Programming, database design, ADO.NET, and **Three-Tier Architecture** concepts.

The main objective was to build a realistic banking system that brings multiple concepts together in one structured application.

The application allows users to manage:

* 👤 Clients
* 👨‍💼 System Users
* 💱 Currencies
* 🔄 Currency Exchange Operations
* 💰 Deposits
* 💸 Withdrawals
* 🔁 Transfers
* 🔐 Login & Login History

The project also includes an **automatic database initialization mechanism**, making the setup process easier for developers who clone the repository.

---

# ✨ Features

## 👤 Manage Clients

Complete client management functionality:

* ➕ Add new clients
* 📋 Display client information
* ✏️ Update client information
* 🔍 Search clients
* 🗑️ Soft Delete
* 🧾 Preserve historical records

### Why Soft Delete?

Instead of permanently removing important client records, the system can deactivate/remove them logically while preserving the underlying data and transaction history.

---

## 👨‍💼 Manage Users

The system provides complete user management:

* ➕ Add users
* 📋 Display users
* ✏️ Update users
* 🟢 Activate users
* 🔴 Deactivate users
* 🔐 Manage permissions
* 👤 Track user activity

---

## 💱 Currency Management

Manage currencies and their exchange rates:

* ➕ Add currencies
* ✏️ Update currency information
* 💵 Buy Rate
* 💰 Sell Rate
* 📋 Display available currencies
* 🔄 Update exchange rates

---

## 🔄 Currency Exchange

The system supports currency exchange operations:

* 💵 Buy Currency
* 💰 Sell Currency
* 🧮 Calculate exchanged amounts
* 🧾 Record exchange operations
* 📚 Maintain exchange history

---

## 💳 Banking Transactions

The core banking module supports:

### 💰 Deposit

Add funds to a client's account.

### 💸 Withdraw

Withdraw funds from a client's account while applying the required validation.

### 🔁 Transfer

Transfer money between clients and maintain a complete transaction record.

---

## 🔐 Login & Register

The authentication module provides:

* 🔑 User login
* 👤 Username validation
* 🔒 Password validation
* 📝 Login history
* 🕒 Login date and time
* 🟢 Active/Inactive user validation

---

# 🖼️ Screenshots

The following screenshots demonstrate the main parts of the application.

## 🔐 Login

<p align="center">
  <img src="docs/Images/Login.png" alt="Bank Management System Login" width="850">
</p>

---

## 🏠 Main Menu

<p align="center">
  <img src="docs/Images/MainMenuScreen.png" alt="Main Menu" width="850">
</p>

---

## 👤 Manage Clients

<p align="center">
  <img src="docs/Images/ManageClient.png" alt="Manage Clients" width="850">
</p>

---

## 👨‍💼 Manage Users

<p align="center">
  <img src="docs/Images/ManageUsers.png" alt="Manage Users" width="850">
</p>

---

## ➕ Add User

<p align="center">
  <img src="docs/Images/AddUserScreen.png" alt="Add User" width="850">
</p>

---

## 💱 Currency Management

<p align="center">
  <img src="docs/Images/CurrencyManagement.png" alt="Currency Management" width="850">
</p>

---

## 💳 Transactions Management

<p align="center">
  <img src="docs/Images/TransactionsManagementScreen.png" alt="Transactions Management" width="850">
</p>

---

## 🔐 Login Register

<p align="center">
  <img src="docs/Images/LoginRegister.png" alt="Login Register" width="850">
</p>

---

# 🏗️ Architecture

The project follows **Three-Tier Architecture** to separate responsibilities between the user interface, business logic, data access, and database operations.

```mermaid
flowchart TD
    UI["🖥️ Presentation Layer<br/>Windows Forms"]
    BL["⚙️ Business Layer<br/>Business Logic"]
    DAL["🗄️ Data Access Layer<br/>ADO.NET"]
    DB[("💾 SQL Server<br/>BankProject Database")]

    UI --> BL
    BL --> DAL
    DAL --> DB

### 🖥️ Presentation Layer

Responsible for:

* User Interface
* Windows Forms
* User interaction
* Input validation
* Displaying data
* Calling the Business Layer

Located in:

```text
Project/
```

### ⚙️ Business Layer

Responsible for:

* Business rules
* Application logic
* Processing operations
* Connecting the UI with the Data Access Layer

Located in:

```text
BusinessLayer/
```

### 🗄️ Data Access Layer

Responsible for:

* SQL Server communication
* ADO.NET operations
* SQL commands
* Database queries
* CRUD operations
* Database initialization

Located in:

```text
DataAccessLayer/
```

---

# 🔄 Application Flow

For example, when a client performs a deposit:

```text
User
 │
 ▼
Presentation Layer
 │
 │  Deposit Request
 ▼
Business Layer
 │
 │  Validate Business Rules
 ▼
Data Access Layer
 │
 │  Execute SQL / ADO.NET
 ▼
SQL Server
 │
 │  Save Transaction
 ▼
Database
```

This separation makes the system easier to:

* Maintain
* Debug
* Extend
* Test
* Understand

---

# 🗄️ Database

The application uses:

**SQL Server**

Database name:

```text
BankProject
```

The database SQL script is included in:

```text
Database/
```

The database contains the required:

* Tables
* Relationships
* Primary Keys
* Foreign Keys
* Constraints
* Initial Data
* Banking data
* Transaction records
* Currency information

---

## ⚡ Automatic Database Initialization

The project includes a database initialization mechanism.

When the application starts:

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
    │  Insert Initial Data
    │
    ▼
Start Application
```

Therefore, when another developer clones the repository, the application can create the required database automatically if it does not already exist.

---

# 🛠️ Technologies

| Technology               | Usage                      |
| ------------------------ | -------------------------- |
| **C#**                   | Main programming language  |
| **.NET Framework 4.7.2** | Application framework      |
| **Windows Forms**        | Desktop UI                 |
| **ADO.NET**              | Database access            |
| **SQL Server**           | Database                   |
| **T-SQL**                | SQL scripting              |
| **Guna UI2**             | Modern UI components       |
| **FontAwesome.Sharp**    | Icons                      |
| **Visual Studio**        | Development                |
| **Git**                  | Version Control            |
| **GitHub**               | Repository & Collaboration |

---

# 📂 Project Structure

```text
My-Bank-Project/
│
├── 📁 BusinessLayer/
│   ├── BusinessLayer.csproj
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
│   ├── DataAccessLayer.csproj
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
│   ├── Images/
│   ├── Resources/
│   ├── Properties/
│   ├── App.config
│   ├── packages.config
│   └── Windows Forms
│
├── 📁 docs/
│   └── Images/
│       ├── AddUserScreen.png
│       ├── CurrencyManagement.png
│       ├── Login.png
│       ├── LoginRegister.png
│       ├── MainMenuScreen.png
│       ├── ManageClient.png
│       ├── ManageUsers.png
│       └── TransactionsManagementScreen.png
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

# 🚀 Getting Started

## 1️⃣ Requirements

Before running the project, install:

* Windows
* Visual Studio
* .NET Framework 4.7.2 Developer Pack
* SQL Server
* SQL Server Management Studio *(recommended)*

---

## 2️⃣ Clone the Repository

Open a terminal and run:

```bash
git clone https://github.com/aimanameenmohammed/My-Bank-Project.git
```

Then:

```bash
cd My-Bank-Project
```

Or simply use **GitHub → Code → Clone**.

---

## 3️⃣ Open the Solution

Open the solution in Visual Studio:

```text
BankProject.sln
```

> ℹ️ The repository contains two solution files. Use the solution that contains the complete project structure and references.

---

## 4️⃣ Restore Packages

The project uses:

```text
Guna.UI2.WinForms 2.0.4.8
FontAwesome.Sharp 6.6.0
```

The package configuration is available in:

```text
Project/packages.config
```

If Visual Studio does not restore the packages automatically:

```text
Right Click Solution
        ↓
Restore NuGet Packages
```

---

## 5️⃣ Configure SQL Server

Before running the application, make sure SQL Server is installed and running.

The Data Access Layer contains the connection configuration:

```text
DataAccessLayer/
└── DataAccessSettings.cs
```

Make sure the connection string matches your local SQL Server configuration.

> ⚠️ For a public repository, never use real production credentials inside source code. Use local/demo credentials or environment-based configuration for production applications.

---

## 6️⃣ Build

In Visual Studio:

```text
Build
   ↓
Rebuild Solution
```

---

## 7️⃣ Run

Press:

```text
F5
```

or:

```text
Debug → Start Debugging
```

The application should start from the Login screen.

---

# 🔐 Demo Login

For testing the application, use the following demo account:

```text
Username: Aiman
Password: 123
```

> 🔒 **Demo account only:** This credential is intended for testing the application locally. Do not use it as a real banking credential or production password.

---

# 📦 Dependencies

The project uses the following packages:

### Guna UI2

```text
Guna.UI2.WinForms
Version: 2.0.4.8
```

### FontAwesome.Sharp

```text
FontAwesome.Sharp
Version: 6.6.0
```

These dependencies are declared through `packages.config`.

---

# 🧠 Concepts Applied

This project combines several important software development concepts:

* 🧩 Object-Oriented Programming
* 🏗️ Three-Tier Architecture
* 🧹 Clean Code
* 🔌 ADO.NET
* 🗄️ SQL Server
* 🔑 Primary & Foreign Keys
* 🔄 CRUD Operations
* 🛡️ Parameterized SQL Queries
* 🗑️ Soft Delete
* 🔐 Authentication
* 👥 User Management
* 💰 Financial Transactions
* 💱 Currency Exchange
* 📝 Transaction History
* 📊 DataGridView
* 🖼️ Image Management
* ✅ Data Validation
* 🔎 Search & Filtering
* 🧱 Separation of Concerns

---

# 🎯 Project Goals

The main goals of the project were:

### 1. Apply learned concepts

Turn theoretical knowledge into a complete practical application.

### 2. Practice database development

Work with:

* SQL Server
* Tables
* Relationships
* Queries
* Constraints
* ADO.NET

### 3. Practice software architecture

Apply **Three-Tier Architecture** and separate:

```text
UI
↓
Business Logic
↓
Data Access
↓
Database
```

### 4. Build a realistic application

Instead of creating isolated exercises, combine multiple modules into one real-world style system.

---

# 🔮 Future Improvements

Possible future improvements include:

* 📊 Advanced financial dashboards
* 📄 PDF reports
* 📊 Excel export
* 🔐 Improved security
* 👥 Advanced role-based permissions
* 📈 Advanced reporting
* 🧪 Unit testing
* 📝 Audit logging
* ⚙️ Externalized configuration
* 🌐 Multi-language support
* 🎨 Additional UI/UX improvements

---

# 🙏 Special Thanks

Special thanks and appreciation to:

### Dr. Mohammed Abu-Hadhoud

for his great efforts and for the **Programming Advices** roadmap that played a major role in this learning journey.

This project was developed after completing **Course 18**, with the goal of applying the concepts learned throughout the journey in one practical project.

The development process also took place alongside university exams, making the project an additional experience in:

* Time management
* Problem solving
* Consistency
* Continuous learning
* Learning by building

---

# 🌱 Learning By Building

This project represents one step in a continuous learning journey.

The goal is not simply to finish a project, but to continuously:

```text
Learn
  ↓
Practice
  ↓
Build
  ↓
Make Mistakes
  ↓
Fix
  ↓
Improve
  ↓
Build Better
```

> **Every project is another step toward becoming a better developer. 🚀**

---

# 📄 License

This project is licensed under the **MIT License**.

See the [LICENSE](LICENSE) file for details.

---

# ⭐ Support The Project

If you found this project useful or interesting:

⭐ **Give the repository a star**

🍴 **Fork the project**

🐛 **Open an issue**

💡 **Suggest an improvement**

---

<p align="center">

### 🏦 Bank Management System

**C# • ADO.NET • SQL Server • Three-Tier Architecture**

<br>

Built with ❤️ through continuous learning and practice.

<br><br>

⭐ **Learning by Building** ⭐

</p>

---

<p align="center">
  <a href="#-about-the-project">⬆️ Back to Top</a>
</p>
