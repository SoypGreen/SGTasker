using Microsoft.EntityFrameworkCore;
using SGTasker.API.Shared.Data;

namespace SGTasker.API.Features.Boards.GetBoard;

public record TaskDto(
    Guid Id,
    string Title,
    string? Description,
    int Order);

public record ColumnDto(
    Guid Id,
    string Title,
    int Order,
    List<TaskDto> Tasks);

public record BoardDto(
    Guid Id,
    string Title,
    Guid WorkspaceId,
    List<ColumnDto> Columns);

public static class GetBoardEndpoint
{
    public static void MapGetBoard(this IEndpointRouteBuilder app)
    {
        app.MapGet(
            "api/boards/{id:guid}",
            async (
                Guid id,
                AppDbContext db,
                CancellationToken ct) =>
            {
                var board = await db.Boards
                    .AsNoTracking()
                    .Where(b => b.Id == id)
                    .Select(b => new BoardDto(
                        b.Id,
                        b.Title,
                        b.WorkspaceId,
                        b.Columns
                            .OrderBy(c => c.Order)
                            .Select(c => new ColumnDto(
                                c.Id,
                                c.Title,
                                c.Order,
                                c.Tasks
                                    .OrderBy(t => t.Order)
                                    .Select(t => new TaskDto(
                                        t.Id,
                                        t.Title,
                                        t.Description,
                                        t.Order)).ToList()
                            )).ToList()
                    )).FirstOrDefaultAsync(ct);

                return board is null
                    ? Results.NotFound()
                    : Results.Ok(board);
            });
    }
}
