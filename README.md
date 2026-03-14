# Library Management Web Application

A complete ASP.NET Core MVC application for managing a library's book inventory. This application implements full CRUD (Create, Read, Update, Delete) functionality with structured UI components and data management techniques.

## Features
- **Dashboard**: High-level overview with navigation cards.
- **Book Catalog**: Searchable and filterable table listing of all books.
- **Full CRUD**: Add, Edit, View, and Delete books.
- **Mock Persistence**: Uses an in-memory static list (perfect for immediate testing).
- **Modern UI**: Styled with Bootstrap 5 and Bootstrap Icons.
- **Server-side Validation**: Data integrity enforced via Data Annotations.

## Prerequisites
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Any modern web browser
- Code editor like VS Code or Visual Studio 2022

## Installation & Setup

1.  **Clone or Copy** the files into a local folder named `LibraryManagement`.
2.  **Open a terminal** in that folder.
3.  **Restore dependencies**:
    dotnet restore

## Running the Application

1.  **Start the application**:
    dotnet run

2.  **Access the web app**:
    Open your browser to `http://localhost:5000` or `https://localhost:5001`.

## Key Implementation Details

### Data Passing Logic
- **ViewBag/ViewData**: Used for passing incidental data (like Category lists) to Views for dropdowns.
- **TempData**: Used to persist a "Selected Date" across requests (e.g., from the Index page to the Details page using `TempData.Peek()`).

### Concepts Demonstrated
- **Polymorphism**: The Book model represents a standard entity that can be extended for specialized types (e.g., AudioBooks) in the View using pattern matching.
- **Middleware Pipeline**: Includes `UseStaticFiles()` which handles static assets (CSS/JS/Images) before routing logic.
- **Convention-based Routing**: Using the `{controller}/{action}/{id}` pattern.

## Troubleshooting
- **HTTPS Errors**: If you encounter certificate issues locally, run `dotnet dev-certs https --trust`.
- **Port Conflict**: If port 5000/5001 is busy, the app will try an alternative. Look at the terminal output for the "Now listening on" message.

## File Structure
- `Controllers/`: Contains `BookController` (inventory logic) and `HomeController`.
- `Models/`: Data schema for `Book`.
- `Views/`: Razor templates for all UI pages.
- `Program.cs`: App entry point and service configuration.
