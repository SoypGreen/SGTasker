namespace SGTasker.API.Shared.Data;

public class Workspace
{
    public Guid Id { get; set; } 
    public string Name { get; set; } = string.Empty;
    public List<Board> Boards { get; set; } = new();
}

public class Board
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public Guid WorkspaceId { get; set; }
    public Workspace? Workspace { get; set; }
    public List<Column> Columns { get; set; } = new();
}

public class Column
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int Order { get; set; }
    public Guid BoardId { get; set; }
    public Board? Board { get; set; }
    public List<Task> Tasks { get; set; } = new();
}

public class Task
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int Order { get; set; }
    public Guid ColumnId { get; set; }
    public Column? Column { get; set; }
}