# Todo API - ASP.NET Core Web API

A simple, beginner-friendly Todo API built with ASP.NET Core, featuring Swagger documentation and in-memory storage.

## 🚀 Features

- **RESTful API** - Standard HTTP methods for CRUD operations
- **Swagger/OpenAPI** - Interactive API documentation
- **In-Memory Storage** - Simple data persistence for demo purposes
- **CORS Support** - Cross-origin resource sharing enabled
- **Input Validation** - Data annotations for request validation
- **Comprehensive Logging** - Built-in logging for debugging
- **Health Check** - Simple endpoint to verify API status

## 🏃‍♂️ Getting Started

### Prerequisites

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download) or later
- Any IDE that supports .NET (Visual Studio, Visual Studio Code, JetBrains Rider)

### Running the Application

1. **Navigate to the project directory:**
   ```bash
   cd TodoApi
   ```

2. **Restore packages:**
   ```bash
   dotnet restore
   ```

3. **Run the application:**
   ```bash
   dotnet run
   ```

4. **Access the API:**
   - **Swagger UI:** https://localhost:7000 (or http://localhost:5000)
   - **API Base URL:** https://localhost:7000/api

## 📚 API Endpoints

### Todo Items

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/api/todos` | Get all todo items |
| `GET` | `/api/todos/{id}` | Get a specific todo item |
| `POST` | `/api/todos` | Create a new todo item |
| `PUT` | `/api/todos/{id}` | Update a todo item |
| `DELETE` | `/api/todos/{id}` | Delete a todo item |
| `PATCH` | `/api/todos/{id}/complete` | Mark a todo as completed |

### Other Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/health` | Health check endpoint |

## 🔧 Usage Examples

### Create a Todo Item

```bash
curl -X POST "https://localhost:7000/api/todos" \
  -H "Content-Type: application/json" \
  -d '{
    "title": "Learn ASP.NET Core",
    "description": "Complete the tutorial and build a todo API"
  }'
```

### Get All Todo Items

```bash
curl -X GET "https://localhost:7000/api/todos"
```

### Update a Todo Item

```bash
curl -X PUT "https://localhost:7000/api/todos/1" \
  -H "Content-Type: application/json" \
  -d '{
    "title": "Learn ASP.NET Core - Updated",
    "isCompleted": true
  }'
```

### Mark Todo as Complete

```bash
curl -X PATCH "https://localhost:7000/api/todos/1/complete"
```

## 📖 Data Models

### Todo Model

```json
{
  "id": 1,
  "title": "Sample Todo",
  "description": "This is a sample todo item",
  "isCompleted": false,
  "createdDate": "2024-01-22T10:00:00Z",
  "updatedDate": null
}
```

### Create Todo Request

```json
{
  "title": "Required string (1-200 characters)",
  "description": "Optional string (max 1000 characters)"
}
```

### Update Todo Request

```json
{
  "title": "Optional string (1-200 characters)",
  "description": "Optional string (max 1000 characters)",
  "isCompleted": true
}
```

## 🛠️ Project Structure

```
TodoApi/
├── Controllers/
│   └── TodosController.cs      # API endpoints
├── Models/
│   ├── Todo.cs                 # Todo entity model
│   └── TodoDto.cs             # Data transfer objects
├── Services/
│   └── TodoService.cs         # Business logic and data access
├── Program.cs                 # Application configuration
├── TodoApi.csproj            # Project file
└── README.md                 # This file
```

## 🔍 Key Concepts for Beginners

### 1. **Controllers**
Controllers handle HTTP requests and return responses. The `TodosController` defines all the API endpoints.

### 2. **Services**
Services contain the business logic. The `ITodoService` interface defines what operations are available, and `InMemoryTodoService` implements them.

### 3. **Models & DTOs**
- **Models** represent the data structure (`Todo`)
- **DTOs** (Data Transfer Objects) define what data can be sent in requests (`CreateTodoDto`, `UpdateTodoDto`)

### 4. **Dependency Injection**
The service is registered in `Program.cs` and injected into the controller, making the code testable and maintainable.

### 5. **Swagger/OpenAPI**
Automatically generates interactive documentation for your API, accessible at the root URL when running in development mode.

## 🚀 Next Steps

To make this production-ready, consider:

1. **Database Integration** - Replace in-memory storage with Entity Framework Core and a real database
2. **Authentication & Authorization** - Add JWT token-based authentication
3. **Validation** - Add more comprehensive input validation
4. **Error Handling** - Implement global exception handling middleware
5. **Testing** - Add unit and integration tests
6. **Deployment** - Deploy to Azure, AWS, or other cloud platforms
7. **Caching** - Add Redis or in-memory caching for better performance
8. **Rate Limiting** - Protect against API abuse

## 📄 License

This project is for educational purposes. Feel free to use it as a starting point for your own projects!