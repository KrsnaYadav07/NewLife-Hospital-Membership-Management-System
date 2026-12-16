# NewLife Hospital – Membership Management System

A web-based Hospital Membership Management System developed using **ASP.NET Core MVC, C#, Entity Framework Core, and Microsoft SQL Server**.

NewLife Hospital aims to simplify the patient registration and membership management process by providing online services. This application implements essential membership operations, allowing patients to register, update their registered email address, and cancel their membership.

## Project Objective

To develop an online application that makes the hospital membership experience easier by digitizing patient registration and membership management operations.

## Features

- **Patient Membership Registration:** Allows patients to register by providing their personal and contact details.
- **Update Email Address:** Enables registered patients to update their email address using their Registration ID.
- **Cancel Membership:** Allows patients to cancel their membership using their Registration ID.
- **Data Validation:** Implements server-side validation using Data Annotations.
- **Database Management:** Stores patient information in SQL Server using Entity Framework Core.
- **Repository Pattern:** Separates data access operations from the presentation layer.
- **Dependency Injection:** Uses built-in ASP.NET Core Dependency Injection to manage repository and database services.
- **Exception Handling:** Implements structured exception handling for database operations.

## Technology Stack

| Technology | Purpose |
|---|---|
| C# | Backend programming |
| ASP.NET Core MVC | Web application framework |
| .NET 9 | Development platform |
| Entity Framework Core 9 | Object Relational Mapping |
| Microsoft SQL Server | Database management |
| Razor Views | Frontend rendering |
| HTML & CSS | User interface |
| Data Annotations | Model validation |

## Architecture

The application follows a layered architecture with two implemented projects:

### 1. Presentation Layer (MVC)
- Handles user interactions.
- Contains MVC Controllers, Models, and Razor Views.
- Performs input validation.
- Communicates with the repository through dependency injection.

### 2. Data Access Layer (DAL)
- Contains database entity models.
- Implements Entity Framework Core DbContext.
- Defines repository interfaces.
- Implements database CRUD operations.
- Manages database migrations.

## Project Structure

```text
NewLifeHospital/
│
├── NewLifeHospital.MVC/
│   ├── Controllers/
│   │   └── PatientInfoController.cs
│   │
│   ├── Models/
│   │   ├── PatientInfo.cs
│   │   └── ErrorViewModel.cs
│   │
│   ├── Views/
│   │   ├── PatientInfo/
│   │   │   ├── RegisterForMembership.cshtml
│   │   │   ├── UpdateEmail.cshtml
│   │   │   └── CancelMembership.cshtml
│   │   └── Shared/
│   │
│   ├── Program.cs
│   └── appsettings.json
│
├── NewLifeHospital.DAL/
│   ├── Data/
│   │   └── PatientInfoDbContext.cs
│   │
│   ├── Model/
│   │   └── PatientInfoDetail.cs
│   │
│   ├── Repository/
│   │   ├── IRepository.cs
│   │   └── RepositoryImpl.cs
│   │
│   └── Migrations/
│
└── NewLifeHospital.sln
```

## Database Design

**Database:** NewLifeHospital_HonsDB

**Table:** PatientInfo

| Column | Data Type | Description |
|---|---|---|
| RegistrationId | int | Primary Key, Identity |
| PatientName | nvarchar(25) | Patient Name |
| Age | int | Patient Age |
| Gender | nvarchar(10) | Gender |
| BloodGroup | nvarchar(4) | Blood Group |
| ContactNumber | nvarchar(10) | Contact Number |
| EmailId | nvarchar(30) | Email Address |

## Application Modules

### 1. Register for Membership
Patients can submit their personal information to create a new hospital membership.

### 2. Update Email
Registered patients can modify their email address by providing their Registration ID and new email address.

### 3. Cancel Membership
Patients can cancel their existing membership by entering their Registration ID.

## Key Concepts Implemented

- Model-View-Controller (MVC) Architecture
- Entity Framework Core Code-First Approach
- Repository Design Pattern
- Dependency Injection
- SQL Server Database Connectivity
- Database Migrations
- Data Annotations
- CRUD Operations
- Structured Exception Handling

## Getting Started

### Prerequisites

- Visual Studio 2022
- .NET 9 SDK
- Microsoft SQL Server
- SQL Server Management Studio (SSMS)

### Installation and Setup

**1. Clone the repository**

```bash
git clone https://github.com/YOUR-USERNAME/NewLife-Hospital-Membership-Management-System.git
```

**2. Open the solution**

Open `NewLifeHospital.sln` in Visual Studio.

**3. Configure the database connection**

Update the `DefaultConnection` value in `appsettings.json` with your SQL Server connection string.

**4. Apply Entity Framework migrations**

Open Package Manager Console and select `NewLifeHospital.DAL` as the Default Project.

Run:

```powershell
Update-Database
```

**5. Set the startup project**

Set `NewLifeHospital.MVC` as the Startup Project.

**6. Run the application**

Press `F5` or `Ctrl + F5` in Visual Studio.

## Author

**Krishna Kant Yadav**

B.Tech – Computer Science and Engineering (Data Science)
