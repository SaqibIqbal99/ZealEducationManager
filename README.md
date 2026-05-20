[![.NET](https://img.shields.io/badge/.NET%209-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)
[![GitHub repo size](https://img.shields.io/github/repo-size/SaqibIqbal99/ZealEducationManager)](https://github.com/SaqibIqbal99/ZealEducationManager)
# Zeal Education Manager

An advanced **Education Management System** built with **ASP.NET Core 9**, designed with a modern UI, secure authentication, and powerful admin tools.

---

# Features

- Modern **2026 UI Design** with Dark/Light Mode
- Contact Form with Email Notifications
- Admin Dashboard Panel
- Contact Messages in Chat Style
- Bulk Delete Functionality
- Search & Filter System
- Export Data to Excel
- Role-Based Authentication
  - Admin
  - Staff
  - Student
- Fully Responsive Layout

---

# Tech Stack

| Technology | Usage |
|------------|-------|
| ASP.NET Core 9 | Backend Framework |
| Entity Framework Core | ORM |
| SQL Server | Database |
| Bootstrap 5 | UI Framework |
| jQuery | Frontend Interactions |
| EPPlus | Excel Export |

---

# Screenshots

| Hero Section | What We Offer | Dark Mode |
|--------------|---------------|-----------|
| ![Hero](Screenshots/Hero%20section.png) | ![What We Offer](Screenshots/WHAT%20WE%20OFFER.png) | ![Dark Mode](Screenshots/Dark%20mode%20toggle%20on.png) |

| Contact Form | Admin Dashboard |
|--------------|------------------|
| ![Contact](Screenshots/Contact%20form.png) | ![Admin](Screenshots/Admin%20Dashboard.png) |

---

# Setup Instructions

## Prerequisites

Before running the project, make sure you have installed:

- [.NET 9 SDK](https://dotnet.microsoft.com/download)
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads)

---

# Installation Steps

### Clone the Repository

```bash
git clone https://github.com/SaqibIqbal99/ZealEducationManager.git
```

### Open the Solution

Open the solution in **Visual Studio 2022** or later.

---

### Configure Database

Update the connection string in:

```json
appsettings.json
```

Example:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.;Database=ZealEducationDB;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

---

### Restore NuGet Packages

```bash
dotnet restore
```

---

### Run Database Migrations

```bash
dotnet ef database update
```

---

### Run the Project

Using Visual Studio:

```bash
Press F5
```

OR using CLI:

```bash
dotnet run
```

---

# Default Admin Credentials

| Email | Password |
|-------|-----------|
| admin@zealedu.com | Admin@123 |

---

# Contact

## Developer

**Saqib Iqbal**

- GitHub: [SaqibIqbal99](https://github.com/SaqibIqbal99)
- Email: saqibmk99@gmail.com

---

# Support

If you like this project, don't forget to:

- Star the repository
- Fork the project
- Contribute to improve it
