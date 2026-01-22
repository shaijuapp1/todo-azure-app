using System.ComponentModel.DataAnnotations;

namespace TodoApi.Models;

/// <summary>
/// Data Transfer Object for creating a new Todo item.
/// </summary>
public class CreateTodoDto
{
    /// <summary>
    /// Title or name of the todo item (required).
    /// </summary>
    [Required(ErrorMessage = "Title is required")]
    [StringLength(200, MinimumLength = 1, ErrorMessage = "Title must be between 1 and 200 characters")]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Optional detailed description of the todo item.
    /// </summary>
    [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters")]
    public string? Description { get; set; }
}

/// <summary>
/// Data Transfer Object for updating an existing Todo item.
/// </summary>
public class UpdateTodoDto
{
    /// <summary>
    /// Title or name of the todo item.
    /// </summary>
    [StringLength(200, MinimumLength = 1, ErrorMessage = "Title must be between 1 and 200 characters")]
    public string? Title { get; set; }

    /// <summary>
    /// Optional detailed description of the todo item.
    /// </summary>
    [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters")]
    public string? Description { get; set; }

    /// <summary>
    /// Indicates whether the todo item has been completed.
    /// </summary>
    public bool? IsCompleted { get; set; }
}