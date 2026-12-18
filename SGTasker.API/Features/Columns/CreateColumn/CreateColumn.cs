using Microsoft.EntityFrameworkCore;
using Npgsql;
using SGTasker.API.Shared.Data;

namespace SGTasker.API.Features.Columns.CreateColumn;

public record CreateColumnRequest(
    string Title,
    Guid BoardId);

public record CreateColumnResponse(
    Guid Id,
    string Title,
    int Order,
    Guid BoardId);

public static class CreateColumnEndpoint
{
    private static readonly string _link = "api/columns";

    public static void MapCreateColumn(this IEndpointRouteBuilder app)
    {
        app.MapPost(
            _link,
            async (
                CreateColumnRequest request,
                AppDbContext db,
                CancellationToken ct) =>
            {
                if (string.IsNullOrWhiteSpace(request.Title))
                    return Results.BadRequest("Column title is required");

                var boardExists = await db.Boards.AnyAsync(
                    b => b.Id == request.BoardId, ct);

                if (!boardExists)
                    return Results.BadRequest("Board is not found");

                var maxOrder = await db.Columns
                    .Where(c => c.BoardId == request.BoardId)
                    .Select(c => (int?)c.Order)
                    .MaxAsync(ct) ?? -1;

                var column = new Column
                {
                    Id = Guid.CreateVersion7(),
                    Title = request.Title,
                    Order = maxOrder + 1,
                    BoardId = request.BoardId
                };

                db.Columns.Add(column);

                await db.SaveChangesAsync(ct);

                var response = new CreateColumnResponse(
                    column.Id,
                    column.Title,
                    column.Order,
                    column.BoardId);

                return Results.Created($"{_link}/{column.Id}", response);
            });
    }
}