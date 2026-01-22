using TodoApi.Models;

namespace TodoApi.Services;

/// <summary>
/// Interface defining the contract for Todo service operations.
/// </summary>
public interface ITodoService
{
    /// <summary>
    /// Retrieves all todo items.
    /// </summary>
    /// <returns>A collection of all todo items</returns>
    Task<IEnumerable<Todo>> GetAllTodosAsync();

    /// <summary>
    /// Retrieves a specific todo item by its ID.
    /// </summary>
    /// <param name="id">The ID of the todo item to retrieve</param>
    /// <returns>The todo item if found, null otherwise</returns>
    Task<Todo?> GetTodoByIdAsync(int id);

    /// <summary>
    /// Creates a new todo item.
    /// </summary>
    /// <param name="createTodoDto">The data for creating the todo item</param>
    /// <returns>The newly created todo item</returns>
    Task<Todo> CreateTodoAsync(CreateTodoDto createTodoDto);

    /// <summary>
    /// Updates an existing todo item.
    /// </summary>
    /// <param name="id">The ID of the todo item to update</param>
    /// <param name="updateTodoDto">The updated data for the todo item</param>
    /// <returns>The updated todo item if found, null otherwise</returns>
    Task<Todo?> UpdateTodoAsync(int id, UpdateTodoDto updateTodoDto);

    /// <summary>
    /// Deletes a todo item by its ID.
    /// </summary>
    /// <param name="id">The ID of the todo item to delete</param>
    /// <returns>True if the item was deleted, false if not found</returns>
    Task<bool> DeleteTodoAsync(int id);
}

/// <summary>
/// In-memory implementation of the Todo service for demonstration purposes.
/// In a real application, this would typically interact with a database.
/// </summary>
public class InMemoryTodoService : ITodoService
{
    private readonly List<Todo> _todos;
    private int _nextId;

    public InMemoryTodoService()
    {
        _todos = new List<Todo>();
        _nextId = 1;
        
        // Add some sample data for demonstration
        SeedSampleData();
    }

    public Task<IEnumerable<Todo>> GetAllTodosAsync()
    {
        return Task.FromResult(_todos.AsEnumerable());
    }

    public Task<Todo?> GetTodoByIdAsync(int id)
    {
        var todo = _todos.FirstOrDefault(t => t.Id == id);
        return Task.FromResult(todo);
    }

    public Task<Todo> CreateTodoAsync(CreateTodoDto createTodoDto)
    {
        var todo = new Todo
        {
            Id = _nextId++,
            Title = createTodoDto.Title,
            Description = createTodoDto.Description,
            IsCompleted = false,
            CreatedDate = DateTime.UtcNow,
            UpdatedDate = null
        };

        _todos.Add(todo);
        return Task.FromResult(todo);
    }

    public Task<Todo?> UpdateTodoAsync(int id, UpdateTodoDto updateTodoDto)
    {
        var todo = _todos.FirstOrDefault(t => t.Id == id);
        if (todo == null)
        {
            return Task.FromResult<Todo?>(null);
        }

        // Update only the properties that are provided
        if (!string.IsNullOrWhiteSpace(updateTodoDto.Title))
        {
            todo.Title = updateTodoDto.Title;
        }

        if (updateTodoDto.Description != null)
        {
            todo.Description = updateTodoDto.Description;
        }

        if (updateTodoDto.IsCompleted.HasValue)
        {
            todo.IsCompleted = updateTodoDto.IsCompleted.Value;
        }

        todo.UpdatedDate = DateTime.UtcNow;

        return Task.FromResult<Todo?>(todo);
    }

    public Task<bool> DeleteTodoAsync(int id)
    {
        var todo = _todos.FirstOrDefault(t => t.Id == id);
        if (todo == null)
        {
            return Task.FromResult(false);
        }

        _todos.Remove(todo);
        return Task.FromResult(true);
    }

    /// <summary>
    /// Seeds the service with sample todo items for demonstration purposes.
    /// </summary>
    private void SeedSampleData()
    {
        var sampleTodos = new[]
        {
            new Todo { Id = _nextId++, Title = "Learn ASP.NET Core", Description = "Study the fundamentals of ASP.NET Core Web API", IsCompleted = false, CreatedDate = DateTime.UtcNow.AddDays(-2) },
            new Todo { Id = _nextId++, Title = "Build Todo API", Description = "Create a RESTful API for managing todo items", IsCompleted = true, CreatedDate = DateTime.UtcNow.AddDays(-1), UpdatedDate = DateTime.UtcNow.AddHours(-2) },
            new Todo { Id = _nextId++, Title = "Add Swagger Documentation", Description = "Document the API endpoints using Swagger/OpenAPI", IsCompleted = false, CreatedDate = DateTime.UtcNow }
        };

        _todos.AddRange(sampleTodos);
    }
}