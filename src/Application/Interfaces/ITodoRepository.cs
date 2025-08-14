using Domain.Entities;

namespace Application.Interfaces;

public interface ITodoRepository
{
    Task AddAsync(TodoItem todo, CancellationToken cancellation);
}