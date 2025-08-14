using Application.Interfaces;
using Domain.Entities;

namespace Infrastructure.Repositories;

public class TodoRepository : ITodoRepository
{
    private readonly List<TodoItem> _items = [];

    public Task AddAsync(TodoItem todo, CancellationToken cancellation)
    {
        _items.Add(todo);
        return Task.CompletedTask;
    }
}