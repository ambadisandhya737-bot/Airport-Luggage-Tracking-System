using TodoAPI.Models;
using TodoAPI.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<TodoStore>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200", "http://127.0.0.1:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseCors("AllowAngular");

app.MapGet("/api/health", () => Results.Ok(new { status = "ok", timestamp = DateTime.UtcNow }));

var todos = app.MapGroup("/api/todos");

todos.MapGet("/", (TodoStore store, string? status) =>
    Results.Ok(store.GetAll(status)));

todos.MapGet("/{id:int}", (TodoStore store, int id) =>
{
    var item = store.GetById(id);
    return item is null ? Results.NotFound(new { message = "Todo item not found." }) : Results.Ok(item);
});

todos.MapPost("/", (TodoStore store, CreateTodoRequest request) =>
{
    if (string.IsNullOrWhiteSpace(request.Title))
        return Results.BadRequest(new { message = "Title is required." });

    var created = store.Create(request);
    return Results.Created($"/api/todos/{created.Id}", created);
});

todos.MapPut("/{id:int}", (TodoStore store, int id, UpdateTodoRequest request) =>
{
    if (request.Title is not null && string.IsNullOrWhiteSpace(request.Title))
        return Results.BadRequest(new { message = "Title cannot be empty." });

    var updated = store.Update(id, request);
    return updated is null ? Results.NotFound(new { message = "Todo item not found." }) : Results.Ok(updated);
});

todos.MapPatch("/{id:int}/toggle", (TodoStore store, int id) =>
{
    var toggled = store.Toggle(id);
    return toggled is null ? Results.NotFound(new { message = "Todo item not found." }) : Results.Ok(toggled);
});

todos.MapDelete("/{id:int}", (TodoStore store, int id) =>
    store.Delete(id) ? Results.NoContent() : Results.NotFound(new { message = "Todo item not found." }));

todos.MapDelete("/completed", (TodoStore store) =>
{
    var removed = store.ClearCompleted();
    return Results.Ok(new { removed });
});

app.Run();
