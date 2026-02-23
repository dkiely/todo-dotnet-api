using TodoApi.Models;

namespace TodoApi.Services;

public interface ITodoService
{
    IEnumerable<TodoItem> GetAll();
    TodoItem? GetById(int id);
    TodoItem Create(CreateTodoRequest request);
    TodoItem? Update(int id, UpdateTodoRequest request);
    bool Delete(int id);
}

// Thread-safe, in-memory implementation — swap this out for a real DB (EF Core, etc.) later
public class TodoService : ITodoService
{
    private readonly List<TodoItem> _todos = [];
    private int _nextId = 1;
    private readonly object _lock = new();

    public IEnumerable<TodoItem> GetAll()
    {
        lock (_lock) return _todos.ToList();
    }

    public TodoItem? GetById(int id)
    {
        lock (_lock) return _todos.FirstOrDefault(t => t.Id == id);
    }

    public TodoItem Create(CreateTodoRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
            throw new ArgumentException("Title is required.", nameof(request));

        var item = new TodoItem
        {
            Id          = _nextId++,
            Title       = request.Title.Trim(),
            Description = request.Description?.Trim(),
        };

        lock (_lock) _todos.Add(item);
        return item;
    }

    public TodoItem? Update(int id, UpdateTodoRequest request)
    {
        lock (_lock)
        {
            var item = _todos.FirstOrDefault(t => t.Id == id);
            if (item is null) return null;

            if (request.Title is not null)
                item.Title = request.Title.Trim();

            if (request.Description is not null)
                item.Description = request.Description.Trim();

            if (request.IsCompleted is not null)
            {
                item.IsCompleted  = request.IsCompleted.Value;
                item.CompletedAt  = request.IsCompleted.Value ? DateTime.UtcNow : null;
            }

            return item;
        }
    }

    public bool Delete(int id)
    {
        lock (_lock)
        {
            var item = _todos.FirstOrDefault(t => t.Id == id);
            if (item is null) return false;
            _todos.Remove(item);
            return true;
        }
    }
}
