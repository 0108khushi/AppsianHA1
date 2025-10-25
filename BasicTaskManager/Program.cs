using BasicTaskManager.Models;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp",
        policy => policy.WithOrigins("http://localhost:3000")
                         .AllowAnyHeader()
                         .AllowAnyMethod()
                         .WithExposedHeaders("Content-Type"));
});

var app = builder.Build();

app.UseCors("AllowReactApp");

var tasks = new List<TaskItem>();

app.MapGet("/api/tasks", () => 
{
    return Results.Ok(tasks);
});

app.MapPost("/api/tasks", ([FromBody] CreateTaskDto dto) =>
{
    if (string.IsNullOrWhiteSpace(dto.Description))
    {
        return Results.BadRequest(new { message = "Description is required." });
    }

    var task = new TaskItem
    {
        Id = Guid.NewGuid(),
        Description = dto.Description,
        IsCompleted = false
    };
    
    tasks.Add(task);
    return Results.Created($"/api/tasks/{task.Id}", task);
});

app.MapPut("/api/tasks/{id}", (Guid id, [FromBody] UpdateTaskDto dto) =>
{
    var task = tasks.FirstOrDefault(t => t.Id == id);
    if (task == null)
    {
        return Results.NotFound(new { message = "Task not found." });
    }

    task.IsCompleted = dto.IsCompleted;
    return Results.Ok(task);
});

app.MapDelete("/api/tasks/{id}", (Guid id) =>
{
    var task = tasks.FirstOrDefault(t => t.Id == id);
    if (task == null)
    {
        return Results.NotFound(new { message = "Task not found." });
    }

    tasks.Remove(task);
    return Results.NoContent();
});

app.Run();

public record CreateTaskDto(string Description);

public record UpdateTaskDto(bool IsCompleted);