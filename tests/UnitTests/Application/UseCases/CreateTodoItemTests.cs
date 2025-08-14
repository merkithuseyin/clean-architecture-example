using Application.Interfaces;
using Application.UseCases.CreateTodoItem;
using Domain.Entities;
using NSubstitute;

namespace UnitTests.Application.UseCases;

[TestFixture]
public class CreateTodoItemTests
{
    [SetUp]
    public void Setup()
    {
        _mockTodoRepository = Substitute.For<ITodoRepository>();
    }

    [TearDown]
    public void TearDown()
    {
        _mockTodoRepository.ClearReceivedCalls();
    }

    private ITodoRepository _mockTodoRepository;

    [Test]
    public async Task HandleAsync_AddsTodoWithText_AndReturnsGeneratedId()
    {
        // Arrange
        _mockTodoRepository
            .AddAsync(Arg.Any<TodoItem>(), Arg.Any<CancellationToken>())
            .Returns(Task.CompletedTask);

        var handler = new CreateTodoItemCommandHandler(_mockTodoRepository);
        var command = new CreateTodoItemCommand(string.Empty);

        // Act
        var id = await handler.HandleAsync(command, CancellationToken.None);

        // Assert
        Assert.That(id, Is.Not.EqualTo(Guid.Empty));

        await _mockTodoRepository
            .Received(1)
            .AddAsync(Arg.Any<TodoItem>(), Arg.Any<CancellationToken>());
    }
}