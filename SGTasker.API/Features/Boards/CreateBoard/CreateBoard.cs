using Microsoft.EntityFrameworkCore;
using Npgsql;
using SGTasker.API.Shared.Data;

namespace SGTasker.API.Features.Boards.CreateBoard;

public record CreateBoardRequest(
    string Title,
    Guid WorkspaceId);

public record CreateBoardResponse(
    Guid Id,
    string Title,
    Guid WorkspaceId);

public static class CreateBoardEndpoint
{
    private static readonly string _link = "api/boards";

    public static void MapCreateBoard(this IEndpointRouteBuilder app)
    {
        app.MapPost(
            "api/boards",
            async (
                CreateBoardRequest request,
                AppDbContext db,
                CancellationToken ct) =>
            {
                if (string.IsNullOrWhiteSpace(request.Title))
                    return Results.BadRequest("Board title is required");

                var workspaceExists = await db.Workspaces.AnyAsync(
                    w => w.Id == request.WorkspaceId, ct);

                if (!workspaceExists)
                    return Results.BadRequest("Workspace not found");

                var board = new Board
                {
                    Id = Guid.CreateVersion7(),
                    Title = request.Title.Trim(),
                    WorkspaceId = request.WorkspaceId
                };

                db.Boards.Add(board);

                try
                {
                    await db.SaveChangesAsync(ct);
                }
                catch (DbUpdateException ex) when (
                    ex.InnerException is PostgresException { SqlState: "23505" })
                {
                    return Results.Conflict("A board with this title already exists in the workspace");
                }
                catch
                {
                    return Results.Conflict("Unknown error");
                }

                var response = new CreateBoardResponse(
                    board.Id,
                    board.Title,
                    board.WorkspaceId);

                return Results.Created($"{_link}/{board.Id}", response);
            });
    }
}