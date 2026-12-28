using AirportAPI.Models;
using AirportAPI.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<LuggageStore>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAirportAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4300", "http://127.0.0.1:4300")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseCors("AllowAirportAngular");

app.MapGet("/api/health", () => Results.Ok(new { status = "ok", timestamp = DateTime.UtcNow }));

app.MapGet("/api/luggage/meta", () => Results.Ok(new
{
    cities = LuggageRules.Cities,
    statuses = LuggageRules.Statuses
}));

var group = app.MapGroup("/api/luggage");

group.MapGet("/", (LuggageStore store, string? status, string? search) =>
    Results.Ok(store.GetAll(status, search)));

group.MapGet("/{id:int}", (LuggageStore store, int id) =>
{
    var item = store.GetById(id);
    return item is null ? Results.NotFound(new { message = "Luggage record not found." }) : Results.Ok(item);
});

group.MapPost("/", (LuggageStore store, LuggageItem input) =>
{
    var (ok, error, item) = store.Add(input);
    if (!ok) return Results.BadRequest(new { message = error });
    return Results.Created($"/api/luggage/{item!.LuggageId}", item);
});

group.MapPut("/{id:int}", (LuggageStore store, int id, LuggageItem input) =>
{
    var (ok, notFound, error, item) = store.Update(id, input);
    if (notFound) return Results.NotFound(new { message = error });
    if (!ok) return Results.BadRequest(new { message = error });
    return Results.Ok(item);
});

group.MapDelete("/{id:int}", (LuggageStore store, int id) =>
    store.Delete(id) ? Results.NoContent() : Results.NotFound(new { message = "Luggage record not found." }));

app.Run();
