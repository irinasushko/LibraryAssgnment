# LibrarySolution (.NET 7 + gRPC + REST API)

This project is a Library system consisting of:

- A **gRPC service** that manages library data (Books, Users, Loans) using **EF Core + SQLite**
- A **REST API** exposing library statistics by calling the gRPC backend
- A **Domain** project containing core entities and utility methods
- A **Test Suite** with Unit, Functional, Integration, and System tests

This solution demonstrates layered architecture, clear separation of concerns, and comprehensive automated test coverage.

---
## Technology Stack

| Layer | Technology |
|-------|------------|
| Backend | ASP.NET Core **gRPC** |
| REST API | ASP.NET Core Minimal API |
| Database | SQLite + EF Core 7 |
| Testing | xUnit, TestServer, EFCore InMemory |

---

## Features

| Feature | REST Endpoint | gRPC Method |
|--------|---------------|-------------|
| Most borrowed books | `/api/inventory/most-borrowed` | `GetMostBorrowedBooks` |
| Top borrowers in time range | `/api/users/top-borrowers` | `GetTopBorrowers` |
| Reading pace per user | `/api/users/{id}/reading-pace` | `GetReadingPace` |
| Related books | `/api/books/{id}/related` | `GetRelatedBooks` |

Data is automatically **seeded** using EF Core on startup.

---

## How to Run the Project

### Prepare the database (EF Core Migrations)

In Visual Studio:
- **Startup Project** = `LibService`
- **Default Project** = `LibService`
- Open **Package Manager Console** and execute:

powershell
Add-Migration InitialCreate
Update-Database

Start the backend services

Run the projects in this order:

A) gRPC Service
LibService → Run (F5)


Expected console output:

Now listening on: https://localhost:7136
Database seeded with sample data

B) REST API
LibApi → Run (F5)


Swagger UI launches automatically:
https://localhost:<port>/swagger

## Automated Test Suite

All tests are located in the LibraryTests project.

Run all tests with:

cd src/LibraryTests
dotnet test

## Additional Notes

Designed using Clean Architecture principles

Uses .proto contract-first design for gRPC

EF Core migrations allow versioned DB changes

Seed data ensures API functionality on first run

High test coverage meets assignment requirements

## Submission Deliverables

✔ Source code
✔ Database migrations
✔ Automated tests
✔ README with running instructions (this file)
