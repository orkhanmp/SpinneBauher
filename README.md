# SpinneBauher

A comprehensive ASP.NET Core 8.0 MVC web application for a construction company website with a full-featured admin panel.

## 📋 Project Overview

SpinneBauher is a modern, multi-layered web application built using clean architecture principles. It provides a public-facing website for showcasing construction services, projects, team members, and blog content, along with a secure admin panel for content management.

## 🏗️ Architecture

The project follows a **layered architecture** pattern with clear separation of concerns:

```
SpinneBauher/
├── 00.Core/          # Core business logic and abstractions
├── 01.Entities/      # Domain entities and DTOs
├── 02.DAL/          # Data Access Layer
├── 03.BLL/          # Business Logic Layer
└── SpinneBauherMVC/ # Presentation Layer (MVC)
```

### Layer Descriptions

#### **00.Core** - Core Layer
- **Purpose**: Contains fundamental abstractions and base classes
- **Key Components**:
  - `BaseEntity`: Base class for all entities with common properties (Id, Deleted, CreatedAt)
  - `IBaseRepository<T>`: Generic repository interface
  - `BaseRepository<T>`: Generic repository implementation
  - `BusinessRules`: Business validation logic
  - Result pattern implementations (IResult, IDataResult, SuccessResult, ErrorResult, etc.)

#### **01.Entities** - Entity Layer
- **Purpose**: Defines domain models and data transfer objects
- **Structure**:
  - **TableModels/Content**: Domain entities
    - `About`, `BlogCategory`, `BlogPost`, `ContactSubmission`
    - `HomeSlider`, `PageBanner`, `Project`, `ProjectCategory`
    - `Service`, `ServiceCategory`, `SiteSettings`
    - `TeamCategory`, `TeamMember`
  - **TableModels/Membership**: Identity entities
    - `AppUser`, `AppRole` (ASP.NET Core Identity)
  - **DTOs**: Data Transfer Objects for API/Service communication
    - AuthDTO, ContentDTO

#### **02.DAL** - Data Access Layer
- **Purpose**: Handles database operations and Entity Framework Core configuration
- **Key Components**:
  - `ApplicationDbContext`: Main database context
  - **Abstract**: Repository interfaces (13 interfaces)
  - **Concrete**: Repository implementations (13 implementations)
  - **Configuration**: Entity configurations for EF Core
  - **Migrations**: Database migration files
  - **Extension**: Helper extensions and utilities
- **Technologies**:
  - Entity Framework Core 8.0.22
  - SQL Server

#### **03.BLL** - Business Logic Layer
- **Purpose**: Implements business rules and service layer
- **Key Components**:
  - **Abstract**: Service interfaces
  - **Concrete**: Service managers (13 managers)
  - **Mapper**: AutoMapper configuration (`Map.cs`)
  - **Validation**: FluentValidation rules
  - **Extension**: Service extensions
- **Technologies**:
  - AutoMapper 16.0.0
  - FluentValidation 12.1.1

#### **SpinneBauherMVC** - Presentation Layer
- **Purpose**: ASP.NET Core MVC web application
- **Structure**:
  - **Controllers**: Public-facing controllers
    - `HomeController`, `AboutController`, `BlogController`
    - `ContactController`, `ProjectController`, `ServiceController`, `TeamController`
  - **Areas/Admin**: Admin panel
    - 16 admin controllers for content management
    - Authentication and authorization
    - User management
  - **Views**: Razor views for both public and admin areas
  - **wwwroot**: Static files (CSS, JS, images, uploads)
  - **Helper**: Utility classes
  - **Models**: View models

## 🔑 Key Features

### Public Website
- **Home Page**: Dynamic slider, featured content
- **About Page**: Company information, statistics (expert workers, happy clients, projects)
- **Services**: Categorized service listings with detailed pages
- **Projects**: Portfolio showcase with categories
- **Team**: Team member profiles with categories
- **Blog**: Multi-category blog system with posts
- **Contact**: Contact form with submission management

### Admin Panel
- **Dashboard**: Overview and statistics
- **Content Management**:
  - Home Slider Management
  - About Page Editor
  - Service & Service Category CRUD
  - Project & Project Category CRUD
  - Team Member & Team Category CRUD
  - Blog Post & Blog Category CRUD
  - Page Banner Management
  - Site Settings Configuration
- **Contact Submissions**: View and manage contact form submissions
- **User Management**: Admin user management
- **Authentication**: Secure login/logout with ASP.NET Core Identity

## 🛠️ Technology Stack

### Backend
- **Framework**: ASP.NET Core 8.0 MVC
- **Language**: C# (.NET 8.0)
- **ORM**: Entity Framework Core 8.0.22
- **Database**: SQL Server (LocalDB)
- **Authentication**: ASP.NET Core Identity
- **Validation**: FluentValidation 12.1.1
- **Mapping**: AutoMapper 16.0.0

### Frontend
- **Views**: Razor Pages (.cshtml)
- **Styling**: CSS (custom + libraries)
- **JavaScript**: jQuery and custom scripts
- **Admin Template**: Custom admin panel template

## 📦 Database

**Database Name**: `SpinneBauherDb`

**Connection String**: 
```
Server=localhost;Database=SpinneBauherDb;Trusted_Connection=True;TrustServerCertificate=true
```

### Main Tables
- Content tables: About, HomeSlider, Services, Projects, Team, Blog, PageBanner, SiteSettings
- Category tables: ServiceCategory, ProjectCategory, TeamCategory, BlogCategory
- Membership: AspNetUsers, AspNetRoles (Identity tables)
- ContactSubmission: Contact form data

## 🚀 Getting Started

### Prerequisites
- .NET 8.0 SDK
- SQL Server or SQL Server Express
- Visual Studio 2022 (recommended) or VS Code

### Installation

1. **Clone the repository**
   ```bash
   cd C:\Users\orkhan\Desktop\FinalProject\SpinneBauher\SpinneBauher
   ```

2. **Update Database Connection**
   - Open `SpinneBauherMVC/appsettings.json`
   - Verify/update the connection string if needed

3. **Apply Migrations**
   ```bash
   dotnet ef database update --project 02.DAL/DAL --startup-project SpinneBauherMVC
   ```

4. **Run the Application**
   ```bash
   dotnet run --project SpinneBauherMVC
   ```

5. **Access the Application**
   - Public Site: `https://localhost:5001` or `http://localhost:5000`
   - Admin Panel: `https://localhost:5001/Admin`

### Default Admin Credentials
The application includes a membership seeding mechanism (`app.SeedMembership()` in `Program.cs`). Check the seeding extension for default admin credentials.

## 🔒 Security Features

- **ASP.NET Core Identity**: User authentication and authorization
- **Password Requirements**:
  - Minimum 6 characters
  - Requires digit
  - Requires lowercase letter
  - Requires uppercase letter
  - Non-alphanumeric characters optional
- **Cookie Authentication**: 7-day expiration with sliding expiration
- **Area-based Authorization**: Admin area protected with authentication
- **Soft Delete**: Entities use soft delete (Deleted flag) instead of hard delete

## 📁 Project Structure Details

### Dependency Flow
```
SpinneBauherMVC → BLL → DAL → Entities → Core
```

### Design Patterns Used
- **Repository Pattern**: Data access abstraction
- **Service Layer Pattern**: Business logic encapsulation
- **Result Pattern**: Standardized operation results
- **Dependency Injection**: Built-in ASP.NET Core DI
- **Generic Repository**: Reusable CRUD operations
- **AutoMapper**: Object-to-object mapping
- **Area-based Routing**: Separation of admin and public routes

## 🎨 Admin Panel Features

The admin panel (`/Admin`) provides comprehensive content management:

1. **Dashboard** - Overview and quick stats
2. **Home Slider** - Manage homepage carousel
3. **About** - Edit about page content
4. **Services** - CRUD for services and categories
5. **Projects** - CRUD for projects and categories
6. **Team** - CRUD for team members and categories
7. **Blog** - CRUD for blog posts and categories
8. **Page Banners** - Manage page header banners
9. **Site Settings** - Global site configuration
10. **Contact Submissions** - View contact form entries
11. **User Management** - Manage admin users
12. **Account** - Login/Logout functionality

## 📝 Configuration

### Application Settings (`appsettings.json`)
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=SpinneBauherDb;..."
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

### Routing Configuration
- **Default Route**: `{controller=Home}/{action=Index}/{id?}`
- **Admin Area Route**: `{area:exists}/{controller=Dashboard}/{action=Index}/{id?}`
- **Login Path**: `/Admin/Account/Login`
- **Access Denied Path**: `/Admin/Account/AccessDenied`

## 🧪 Development

### Adding New Entities

1. Create entity in `01.Entities/TableModels/Content`
2. Add DbSet in `ApplicationDbContext`
3. Create repository interface in `02.DAL/Abstract`
4. Implement repository in `02.DAL/Concrete`
5. Create service interface in `03.BLL/Abstract`
6. Implement service in `03.BLL/Concrete`
7. Register in DI container (`Program.cs`)
8. Create migration and update database

### Code Generation
The project uses:
- **Microsoft.VisualStudio.Web.CodeGeneration.Design** (8.0.22) for scaffolding

## 📄 License

This project is a final project for educational purposes.

## 👥 Author

Developed as a comprehensive construction company website management system.

---

**Note**: This is a production-ready application with proper architecture, security, and scalability considerations. The layered approach ensures maintainability and testability.
