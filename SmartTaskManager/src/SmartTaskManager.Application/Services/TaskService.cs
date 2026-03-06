using SmartTaskManager.src.SmartTaskManager.Application.DTO;
using SmartTaskManager.src.SmartTaskManager.Application.Interfaces;
using SmartTaskManager.src.SmartTaskManager.Domain.Entities;
using SmartTaskManager.src.SmartTaskManager.Domain.Interfaces;

namespace SmartTaskManager.src.SmartTaskManager.Application.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _repository;

        public TaskService(ITaskRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<TaskDto>> GetAllTasksAsync()
        {
            try
            {
                var tasks = await _repository.GetAllAsync();
                return tasks.Select(MapToDto).ToList();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to load tasks.", ex);
            }
        }

        public async Task<TaskDto?> GetTaskByIdAsync(Guid id)
        {
            try
            {
                var task = await _repository.GetByIdAsync(id);
                return task is null ? null : MapToDto(task);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to load task by id.", ex);
            }
        }

        public async Task CreateTaskAsync(TaskDto dto)
        {
            try
            {
                var task = new TaskItem
                {
                    Id = dto.Id == Guid.Empty ? Guid.NewGuid() : dto.Id,
                    Title = dto.Title,
                    Description = dto.Description,
                    Priority = dto.Priority,
                    Status = dto.Status,
                    CreatedAt = dto.CreatedAt == default ? DateTime.UtcNow : dto.CreatedAt,
                    DueDate = dto.DueDate
                };

                await _repository.AddAsync(task);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to create task.", ex);
            }
        }

        public async Task UpdateTaskAsync(TaskDto dto)
        {
            if (dto.Id == Guid.Empty)
            {
                throw new ArgumentException("Task id is required for update.", nameof(dto));
            }

            try
            {
                var existing = await _repository.GetByIdAsync(dto.Id);
                if (existing is null)
                {
                    return;
                }

                var task = new TaskItem
                {
                    Id = dto.Id,
                    Title = dto.Title,
                    Description = dto.Description,
                    Priority = dto.Priority,
                    Status = dto.Status,
                    CreatedAt = dto.CreatedAt == default ? existing.CreatedAt : dto.CreatedAt,
                    DueDate = dto.DueDate
                };

                await _repository.UpdateAsync(task);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to update task.", ex);
            }
        }

        public async Task DeleteTaskAsync(Guid id)
        {
            try
            {
                await _repository.DeleteAsync(id);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to delete task.", ex);
            }
        }

        private static TaskDto MapToDto(TaskItem task)
        {
            return new TaskDto
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                Priority = task.Priority,
                Status = task.Status,
                CreatedAt = task.CreatedAt,
                DueDate = task.DueDate
            };
        }
    }
}
