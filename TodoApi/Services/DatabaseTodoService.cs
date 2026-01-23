using Microsoft.EntityFrameworkCore;
using TodoApi.Data;
using TodoApi.Models;

namespace TodoApi.Services;

public class DatabaseTodoService : ITodoService
{
    private readonly TodoDbContext _context;
    private readonly ILogger<DatabaseTodoService> _logger;

    public DatabaseTodoService(TodoDbContext context, ILogger<DatabaseTodoService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IEnumerable<Todo>> GetAllTodosAsync()
    {
        try
        {
            _logger.LogInformation("Retrieving all todos from database");
            return await _context.Todos.OrderByDescending(t => t.CreatedDate).ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving todos from database");
            throw;
        }
    }

    public async Task<Todo?> GetTodoByIdAsync(int id)
    {
        try
        {
            _logger.LogInformation("Retrieving todo with id {Id} from database", id);
            return await _context.Todos.FindAsync(id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving todo with id {Id} from database", id);
            throw;
        }
    }

    public async Task<Todo> CreateTodoAsync(CreateTodoDto createTodoDto)
    {
        try
        {
            _logger.LogInformation("Creating new todo in database: {Title}", createTodoDto.Title);
            
            var todo = new Todo
            {
                Title = createTodoDto.Title,
                Description = createTodoDto.Description ?? string.Empty,
                IsCompleted = false,
                CreatedDate = DateTime.UtcNow,
                UpdatedDate = DateTime.UtcNow
            };

            _context.Todos.Add(todo);
            await _context.SaveChangesAsync();
            
            _logger.LogInformation("Created todo with id {Id}", todo.Id);
            return todo;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating todo: {Title}", createTodoDto.Title);
            throw;
        }
    }

    public async Task<Todo?> UpdateTodoAsync(int id, UpdateTodoDto updateTodoDto)
    {
        try
        {
            _logger.LogInformation("Updating todo with id {Id} in database", id);
            
            var todo = await _context.Todos.FindAsync(id);
            if (todo == null)
            {
                _logger.LogWarning("Todo with id {Id} not found for update", id);
                return null;
            }

            todo.Title = updateTodoDto.Title ?? todo.Title;
            todo.Description = updateTodoDto.Description ?? todo.Description;
            todo.IsCompleted = updateTodoDto.IsCompleted ?? todo.IsCompleted;
            todo.UpdatedDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            
            _logger.LogInformation("Updated todo with id {Id}", id);
            return todo;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating todo with id {Id}", id);
            throw;
        }
    }

    public async Task<bool> DeleteTodoAsync(int id)
    {
        try
        {
            _logger.LogInformation("Deleting todo with id {Id} from database", id);
            
            var todo = await _context.Todos.FindAsync(id);
            if (todo == null)
            {
                _logger.LogWarning("Todo with id {Id} not found for deletion", id);
                return false;
            }

            _context.Todos.Remove(todo);
            await _context.SaveChangesAsync();
            
            _logger.LogInformation("Deleted todo with id {Id}", id);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting todo with id {Id}", id);
            throw;
        }
    }
}