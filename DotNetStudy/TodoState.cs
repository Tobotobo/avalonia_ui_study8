using System.Collections.Immutable;

namespace DotNetStudy;

public class TodoState
{
    public ImmutableArray<Todo> Todos { get; private set; } = [
        new(1, "あいうえお", false),
        new(2, "かきくけこ", false),
    ];

    public Todo InputTodo { get; private set; } = new(0, "", false);

    public void AddTodo()
    {
        var newId = Todos.Max(x => x.Id) + 1;
        var newTodo = InputTodo with { Id = newId };
        Todos = Todos.Add(newTodo);
    }

    public void UpdateInputTodo(Todo todo)
    {
        InputTodo = todo;
    }
}