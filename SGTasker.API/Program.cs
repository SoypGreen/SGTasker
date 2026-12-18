using Microsoft.EntityFrameworkCore;
using SGTasker.API.Features.Boards.CreateBoard;
using SGTasker.API.Features.Boards.GetBoard;
using SGTasker.API.Features.Columns.CreateColumn;
using SGTasker.API.Features.Tasks.CreateTask;
using SGTasker.API.Features.Workspaces.CreateWorkspace;
using SGTasker.API.Shared.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapCreateWorkspace();
app.MapCreateBoard();
app.MapGetBoard();
app.MapCreateColumn();
app.MapCreateTask();

app.MapGet("/api/health", () => "ok");

app.Run();
