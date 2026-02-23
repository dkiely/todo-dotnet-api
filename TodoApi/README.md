# Todo API — ASP.NET Core 8 CRUD REST API

A clean, minimal Todo REST API built with **C# / ASP.NET Core 8**.  
Uses an in-memory store by default — easy to swap for EF Core + any database.

---

## 🚀 Getting Started

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download)

### Run
```bash
cd TodoApi
dotnet run
```

The API starts on `http://localhost:5000` (and `https://localhost:5001`).  
Swagger UI is available at `http://localhost:5000/swagger` in Development mode.

---

## 📁 Project Structure

```
TodoApi/
├── Controllers/
│   └── TodosController.cs   # HTTP endpoints
├── Models/
│   └── TodoItem.cs          # Domain model + request DTOs
├── Services/
│   └── TodoService.cs       # Business logic + in-memory store
├── Program.cs               # App entry point / DI wiring
└── appsettings.json
```

---

## 🔌 API Endpoints

| Method   | Endpoint                       | Description                |
|----------|--------------------------------|----------------------------|
| `GET`    | `/api/todos`                   | List all todos             |
| `GET`    | `/api/todos?completed=true`    | Filter by completion state |
| `GET`    | `/api/todos/{id}`              | Get a single todo          |
| `POST`   | `/api/todos`                   | Create a new todo          |
| `PUT`    | `/api/todos/{id}`              | Update a todo              |
| `PATCH`  | `/api/todos/{id}/complete`     | Mark a todo as complete    |
| `DELETE` | `/api/todos/{id}`              | Delete a todo              |

---

## 📬 Request / Response Examples

### Create a Todo
```http
POST /api/todos
Content-Type: application/json

{
  "title": "Buy groceries",
  "description": "Milk, eggs, bread"
}
```
**Response 201**
```json
{
  "id": 1,
  "title": "Buy groceries",
  "description": "Milk, eggs, bread",
  "isCompleted": false,
  "createdAt": "2025-01-01T12:00:00Z",
  "completedAt": null
}
```

### Update a Todo
```http
PUT /api/todos/1
Content-Type: application/json

{
  "title": "Buy groceries",
  "description": "Milk, eggs, bread, butter",
  "isCompleted": false
}
```

### Mark Complete
```http
PATCH /api/todos/1/complete
```

### Delete a Todo
```http
DELETE /api/todos/1
```
**Response 204 No Content**

---

## 🗄️ Switching to a Real Database (EF Core)

1. Add NuGet packages:
   ```bash
   dotnet add package Microsoft.EntityFrameworkCore.SqlServer
   dotnet add package Microsoft.EntityFrameworkCore.Design
   ```

2. Create a `DbContext`:
   ```csharp
   public class TodoDbContext(DbContextOptions<TodoDbContext> options) : DbContext(options)
   {
       public DbSet<TodoItem> Todos => Set<TodoItem>();
   }
   ```

3. Register it in `Program.cs`:
   ```csharp
   builder.Services.AddDbContext<TodoDbContext>(opt =>
       opt.UseSqlServer(builder.Configuration.GetConnectionString("Default")));
   ```

4. Replace `TodoService` with an EF Core-backed implementation and update the DI registration.

---

## 🧪 Testing with curl

```bash
# Create
curl -s -X POST http://localhost:5000/api/todos \
  -H "Content-Type: application/json" \
  -d '{"title":"Learn ASP.NET Core","description":"Build a CRUD API"}' | jq

# List all
curl -s http://localhost:5000/api/todos | jq

# Get one
curl -s http://localhost:5000/api/todos/1 | jq

# Update
curl -s -X PUT http://localhost:5000/api/todos/1 \
  -H "Content-Type: application/json" \
  -d '{"title":"Learn ASP.NET Core","isCompleted":true}' | jq

# Delete
curl -s -X DELETE http://localhost:5000/api/todos/1 -w "%{http_code}"
```
