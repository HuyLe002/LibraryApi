# Library Management API

A RESTful API for managing a small library: books, members, and borrowing/returning.
Built with ASP.NET Core 8, Entity Framework Core and SQLite.

## Features
- CRUD for books with search and pagination
- Member management with unique email validation
- Borrow and return books; stock is updated automatically
- Rejects borrowing when a book is out of stock
- Overdue detection for active loans
- Swagger UI for interactive API docs

## Tech stack
ASP.NET Core 8 · EF Core 8 · SQLite · Swagger

## Getting started

Requirements: [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

```bash
git clone https://github.com/<your-username>/<repo-name>.git
cd <repo-name>/LibraryApi
dotnet run
```

The database is created and seeded with sample data automatically on first run.
Open Swagger at `http://localhost:5227/swagger` or
`https://localhost:7256/swagger` when using the matching launch profile.

## API overview
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | /api/books?search=&page=&pageSize= | List books (search, paging) |
| GET | /api/books/{id} | Get one book |
| POST | /api/books | Create a book |
| PUT | /api/books/{id} | Update a book |
| DELETE | /api/books/{id} | Delete a book (409 if it has loan history) |
| GET | /api/members | List members |
| GET | /api/members/{id} | Get one member |
| POST | /api/members | Create a member |
| GET | /api/loans?activeOnly=true | List loans |
| GET | /api/loans/{id} | Get one loan |
| POST | /api/loans | Borrow a book |
| POST | /api/loans/{id}/return | Return a book |

## Data model
```mermaid
erDiagram
    BOOK ||--o{ LOAN : "is borrowed in"
    MEMBER ||--o{ LOAN : makes
```

## What I learned
- Designing REST endpoints and proper status codes (400, 404, 409)
- EF Core migrations, relationships and transactions
- Validating input with DTOs and data annotations
