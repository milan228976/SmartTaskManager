using Microsoft.Extensions.DependencyInjection;
using Serilog;
using SmartTaskManager.src.SmartTaskManager.Application.DTO;
using SmartTaskManager.src.SmartTaskManager.Application.Interfaces;
using SmartTaskManager.src.SmartTaskManager.CLI.DI;
using DomainTaskPriority = SmartTaskManager.src.SmartTaskManager.Domain.Enums.TaskPriority;
using DomainTaskStatus = SmartTaskManager.src.SmartTaskManager.Domain.Enums.TaskStatus;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .WriteTo.File("logs/smarttaskmanager-.log", rollingInterval: RollingInterval.Day, retainedFileCountLimit: 7)
    .CreateLogger();

try
{
    var services = new ServiceCollection();
    services.AddApplicationServices();
    services.AddInfrastructureServices();

    using var provider = services.BuildServiceProvider();
    var taskService = provider.GetRequiredService<ITaskService>();

    Log.Information("Smart Task Manager started");
    Console.WriteLine("Smart Task Manager");

    while (true)
    {
        Console.WriteLine();
        Console.WriteLine("1. List tasks");
        Console.WriteLine("2. Create task");
        Console.WriteLine("3. Update task");
        Console.WriteLine("4. Delete task");
        Console.WriteLine("5. Exit");
        Console.Write("Select action: ");

        var choice = Console.ReadLine()?.Trim();

        switch (choice)
        {
            case "1":
                await ExecuteWithHandlingAsync("list tasks", () => ListTasksAsync(taskService));
                break;
            case "2":
                await ExecuteWithHandlingAsync("create task", () => CreateTaskAsync(taskService));
                break;
            case "3":
                await ExecuteWithHandlingAsync("update task", () => UpdateTaskAsync(taskService));
                break;
            case "4":
                await ExecuteWithHandlingAsync("delete task", () => DeleteTaskAsync(taskService));
                break;
            case "5":
                Log.Information("Smart Task Manager stopped by user");
                return;
            default:
                Console.WriteLine("Unknown action.");
                break;
        }
    }
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
    Console.WriteLine("Fatal error. See logs for details.");
}
finally
{
    Log.CloseAndFlush();
}

static async Task ExecuteWithHandlingAsync(string operationName, Func<Task> action)
{
    try
    {
        await action();
        Log.Information("Operation completed: {Operation}", operationName);
    }
    catch (Exception ex)
    {
        Log.Error(ex, "Operation failed: {Operation}", operationName);
        Console.WriteLine("Operation failed. See logs for details.");
    }
}

static async Task ListTasksAsync(ITaskService taskService)
{
    var tasks = await taskService.GetAllTasksAsync();

    if (tasks.Count == 0)
    {
        Console.WriteLine("No tasks found.");
        return;
    }

    foreach (var task in tasks.OrderBy(t => t.CreatedAt))
    {
        Console.WriteLine($"{task.Id} | {task.Title} | {task.Status} | {task.Priority} | Due: {(task.DueDate?.ToString("u") ?? "n/a")}");
    }
}

static async Task CreateTaskAsync(ITaskService taskService)
{
    var title = ReadRequired("Title: ");
    Console.Write("Description: ");
    var description = Console.ReadLine()?.Trim() ?? string.Empty;
    var priority = ReadEnum<DomainTaskPriority>("Priority (Low/Medium/High): ");
    var status = ReadEnum<DomainTaskStatus>("Status (Pending/InProgress/Completed): ");
    var dueDate = ReadOptionalDate("Due date (yyyy-MM-dd or empty): ");

    var dto = new TaskDto
    {
        Title = title,
        Description = description,
        Priority = priority,
        Status = status,
        DueDate = dueDate
    };

    await taskService.CreateTaskAsync(dto);
    Console.WriteLine("Task created.");
}

static async Task UpdateTaskAsync(ITaskService taskService)
{
    var id = ReadGuid("Task id: ");
    var existing = await taskService.GetTaskByIdAsync(id);

    if (existing is null)
    {
        Console.WriteLine("Task not found.");
        return;
    }

    Console.Write($"Title ({existing.Title}): ");
    var title = Console.ReadLine();
    Console.Write($"Description ({existing.Description}): ");
    var description = Console.ReadLine();
    var priority = ReadEnum<DomainTaskPriority>($"Priority ({existing.Priority}) [Low/Medium/High]: ", existing.Priority);
    var status = ReadEnum<DomainTaskStatus>($"Status ({existing.Status}) [Pending/InProgress/Completed]: ", existing.Status);
    var dueDate = ReadOptionalDate($"Due date ({existing.DueDate:yyyy-MM-dd}) (empty keeps current, '-' clears): ", existing.DueDate);

    existing.Title = string.IsNullOrWhiteSpace(title) ? existing.Title : title.Trim();
    existing.Description = string.IsNullOrWhiteSpace(description) ? existing.Description : description.Trim();
    existing.Priority = priority;
    existing.Status = status;
    existing.DueDate = dueDate;

    await taskService.UpdateTaskAsync(existing);
    Console.WriteLine("Task updated.");
}

static async Task DeleteTaskAsync(ITaskService taskService)
{
    var id = ReadGuid("Task id: ");
    await taskService.DeleteTaskAsync(id);
    Console.WriteLine("Task deleted (if it existed).");
}

static string ReadRequired(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        var value = Console.ReadLine()?.Trim();

        if (!string.IsNullOrWhiteSpace(value))
        {
            return value;
        }

        Console.WriteLine("Value is required.");
    }
}

static Guid ReadGuid(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        if (Guid.TryParse(Console.ReadLine(), out var id))
        {
            return id;
        }

        Console.WriteLine("Invalid GUID.");
    }
}

static TEnum ReadEnum<TEnum>(string prompt, TEnum? fallback = null) where TEnum : struct, Enum
{
    while (true)
    {
        Console.Write(prompt);
        var input = Console.ReadLine()?.Trim();

        if (string.IsNullOrWhiteSpace(input) && fallback.HasValue)
        {
            return fallback.Value;
        }

        if (Enum.TryParse<TEnum>(input, true, out var result))
        {
            return result;
        }

        Console.WriteLine("Invalid value.");
    }
}

static DateTime? ReadOptionalDate(string prompt, DateTime? fallback = null)
{
    while (true)
    {
        Console.Write(prompt);
        var input = Console.ReadLine()?.Trim();

        if (string.IsNullOrWhiteSpace(input))
        {
            return fallback;
        }

        if (input == "-")
        {
            return null;
        }

        if (DateTime.TryParse(input, out var value))
        {
            return value;
        }

        Console.WriteLine("Invalid date.");
    }
}
