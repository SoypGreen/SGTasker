using Microsoft.EntityFrameworkCore;
using SGTasker.API.Shared.Data;

namespace SGTasker.API.Features.Tasks.CreateTask;

public record CreateTaskRequest(
    string Title,
    string? Description,
    Guid ColumnId);

public record CreateTaskResponse(
    Guid Id,
    string Title,
    string? Description,
    int Order,
    Guid ColumnId);

public static class CreateTaskEndpoint
{
    private static readonly string _link = "api/tasks";

    public static void MapCreateTask(this IEndpointRouteBuilder app)
    {
        app.MapPost(
            _link,
            async (
                CreateTaskRequest request,
                AppDbContext db,
                CancellationToken ct) =>
            {
                if (string.IsNullOrWhiteSpace(request.Title))
                    return Results.BadRequest("Task title is required");

                var columnExists = await db.Boards.AnyAsync(
                    b => b.Id == request.ColumnId, ct);

                if (!columnExists)
                    return Results.BadRequest("Column is not found");

                var maxOrder = await db.Tasks
                    .Where(c => c.ColumnId == request.ColumnId)
                    .Select(c => (int?)c.Order)
                    .MaxAsync(ct) ?? -1;

                var task = new Shared.Data.Task
                {
                    Id = Guid.CreateVersion7(),
                    Title = request.Title,
                    Description = request.Description ?? "",
                    Order = maxOrder + 1,
                    ColumnId = request.ColumnId
                };

                db.Tasks.Add(task);

                await db.SaveChangesAsync(ct);

                var response = new CreateTaskResponse(
                    task.Id,
                    task.Title,
                    task.Description,
                    task.Order,
                    task.ColumnId);

                return Results.Created($"{_link}/{task.Id}", response);
            });
    }
}