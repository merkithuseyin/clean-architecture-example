using Application.UseCases.CreateTodoItem;
using Microsoft.AspNetCore.Mvc;
using Presentation.DTOs.CreateTodoItem;

namespace Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TodoController : ControllerBase
{
    private readonly CreateTodoItemCommandHandler _createTodoItemCommandHandler;

    public TodoController(CreateTodoItemCommandHandler createTodoItemCommandHandler)
    {
        _createTodoItemCommandHandler = createTodoItemCommandHandler;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTodoItemRequest request, CancellationToken cancellationToken)
    {
        var command = new CreateTodoItemCommand(request.Text);
        var id = await _createTodoItemCommandHandler.HandleAsync(command, cancellationToken);
        return CreatedAtAction(nameof(Create), new { id }, new { id });
    }
}