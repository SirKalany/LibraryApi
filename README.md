# LibraryApi — ASP.NET Core Web API

The console app converted into a real Web API, with an HTML frontend.

## How to run

**Step 1 — Start the API:**
```bash
cd LibraryApi
dotnet run
# API is now running on http://localhost:5000
```

**Step 2 — Open the frontend:**
- Open `wwwroot/index.html` with the **Live Server** extension in VS Code
- It will connect to the API automatically

---

## 🗺️ API Endpoints

| Method | URL | Description |
|--------|-----|-------------|
| GET    | /api/books              | List all books |
| GET    | /api/books?genre=Fiction| Filter by genre |
| GET    | /api/books/{id}         | Get one book |
| POST   | /api/books              | Add a book |
| PUT    | /api/books/{id}/checkout| Check out a book |
| PUT    | /api/books/{id}/return  | Return a book |
| GET    | /api/books/{id}/reviews | Get reviews |
| POST   | /api/books/{id}/reviews | Add a review |
| GET    | /api/books/stats        | Library stats |

---

## New concepts vs the console app

| Concept | Where |
|---|---|
| `[ApiController]`, `[Route]`, `[HttpGet/Post/Put]` | `Controllers/BooksController.cs` |
| Dependency Injection (`AddSingleton`, constructor injection) | `Program.cs` + controller |
| HTTP status codes (`Ok`, `NotFound`, `BadRequest`, `CreatedAtAction`) | Controller methods |
| `[FromQuery]`, `[FromBody]` — reading URL params and JSON body | Controller methods |
| DTOs (Data Transfer Objects) | `Models/Dtos.cs` |
| CORS configuration | `Program.cs` |
| `async/await` + `fetch` in JavaScript | `wwwroot/index.html` |

---

## Project structure

```
LibraryApi/
├── LibraryApi.csproj
├── Program.cs                  ← startup, DI, middleware
├── Controllers/
│   └── BooksController.cs      ← HTTP endpoints
├── Models/
│   ├── Book.cs
│   ├── Review.cs
│   └── Dtos.cs                 ← request shapes
├── Services/
│   └── LibraryService.cs       ← business logic
└── wwwroot/
    └── index.html              ← frontend (open with Live Server)
```
