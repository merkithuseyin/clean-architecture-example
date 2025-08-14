using Application.Interfaces;
using Domain.Entities;

namespace Application.UseCases.CreateTodoItem;

public class CreateTodoItemCommandHandler
{
    private readonly ITodoRepository _repository;

    public CreateTodoItemCommandHandler(ITodoRepository repository)
    {
        _repository = repository;
    }

    public async Task<Guid> HandleAsync(CreateTodoItemCommand command, CancellationToken cancellationToken)
    {
        var todo = new TodoItem
        {
            Id = Guid.NewGuid(),
            Text = command.Text
        };

        await _repository.AddAsync(todo, cancellationToken);
        return todo.Id;
    }
}