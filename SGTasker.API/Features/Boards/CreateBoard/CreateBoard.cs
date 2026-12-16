using Microsoft.EntityFrameworkCore;
using Npgsql;
using SGTasker.API.Shared.Data;

namespace SGTasker.API.Features.Boards.CreateBoard;

public record CreateBoardRequest(string Title, Guid WorkspaceId);
public record CreateBoardResponse(Guid Id, string Title, Guid WorkspaceId);

public static class CreateBoardEndpoint
{
    public static void MapCreateBoard(this IEndpointRouteBuilder app)
    {
        app.MapPost(
            "api/boards",
            async (
                CreateBoardRequest requset,
                AppDbContext db,
                CancellationToken ct) =>
            {
                if (string.IsNullOrWhiteSpace(requset.Title))
                    return Results.BadRequest("Board title is required");

                var workspaceExists = await db.Workspaces.AnyAsync(
                    w => w.Id == requset.WorkspaceId, ct);

                if (!workspaceExists)
                    return Results.BadRequest("Workspace not found");

                var board = new Board
                {
                    Id = Guid.CreateVersion7(),
                    Title = requset.Title.Trim(),
                    WorkspaceId = requset.WorkspaceId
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

                return Results.Created($"api/boards/{board.Id}", response);
            });
    }
}