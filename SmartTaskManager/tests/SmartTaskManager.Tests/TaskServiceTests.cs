using SmartTaskManager.src.SmartTaskManager.Application.DTO;
using SmartTaskManager.src.SmartTaskManager.Application.Services;
using SmartTaskManager.src.SmartTaskManager.Domain.Entities;
using SmartTaskManager.src.SmartTaskManager.Domain.Interfaces;
using DomainTaskPriority = SmartTaskManager.src.SmartTaskManager.Domain.Enums.TaskPriority;
using DomainTaskStatus = SmartTaskManager.src.SmartTaskManager.Domain.Enums.TaskStatus;
using Xunit;

namespace SmartTaskManager.Tests;

public class TaskServiceTests
{
    [Fact]
    public async Task CreateTaskAsync_GeneratesIdAndCreatedAt_WhenNotProvided()
    {
        var repository = new InMemoryTaskRepository();
        var service = new TaskService(repository);

        await service.CreateTaskAsync(new TaskDto
        {
            Title = "Task 1",
            Description = "Desc",
            Priority = DomainTaskPriority.Medium,
            Status = DomainTaskStatus.Pending
        });

        var created = repository.Items.Single();
        Assert.NotEqual(Guid.Empty, created.Id);
        Assert.NotEqual(default, created.CreatedAt);
    }

    [Fact]
    public async Task GetTaskByIdAsync_ReturnsNull_WhenTaskDoesNotExist()
    {
        var service = new TaskService(new InMemoryTaskRepository());

        var result = await service.GetTaskByIdAsync(Guid.NewGuid());

        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateTaskAsync_Throws_WhenIdIsEmpty()
    {
        var service = new TaskService(new InMemoryTaskRepository());

        await Assert.ThrowsAsync<ArgumentException>(() => service.UpdateTaskAsync(new TaskDto
        {
            Id = Guid.Empty,
            Title = "Invalid",
            Description = "Invalid",
            Priority = DomainTaskPriority.Low,
            Status = DomainTaskStatus.Pending
        }));
    }

    [Fact]
    public async Task UpdateTaskAsync_KeepsCreatedAt_WhenIncomingCreatedAtIsDefault()
    {
        var repository = new InMemoryTaskRepository();
        var existing = new TaskItem
        {
            Id = Guid.NewGuid(),
            Title = "Before",
            Description = "Before",
            Priority = DomainTaskPriority.Low,
            Status = DomainTaskStatus.Pending,
            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
        };

        repository.Items.Add(existing);

        var service = new TaskService(repository);

        await service.UpdateTaskAsync(new TaskDto
        {
            Id = existing.Id,
            Title = "After",
            Description = "After",
            Priority = DomainTaskPriority.High,
            Status = DomainTaskStatus.InProgress,
            CreatedAt = default
        });

        var updated = repository.Items.Single(x => x.Id == existing.Id);
        Assert.Equal(existing.CreatedAt, updated.CreatedAt);
        Assert.Equal("After", updated.Title);
        Assert.Equal(DomainTaskStatus.InProgress, updated.Status);
    }

    [Fact]
    public async Task DeleteTaskAsync_RemovesTask()
    {
        var repository = new InMemoryTaskRepository();
        var task = new TaskItem
        {
            Id = Guid.NewGuid(),
            Title = "Delete me",
            Description = "Delete me",
            Priority = DomainTaskPriority.Medium,
            Status = DomainTaskStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        repository.Items.Add(task);
        var service = new TaskService(repository);

        await service.DeleteTaskAsync(task.Id);

        Assert.Empty(repository.Items);
    }

    private sealed class InMemoryTaskRepository : ITaskRepository
    {
        public List<TaskItem> Items { get; } = new();

        public Task<List<TaskItem>> GetAllAsync()
        {
            return Task.FromResult(Items.ToList());
        }

        public Task<TaskItem?> GetByIdAsync(Guid id)
        {
            return Task.FromResult(Items.FirstOrDefault(x => x.Id == id));
        }

        public Task AddAsync(TaskItem task)
        {
            Items.Add(task);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(TaskItem task)
        {
            var index = Items.FindIndex(x => x.Id == task.Id);
            if (index >= 0)
            {
                Items[index] = task;
            }

            return Task.CompletedTask;
        }

        public Task DeleteAsync(Guid id)
        {
            var existing = Items.FirstOrDefault(x => x.Id == id);
            if (existing is not null)
            {
                Items.Remove(existing);
            }

            return Task.CompletedTask;
        }
    }
}
