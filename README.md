# Employee-Project Management System

A robust ASP.NET Core MVC application designed for comprehensive management of organizational resources, including employees, departments, and project allocations.

## 🌟 Project Overview

This system provides a centralized platform for HR and Project Managers to:
- **Track Workforce**: Maintain detailed records of employees and their departmental roles.
- **Manage Projects**: Oversee project lifecycles, budgets, and team compositions.
- **Analyze Allocation**: Use the dynamic dashboard to visualize how resources are distributed across the organization.

## 🚀 Key Features

### 📊 Dynamic Dashboard
- **Total Metrics**: Instant view of total employees, departments, and active projects.
- **Visual Insights**: Charts and tables showing project status distribution and department sizes.

### 👥 Employee Management
- **Profile Management**: CRUD operations for employee personal and professional data.
- **Department Mapping**: Assign and move employees between departments seamlessly.
- **Project Assignment**: Track which projects an employee is currently contributing to.

### 🏢 Department Organization
- **Hierarchical View**: Organize the company into logical units.
- **Resource Overview**: View all employees and projects associated with a specific department.

### 🏗 Project Tracking
- **Lifecycle Management**: From 'Planned' to 'Completed'.
- **Team Composition**: View and manage the list of employees assigned to each project.

### 🔐 Security & Identity
- **Integrated Auth**: Powered by ASP.NET Core Identity.
- **Secure Access**: Protected routes and actions ensured by modern authentication standards.

## 🛠 Technology Stack

- **Backend**: .NET 10.0 (C#)
- **Architecture**: Model-View-Controller (MVC)
- **Database**: SQL Server (primary) with support for LocalDB/SQLite
- **Persistence**: Entity Framework Core 10.0 (Code-First approach)
- **Frontend**: 
  - Razor Pages for dynamic rendering
  - Bootstrap 5 for responsive design
  - Custom CSS and JavaScript for enhanced UI/UX
- **Auth**: Microsoft ASP.NET Core Identity

## 📂 Project Structure

```text
├── Controllers/         # Application logic (Dashboard, Employees, etc.)
├── Data/                # ApplicationDbContext and database initialization
├── Migrations/         # EF Core version-controlled schema changes
├── Models/              # Domain entities (Department, Employee, Project, EmployeeProject)
├── Properties/          # Environment and launch settings
├── Views/              # UI templates organized by controller
│   ├── Shared/         # Layouts, partials (e.g., _LoginPartial)
│   └── ...
├── wwwroot/            # Static assets (custom CSS, JS, Bootstrap)
├── appsettings.json    # Application configuration and connection strings
└── Program.cs          # Application entry point and service registration
```

## 🏁 Detailed Setup & Execution

### 📋 Prerequisites
- **.NET 10 SDK**: [Download here](https://dotnet.microsoft.com/download/dotnet/10.0)
- **Database**: SQL Server Express or LocalDB.
- **IDE**: Visual Studio 2022 (recommended) or VS Code with C# Dev Kit.

### ⚙️ Step-by-Step Installation

1. **Clone the Repository**
   ```bash
   git clone https://github.com/yourusername/projj.git
   cd projj
   ```

2. **Database Configuration**
   Open `appsettings.json` and locate the `ConnectionStrings` section. Ensure the `DefaultConnection` matches your local SQL Server instance:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=EmployeeProjectDb;Trusted_Connection=True;MultipleActiveResultSets=true"
   }
   ```

3. **Install Dependencies & Tools**
   Ensure you have the EF Core tools installed globally:
   ```bash
   dotnet tool install --global dotnet-ef
   ```
   Then restore project dependencies:
   ```bash
   dotnet restore
   ```

4. **Initialize the Database**
   Apply the migrations to create the database schema:
   ```bash
   dotnet ef database update
   ```

5. **Run the Application**
   ```bash
   dotnet run
   ```
   Open your browser to the URL shown in the terminal (usually `https://localhost:5001` or `http://localhost:5000`).

## 🛠 Troubleshooting

- **Database Connection Error**: Verify your SQL Server service is running and the connection string in `appsettings.json` is correct.
- **Migration Issues**: If `dotnet ef` fails, ensure you are in the project root directory and the SDK version is correct (`dotnet --version`).
- **Missing UI Styles**: Ensure `wwwroot` files are present and not blocked by browser cache or ad-blockers.

## 🤝 Contributing
1. Fork the project.
2. Create your Feature Branch (`git checkout -b feature/AmazingFeature`).
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`).
4. Push to the Branch (`git push origin feature/AmazingFeature`).
5. Open a Pull Request.

## 📄 License
Distributed under the MIT License. See `LICENSE` for more information.
