using DomainTaskPriority = SmartTaskManager.src.SmartTaskManager.Domain.Enums.TaskPriority;
using DomainTaskStatus = SmartTaskManager.src.SmartTaskManager.Domain.Enums.TaskStatus;

namespace SmartTaskManager.src.SmartTaskManager.Domain.Entities
{
    public class TaskItem
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DomainTaskPriority Priority { get; set; }
        public DomainTaskStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? DueDate { get; set; }
    }
}
