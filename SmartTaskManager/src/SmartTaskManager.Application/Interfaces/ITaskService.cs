using SmartTaskManager.src.SmartTaskManager.Application.DTO;

namespace SmartTaskManager.src.SmartTaskManager.Application.Interfaces
{
    public interface ITaskService
    {
        Task<List<TaskDto>> GetAllTasksAsync();
        Task<TaskDto?> GetTaskByIdAsync(Guid id);
        Task CreateTaskAsync(TaskDto dto);
        Task UpdateTaskAsync(TaskDto dto);
        Task DeleteTaskAsync(Guid id);
    }
}
