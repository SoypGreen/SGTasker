using SGTasker.API.Shared.Data;

namespace SGTasker.API.Features.Workspaces.CreateWorkspace;

public record CreateWorkspaceRequest(string Name);

public record CreateWorkspaceResponse(
    Guid Id,
    string Name);

public static class CreateWorkspaceEndpoint
{
    private static readonly string _link = "api/workspaces";

    public static void MapCreateWorkspace(this IEndpointRouteBuilder app)
    {
        app.MapPost(
            _link,
            async (
                CreateWorkspaceRequest request,
                AppDbContext db,
                CancellationToken ct) =>
            {
                if (string.IsNullOrWhiteSpace(request.Name))
                    return Results.BadRequest("Workspace name is required");

                var workspace = new Workspace
                {
                    Id = Guid.CreateVersion7(),
                    Name = request.Name.Trim()
                };

                db.Workspaces.Add(workspace);
                await db.SaveChangesAsync(ct);

                var response = new CreateWorkspaceResponse(
                    workspace.Id,
                    workspace.Name);

                return Results.Created($"{_link}/{workspace.Id}", response);
            });
    }
}