namespace TodoAPI.Models;

public class TodoItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsCompleted { get; set; }
    public string Priority { get; set; } = "medium"; // low | medium | high
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public record CreateTodoRequest(string Title, string? Description = null, string? Priority = "medium");

public record UpdateTodoRequest(string? Title, string? Description, bool? IsCompleted, string? Priority);
