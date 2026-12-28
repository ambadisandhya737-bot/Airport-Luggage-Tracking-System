using TodoAPI.Models;

namespace TodoAPI.Services;

public class TodoStore
{
    private readonly object _lock = new();
    private readonly List<TodoItem> _items;
    private int _nextId;

    public TodoStore()
    {
        _items =
        [
            new TodoItem
            {
                Id = 1,
                Title = "Explore the TODO app",
                Description = "Try adding, editing, completing, and filtering tasks.",
                Priority = "low",
                IsCompleted = true,
                CreatedAt = DateTime.UtcNow.AddHours(-3)
            },
            new TodoItem
            {
                Id = 2,
                Title = "Customize your backend API",
                Description = "Add persistence (like SQLite or EF Core) when you are ready.",
                Priority = "medium",
                IsCompleted = false,
                CreatedAt = DateTime.UtcNow.AddHours(-1)
            },
            new TodoItem
            {
                Id = 3,
                Title = "Build your next feature",
                Description = "Add due dates, categories, or user authentication.",
                Priority = "high",
                IsCompleted = false,
                CreatedAt = DateTime.UtcNow
            }
        ];
        _nextId = 4;
    }

    public List<TodoItem> GetAll(string? status = null)
    {
        lock (_lock)
        {
            IEnumerable<TodoItem> query = _items;

            if (string.Equals(status, "active", StringComparison.OrdinalIgnoreCase))
                query = query.Where(t => !t.IsCompleted);
            else if (string.Equals(status, "completed", StringComparison.OrdinalIgnoreCase))
                query = query.Where(t => t.IsCompleted);

            return query
                .OrderByDescending(t => t.CreatedAt)
                .Select(Clone)
                .ToList();
        }
    }

    public TodoItem? GetById(int id)
    {
        lock (_lock)
        {
            var item = _items.FirstOrDefault(t => t.Id == id);
            return item is null ? null : Clone(item);
        }
    }

    public TodoItem Create(CreateTodoRequest request)
    {
        lock (_lock)
        {
            var item = new TodoItem
            {
                Id = _nextId++,
                Title = request.Title.Trim(),
                Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
                Priority = NormalizePriority(request.Priority),
                IsCompleted = false,
                CreatedAt = DateTime.UtcNow
            };
            _items.Add(item);
            return Clone(item);
        }
    }

    public TodoItem? Update(int id, UpdateTodoRequest request)
    {
        lock (_lock)
        {
            var item = _items.FirstOrDefault(t => t.Id == id);
            if (item is null) return null;

            if (request.Title is not null)
                item.Title = request.Title.Trim();

            if (request.Description is not null)
                item.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();

            if (request.IsCompleted.HasValue)
                item.IsCompleted = request.IsCompleted.Value;

            if (request.Priority is not null)
                item.Priority = NormalizePriority(request.Priority);

            return Clone(item);
        }
    }

    public TodoItem? Toggle(int id)
    {
        lock (_lock)
        {
            var item = _items.FirstOrDefault(t => t.Id == id);
            if (item is null) return null;

            item.IsCompleted = !item.IsCompleted;
            return Clone(item);
        }
    }

    public bool Delete(int id)
    {
        lock (_lock)
        {
            var item = _items.FirstOrDefault(t => t.Id == id);
            if (item is null) return false;
            return _items.Remove(item);
        }
    }

    public int ClearCompleted()
    {
        lock (_lock)
        {
            return _items.RemoveAll(t => t.IsCompleted);
        }
    }

    private static string NormalizePriority(string? priority) =>
        priority?.Trim().ToLowerInvariant() switch
        {
            "low" => "low",
            "high" => "high",
            _ => "medium"
        };

    private static TodoItem Clone(TodoItem item) => new()
    {
        Id = item.Id,
        Title = item.Title,
        Description = item.Description,
        IsCompleted = item.IsCompleted,
        Priority = item.Priority,
        CreatedAt = item.CreatedAt
    };
}
