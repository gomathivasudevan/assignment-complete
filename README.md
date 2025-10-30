# Task Management API - Starter Project

This is your starter project for the Task Management API challenge. The basic structure has been set up for you.

## Project Structure (Vertical Slice Architecture)

This project uses **feature-based organization** (screaming architecture) rather than organizing by technical type. Each feature is self-contained with its own vertical stack.

```
TaskManagementApi/
├── Features/
│   └── Tasks/                           # Task Management Feature
│       ├── TasksController.cs           # HTTP layer - Routes and status codes
│       ├── TaskProvider.cs              # Provider layer - DTO mapping and orchestration
│       ├── TaskService.cs               # Service layer - Business logic
│       ├── TaskRepository.cs            # Repository layer - Data access
│       ├── ITaskService.cs              # Service interface
│       ├── ITaskRepository.cs           # Repository interface
│       ├── Models/                      # Feature-specific models
│       │   ├── TaskItem.cs              # Domain entity
│       │   ├── TaskItemStatus.cs        # Status enum
│       │   └── TaskPriority.cs          # Priority enum
│       ├── DTOs/                        # Feature-specific DTOs
│       │   ├── CreateTaskDto.cs
│       │   ├── UpdateTaskDto.cs
│       │   ├── UpdateTaskStatusDto.cs
│       │   └── TaskResponseDto.cs
│       └── Validators/                  # Feature-specific validation
│           └── FutureDateAttribute.cs
├── Shared/                              # Cross-cutting concerns
│   ├── Database/
│   │   └── TaskManagementContext.cs     # EF Core context
│   ├── DTOs/
│   │   ├── PagedResponse.cs             # Shared pagination DTO
│   │   └── ErrorResponse.cs             # Shared error DTO
│   ├── Middleware/
│   │   └── GlobalExceptionHandlerMiddleware.cs
│   └── Utilities/
│       └── InputSanitization.cs
└── Program.cs                           # Application bootstrapping
```

**Why Vertical Slices?**
- **Feature Cohesion**: All Task-related code lives in `Features/Tasks/`
- **Easy Navigation**: Find everything about Tasks in one place
- **Clear Boundaries**: Prevents accidental coupling between features
- **Screaming Architecture**: The structure reveals it's a Task Management system
- **Scalable**: Adding new features (Users, Projects, etc.) follows the same pattern

**Adding New Features:**
When adding new features like Users or Projects, follow the same pattern:
```
Features/
├── Tasks/              # Already implemented
├── Users/              # New feature
│   ├── UsersController.cs
│   ├── UserService.cs
│   ├── Models/
│   └── DTOs/
└── Projects/           # Another new feature
    └── ...
```

## Getting Started

1. **Install dependencies:**
   ```bash
   dotnet restore
   ```

2. **Run the application:**
   ```bash
   dotnet run
   ```

3. **Test the API:**
   The API will be available at:
   - `https://localhost:5001` (HTTPS)
   - `http://localhost:5000` (HTTP)

   View the OpenAPI documentation at:
   - `https://localhost:5001/openapi/v1.json`

## Development Tools

### Format your code:
```bash
# Run dotnet format
dotnet format

# Run CSharpier
dotnet csharpier .
```

### Build the project:
```bash
dotnet build
```

### Run tests (when you create them):
```bash
dotnet test
```

## What's Already Set Up

- ✅ Basic project structure with .NET 9
- ✅ Entity Framework Core with In-Memory database
- ✅ Models and DTOs for tasks
- ✅ Controller/Provider/Service slice for listing tasks (`GET /api/tasks`)
- ✅ Input sanitization utility
- ✅ Sample development seed data
- ✅ CSharpier and EditorConfig for consistent formatting

## Your Tasks

1. **Build out the remaining task endpoints** in `Features/Tasks/TasksController.cs`, `TaskProvider.cs`, and `TaskService.cs` (get-by-id, create, update, delete, status patch).
2. **Complete the exception handling middleware** in `Shared/Middleware/GlobalExceptionHandlerMiddleware.cs`.
3. **Implement the custom validation attribute** in `Features/Tasks/Validators/FutureDateAttribute.cs`.
4. **Enhance the repository layer** in `Features/Tasks/TaskRepository.cs` so the new endpoints have full persistence support.
5. **Add unit and/or integration tests** in `TaskManagementApi.Tests` to validate your work.
6. **Optional bonuses**: rate limiting, authentication, richer filtering, etc.

## Reference Endpoint

The starter includes a single working slice—`GET /api/tasks`—implemented end-to-end through the controller → provider → service → repository flow. Use it as your guide when rounding out the other features.

- `Features/Tasks/TasksController.cs` keeps HTTP concerns (routing, status codes, logging) isolated.
- `Features/Tasks/TaskProvider.cs` handles DTO mapping and orchestration.
- `Features/Tasks/TaskService.cs` applies core business rules.
- `Features/Tasks/TaskRepository.cs` contains the EF Core data access.

All other task endpoints currently respond with `501 Not Implemented` to highlight the gaps you need to fill.

## Architecture Conversations

The repo is prepped to support deeper discussions about API architecture trade-offs:

- **Layered HTTP isolation:** Controllers depend on providers, which depend on services and repositories. This makes HTTP transport details swappable and keeps business rules testable without ASP.NET hosting.
- **Screaming Architecture:** Consider renaming folders/projects to reflect domain language (e.g., `Tasks`, `Assignments`, `Workflow`) so the project's intent "screams" its purpose instead of technical layers. The current layout can be evolved by grouping controllers, providers, and services by domain concept rather than technology.
- **Vertical slices:** For feature-centric development, you can bundle controller/provider/service/repository per feature (e.g., a `Tasks` slice) instead of the classic horizontal folders. This enables independent deployment or modularization while still following the provider/service abstraction showcased here.
- **HTTP vs. business logic separation:** The `TaskProvider` and `TaskService` demonstrate how to keep HTTP status codes, model binding, and logging in the controller/provider layers while services operate purely on domain models. This makes it easier to reuse the same business logic with queues, gRPC, or background jobs.
- **Providers as orchestration:** When multiple services or cross-cutting rules are involved, providers can coordinate them without overloading controllers. Think of them as an anti-corruption layer between transport and domain.

When discussing architecture with the team, you can point at these concrete examples and explore how to evolve toward screaming architecture or vertical slices as the domain grows.

## Testing the Reference Slice

Run the tests to observe the reference slice and identify the pending work:

```bash
dotnet test TaskManagementApi.Tests/TaskManagementApi.Tests.csproj
```

You'll see the `GetTasks` vertical slice exercised end-to-end. Additional tests are marked with `Skip` attributes—remove those once you implement the corresponding behaviour.

## Tips

- Use the `InputSanitization.SanitizeForLogging()` method when logging user input
- Implement proper HTTP status codes (200, 201, 204, 400, 404, etc.)
- Consider using the repository pattern for cleaner code separation
- Remember to handle edge cases and validation errors
- Use async/await throughout the application
- Follow the coding standards defined in `.editorconfig`

## Submission

See the main README.md file in the parent directory for submission guidelines.

Good luck!
