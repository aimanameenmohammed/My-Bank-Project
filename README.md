# 🏦 Bank Management System

### A complete desktop banking management system built with **C#**, **ADO.NET**, **SQL Server**, and **Three-Tier Architecture**

<p align="center">
  <strong>Clean Architecture • Database-Driven • Secure Data Handling • Real-World Banking Operations</strong>
</p>

---

## 📌 Overview

**Bank Management System** is a desktop application developed using **C# Windows Forms**, **ADO.NET**, and **SQL Server**.

The project was built as a practical application of the programming, database, OOP, and software architecture concepts learned throughout the learning journey.

The main goal was to transform theoretical knowledge into a **complete, structured, database-driven banking system** while following the principles of **Three-Tier Architecture**, separation of concerns, clean code, and reusable components.

The system provides functionality for managing clients, users, currencies, currency exchange operations, and financial transactions such as deposits, withdrawals, and transfers.

> 💡 The application is designed so that the required database can be initialized automatically when the application starts if the database does not already exist.

---

## ✨ Features

### 👤 Client Management

* Add new clients
* View client information
* Update client information
* Search and manage client records
* Soft Delete support
* Preserve historical data instead of permanently removing records

### 👨‍💼 User Management

* Add new system users
* View users
* Update user information
* Activate users
* Deactivate users
* User permissions and access control

### 💱 Currency Management

* Manage supported currencies
* Add new currencies
* Update currency information
* Manage Buy Rate
* Manage Sell Rate
* Display currency information

### 💰 Currency Exchange

* Buy currencies
* Sell currencies
* Calculate exchange amounts
* Record exchange operations
* Maintain exchange history

### 💳 Transactions

The system supports several banking operations:

* **Deposit**
* **Withdraw**
* **Transfer Between Clients**

Every financial operation is recorded and associated with the appropriate client and transaction information.

### 🔐 Login & Register

* User authentication
* Login validation
* Login history
* Record username
* Record login date and time
* Manage user sessions

### 🗄️ Automatic Database Initialization

One of the important features of the project is the database initialization process.

When the application starts:

1. It connects to SQL Server.
2. Checks whether the `BankProject` database exists.
3. If the database exists, the application continues normally.
4. If the database does not exist, the application initializes it using the included SQL database script.
5. The required tables and initial data are created.

This makes the project easier to clone and run on another development machine without manually creating the database first.

---

# 🏗️ Architecture

The application follows **Three-Tier Architecture** to separate responsibilities and keep the code organized and maintainable.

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

### 1️⃣ Presentation Layer

Responsible for:

* Windows Forms
* User interface
* User interaction
* Form validation
* Displaying data
* Sending requests to the Business Layer

Located in:

```text
Project/
```

### 2️⃣ Business Layer

Responsible for:

* Business rules
* Application logic
* Processing operations
* Connecting the Presentation Layer with the Data Access Layer

Located in:

```text
BusinessLayer/
```

### 3️⃣ Data Access Layer

Responsible for:

* SQL Server communication
* ADO.NET operations
* Executing SQL commands
* Reading and writing database data
* Database initialization

Located in:

```text
DataAccessLayer/
```

---

# 🧰 Technologies & Tools

| Technology                  | Purpose                               |
| --------------------------- | ------------------------------------- |
| **C#**                      | Application development               |
| **.NET Framework 4.7.2**    | Application framework                 |
| **Windows Forms**           | Desktop user interface                |
| **ADO.NET**                 | Database communication                |
| **SQL Server**              | Database management                   |
| **T-SQL**                   | Database scripting                    |
| **Three-Tier Architecture** | Application architecture              |
| **Guna UI2**                | Modern UI components                  |
| **FontAwesome.Sharp**       | Icons and visual elements             |
| **Visual Studio**           | Development environment               |
| **Git & GitHub**            | Version control and source management |

---

# 🗃️ Database

The project uses **SQL Server** with a database named:

```text
BankProject
```

The database contains the required tables, relationships, and initial data necessary for the banking system.

The database creation script is included in:

```text
Database/
```

The project also contains an automatic initialization mechanism that checks for the existence of the database before creating it.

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
│   ├── clsCountryDataAccess.cs
│   ├── clsCurrencyExchangeHistoryDataAccess.cs
│   ├── clsCurrencyExchangesDataAccess.cs
│   ├── clsDataAcessClients.cs
│   ├── clsLoginRegisterDataAccess.cs
│   ├── clsPersonsDataAccess.cs
│   ├── clsTransactionsDataAccess.cs
│   ├── clsTransferDataAccess.cs
│   ├── clsUsersDataAccesscs.cs
│   ├── DataAccessSettings.cs
│   └── DatabaseInitializer.cs
│
├── 📁 Database/
│   └── 📄 Database SQL Script
│
├── 📁 Project/
│   ├── 📁 Images/
│   ├── 📁 Resources/
│   ├── 📄 App.config
│   ├── 📄 packages.config
│   └── 🖥️ Windows Forms
│
├── 📁 docs/
│   └── 📁 Images/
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

## Prerequisites

Before running the project, make sure the following are installed:

* **Windows**
* **Visual Studio**
* **.NET Framework 4.7.2 Developer Pack**
* **SQL Server**
* SQL Server configured to accept the authentication method used by the project

---

# 📥 Installation

### 1. Clone the Repository

Clone the repository to your local machine.

### 2. Open the Solution

Open:

```text
BankProject.sln
```

with Visual Studio.

### 3. Restore NuGet Packages

The project uses:

```text
Guna.UI2.WinForms 2.0.4.8
FontAwesome.Sharp 6.6.0
```

The required package information is included in:

```text
Project/packages.config
```

Visual Studio can restore the required packages automatically.

### 4. Configure SQL Server

The Data Access Layer contains the database connection settings.

Before running the project on a different machine, make sure the SQL Server connection information matches the local SQL Server configuration.

The connection settings are centralized in:

```text
DataAccessLayer/
└── DataAccessSettings.cs
```

> ⚠️ Do not commit real production passwords or sensitive database credentials to a public repository. For production applications, credentials should be stored securely outside the source code.

### 5. Build the Solution

In Visual Studio:

```text
Build → Rebuild Solution
```

### 6. Run the Application

Press:

```text
F5
```

or:

```text
Debug → Start Debugging
```

---

# 🗄️ Database Initialization Flow

The project is designed to simplify the first run.

```text
Application Starts
       │
       ▼
Database Initializer
       │
       ▼
Does BankProject Exist?
     /       \
   YES        NO
   │           │
   ▼           ▼
Continue    Execute Database Script
             │
             ▼
        Create Database
             │
             ▼
        Insert Initial Data
             │
             ▼
          Continue
```

This means a developer cloning the repository does not necessarily need to manually create the database before running the application.

---

# 🖼️ Screenshots

## 🔐 Login

![Login Screen](docs/Images/Login.png)

---

## 🏠 Main Menu

![Main Menu](docs/Images/MainMenuScreen.png)

---

## 👤 Manage Clients

![Manage Clients](docs/Images/ManageClient.png)

---

## 👨‍💼 Manage Users

![Manage Users](docs/Images/ManageUsers.png)

---

## ➕ Add User

![Add User](docs/Images/AddUserScreen.png)

---

## 💱 Currency Management

![Currency Management](docs/Images/CurrencyManagement.png)

---

## 💳 Transactions Management

![Transactions Management](docs/Images/TransactionsManagementScreen.png)

---

## 🔐 Login Register

![Login Register](docs/Images/LoginRegister.png)

---

# 🧠 Key Development Concepts

This project was developed with a focus on applying practical software development concepts, including:

* Object-Oriented Programming
* Three-Tier Architecture
* Separation of Concerns
* Clean Code
* Reusable Components
* ADO.NET
* SQL Server
* CRUD Operations
* Parameterized SQL Queries
* Soft Delete
* Data Validation
* Business Logic Separation
* Database Relationships
* Transaction History
* Authentication
* User Permissions
* Error Handling
* File and Image Management

---

# 🔄 Data Flow Example

For example, when a user performs a deposit:

```text
User
 │
 ▼
Windows Form
 │
 ▼
Business Layer
 │
 ├── Validate Operation
 ├── Apply Business Rules
 │
 ▼
Data Access Layer
 │
 ├── Create SQL Command
 ├── Execute ADO.NET Operation
 │
 ▼
SQL Server
 │
 └── Save Transaction
```

This separation keeps the UI independent from direct database operations.

---

# 🛡️ Data Integrity

The project includes several mechanisms designed to preserve data integrity, including:

* Parameterized database commands
* Validation before database operations
* Soft Delete for selected records
* Transaction history
* Login history
* Currency exchange history
* Controlled user activation/deactivation
* Separation between business logic and data access

---

# 📸 UI & User Experience

The application uses:

* **Guna UI2** for modern Windows Forms components
* **FontAwesome.Sharp** for icons
* Structured forms
* DataGridView-based management screens
* Client information displays
* Currency and transaction management interfaces

The UI was designed with a focus on keeping the system clear and practical while maintaining a modern desktop application experience.

---

# 🎓 Learning Journey

This project was developed after completing **Course 18** and was created as a practical opportunity to apply the concepts learned throughout the learning journey.

A major focus of the project was moving beyond isolated exercises and combining multiple concepts into one complete application:

```text
Programming
      +
OOP
      +
SQL Server
      +
ADO.NET
      +
Three-Tier Architecture
      +
Clean Code
      +
Windows Forms
      ↓
Complete Banking System
```

The project was also developed while balancing university examinations and continued learning, making the experience valuable not only technically but also in terms of time management, consistency, and problem solving.

---

# 👨‍🏫 Special Thanks

Special thanks and appreciation to:

**Dr. Mohammed Abu-Hadhoud**

and the **Programming Advices** learning roadmap for providing the knowledge, structure, and guidance that helped make this project possible.

---

# 🔮 Future Improvements

Possible future improvements include:

* Enhanced role-based permissions
* More advanced reporting
* Financial reports and dashboards
* Exporting reports to PDF/Excel
* Improved security and credential management
* Additional transaction types
* Advanced search and filtering
* Audit logging
* Improved application configuration
* Automated testing
* Further UI/UX improvements

---

# 🤝 Contributing

Contributions, suggestions, and improvements are welcome.

If you would like to improve the project:

1. Fork the repository.
2. Create a new branch.
3. Make your changes.
4. Test the application.
5. Submit a Pull Request.

---

# 📄 License

This project is licensed under the **MIT License**.

See the [`LICENSE`](LICENSE) file for more information.

---

# ⭐ Support

If you find this project useful or interesting, consider giving the repository a ⭐.

Your feedback and suggestions are always welcome.

---

## 🚀 Built With Passion, Practice & Continuous Learning

> **"The best way to learn programming is to build."**

This project represents another step in a continuous journey of learning, building, improving, and turning knowledge into real-world applications.

<p align="center">
  <strong>🏦 Bank Management System</strong><br>
  C# • ADO.NET • SQL Server • Three-Tier Architecture
</p>
