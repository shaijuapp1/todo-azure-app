using Microsoft.AspNetCore.Mvc;
using TodoApi.Models;
using TodoApi.Services;

namespace TodoApi.Controllers;

/// <summary>
/// Controller for managing Todo items.
/// Provides RESTful endpoints for CRUD operations on todo items.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class TodosController : ControllerBase
{
    private readonly ITodoService _todoService;
    private readonly ILogger<TodosController> _logger;

    public TodosController(ITodoService todoService, ILogger<TodosController> logger)
    {
        _todoService = todoService;
        _logger = logger;
    }

    /// <summary>
    /// Retrieves all todo items.
    /// </summary>
    /// <returns>A list of all todo items</returns>
    /// <response code="200">Returns the list of todo items</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<Todo>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<Todo>>> GetAllTodos()
    {
        _logger.LogInformation("Retrieving all todo items");
        var todos = await _todoService.GetAllTodosAsync();
        return Ok(todos);
    }

    /// <summary>
    /// Retrieves a specific todo item by its ID.
    /// </summary>
    /// <param name="id">The ID of the todo item to retrieve</param>
    /// <returns>The todo item if found</returns>
    /// <response code="200">Returns the todo item</response>
    /// <response code="404">If the todo item is not found</response>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(Todo), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Todo>> GetTodo(int id)
    {
        _logger.LogInformation("Retrieving todo item with ID: {Id}", id);
        
        var todo = await _todoService.GetTodoByIdAsync(id);
        if (todo == null)
        {
            _logger.LogWarning("Todo item with ID: {Id} not found", id);
            return NotFound($"Todo item with ID {id} not found");
        }

        return Ok(todo);
    }

    /// <summary>
    /// Creates a new todo item.
    /// </summary>
    /// <param name="createTodoDto">The todo item data to create</param>
    /// <returns>The newly created todo item</returns>
    /// <response code="201">Returns the newly created todo item</response>
    /// <response code="400">If the todo item data is invalid</response>
    [HttpPost]
    [ProducesResponseType(typeof(Todo), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Todo>> CreateTodo([FromBody] CreateTodoDto createTodoDto)
    {
        _logger.LogInformation("Creating new todo item with title: {Title}", createTodoDto.Title);

        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var todo = await _todoService.CreateTodoAsync(createTodoDto);
        _logger.LogInformation("Created todo item with ID: {Id}", todo.Id);

        return CreatedAtAction(nameof(GetTodo), new { id = todo.Id }, todo);
    }

    /// <summary>
    /// Updates an existing todo item.
    /// </summary>
    /// <param name="id">The ID of the todo item to update</param>
    /// <param name="updateTodoDto">The updated todo item data</param>
    /// <returns>The updated todo item</returns>
    /// <response code="200">Returns the updated todo item</response>
    /// <response code="400">If the todo item data is invalid</response>
    /// <response code="404">If the todo item is not found</response>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(Todo), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Todo>> UpdateTodo(int id, [FromBody] UpdateTodoDto updateTodoDto)
    {
        _logger.LogInformation("Updating todo item with ID: {Id}", id);

        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var updatedTodo = await _todoService.UpdateTodoAsync(id, updateTodoDto);
        if (updatedTodo == null)
        {
            _logger.LogWarning("Todo item with ID: {Id} not found for update", id);
            return NotFound($"Todo item with ID {id} not found");
        }

        _logger.LogInformation("Updated todo item with ID: {Id}", id);
        return Ok(updatedTodo);
    }

    /// <summary>
    /// Deletes a todo item by its ID.
    /// </summary>
    /// <param name="id">The ID of the todo item to delete</param>
    /// <returns>No content if successful</returns>
    /// <response code="204">If the todo item was successfully deleted</response>
    /// <response code="404">If the todo item is not found</response>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteTodo(int id)
    {
        _logger.LogInformation("Deleting todo item with ID: {Id}", id);

        var deleted = await _todoService.DeleteTodoAsync(id);
        if (!deleted)
        {
            _logger.LogWarning("Todo item with ID: {Id} not found for deletion", id);
            return NotFound($"Todo item with ID {id} not found");
        }

        _logger.LogInformation("Deleted todo item with ID: {Id}", id);
        return NoContent();
    }

    /// <summary>
    /// Marks a todo item as completed.
    /// </summary>
    /// <param name="id">The ID of the todo item to mark as completed</param>
    /// <returns>The updated todo item</returns>
    /// <response code="200">Returns the updated todo item</response>
    /// <response code="404">If the todo item is not found</response>
    [HttpPatch("{id}/complete")]
    [ProducesResponseType(typeof(Todo), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Todo>> CompleteTodo(int id)
    {
        _logger.LogInformation("Marking todo item with ID: {Id} as completed", id);

        var updateDto = new UpdateTodoDto { IsCompleted = true };
        var updatedTodo = await _todoService.UpdateTodoAsync(id, updateDto);

        if (updatedTodo == null)
        {
            _logger.LogWarning("Todo item with ID: {Id} not found for completion", id);
            return NotFound($"Todo item with ID {id} not found");
        }

        _logger.LogInformation("Marked todo item with ID: {Id} as completed", id);
        return Ok(updatedTodo);
    }
}