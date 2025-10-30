using Microsoft.EntityFrameworkCore;
using TaskManagementApi.Features.Tasks;
using TaskManagementApi.Features.Tasks.Models;
using TaskManagementApi.Shared.Database;
using TaskManagementApi.Shared.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure Entity Framework with In-Memory Database
builder.Services.AddDbContext<TaskManagementContext>(options => options.UseInMemoryDatabase("TaskManagementDb"));

// Application services
builder.Services.AddScoped<ITaskRepository, TaskRepository>();
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddScoped<TaskProvider>();

// TODO: Add any additional services needed

// Configure CORS if needed
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.

// Add global exception handling middleware
app.UseMiddleware<GlobalExceptionHandlerMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Task Management API v1");
    });

    // Seed some sample data in development
    using (var scope = app.Services.CreateScope())
    {
        var context = scope.ServiceProvider.GetRequiredService<TaskManagementContext>();
        if (!context.Tasks.Any())
        {
            var now = DateTime.UtcNow;

            context.Tasks.AddRange(
                new TaskItem
                {
                    Id = Guid.NewGuid(),
                    Title = "Refine onboarding flow",
                    Description = "Audit the onboarding experience and capture top three fixes.",
                    Priority = TaskPriority.High,
                    Status = TaskItemStatus.InProgress,
                    DueDate = now.AddDays(7),
                    CreatedAt = now.AddDays(-2),
                    UpdatedAt = now.AddDays(-1),
                    Tags = new List<string> { "product", "ux" }
                },
                new TaskItem
                {
                    Id = Guid.NewGuid(),
                    Title = "Document API guidelines",
                    Description = "Draft the initial version of our HTTP API style guide.",
                    Priority = TaskPriority.Medium,
                    Status = TaskItemStatus.Pending,
                    DueDate = now.AddDays(14),
                    CreatedAt = now.AddDays(-3),
                    UpdatedAt = now.AddDays(-3),
                    Tags = new List<string> { "docs" }
                }
            );

            await context.SaveChangesAsync();
        }
    }
}

app.UseHttpsRedirection();

app.UseCors();

// TODO: Add authentication middleware when implementing authentication
// app.UseAuthentication();
app.UseAuthorization();

// TODO: Add rate limiting middleware when implementing rate limiting
// app.UseRateLimiter();

app.MapControllers();

app.Run();

public partial class Program { }
