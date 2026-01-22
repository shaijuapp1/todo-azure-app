namespace TodoApi.Models;

/// <summary>
/// Represents a Todo item with basic information and completion status.
/// </summary>
public class Todo
{
    /// <summary>
    /// Unique identifier for the todo item.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Title or name of the todo item (required).
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Optional detailed description of the todo item.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Indicates whether the todo item has been completed.
    /// </summary>
    public bool IsCompleted { get; set; } = false;

    /// <summary>
    /// The date and time when the todo item was created.
    /// </summary>
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// The date and time when the todo item was last updated.
    /// </summary>
    public DateTime? UpdatedDate { get; set; }
}