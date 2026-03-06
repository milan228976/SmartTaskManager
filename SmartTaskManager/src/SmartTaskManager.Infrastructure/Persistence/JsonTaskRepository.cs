using System.Text.Json;
using SmartTaskManager.src.SmartTaskManager.Domain.Entities;
using SmartTaskManager.src.SmartTaskManager.Domain.Interfaces;

namespace SmartTaskManager.src.SmartTaskManager.Infrastructure.Persistence
{
    public class JsonTaskRepository : ITaskRepository
    {
        private readonly string _filePath = "tasks.json";

        private async Task<List<TaskItem>> ReadFileAsync()
        {
            try
            {
                if (!File.Exists(_filePath))
                {
                    return new List<TaskItem>();
                }

                var json = await File.ReadAllTextAsync(_filePath);
                if (string.IsNullOrWhiteSpace(json))
                {
                    return new List<TaskItem>();
                }

                return JsonSerializer.Deserialize<List<TaskItem>>(json) ?? new List<TaskItem>();
            }
            catch (JsonException ex)
            {
                throw new InvalidOperationException("Failed to parse tasks storage file.", ex);
            }
            catch (IOException ex)
            {
                throw new InvalidOperationException("Failed to read tasks storage file.", ex);
            }
            catch (UnauthorizedAccessException ex)
            {
                throw new InvalidOperationException("No access to tasks storage file.", ex);
            }
        }

        private async Task WriteFileAsync(List<TaskItem> tasks)
        {
            try
            {
                var json = JsonSerializer.Serialize(tasks, new JsonSerializerOptions
                {
                    WriteIndented = true
                });

                await File.WriteAllTextAsync(_filePath, json);
            }
            catch (IOException ex)
            {
                throw new InvalidOperationException("Failed to write tasks storage file.", ex);
            }
            catch (UnauthorizedAccessException ex)
            {
                throw new InvalidOperationException("No access to tasks storage file.", ex);
            }
        }

        public async Task<List<TaskItem>> GetAllAsync()
        {
            return await ReadFileAsync();
        }

        public async Task<TaskItem?> GetByIdAsync(Guid id)
        {
            var tasks = await ReadFileAsync();
            return tasks.FirstOrDefault(t => t.Id == id);
        }

        public async Task AddAsync(TaskItem task)
        {
            var tasks = await ReadFileAsync();
            tasks.Add(task);
            await WriteFileAsync(tasks);
        }

        public async Task UpdateAsync(TaskItem task)
        {
            var tasks = await ReadFileAsync();
            var index = tasks.FindIndex(t => t.Id == task.Id);

            if (index == -1)
            {
                return;
            }

            tasks[index] = task;
            await WriteFileAsync(tasks);
        }

        public async Task DeleteAsync(Guid id)
        {
            var tasks = await ReadFileAsync();
            var task = tasks.FirstOrDefault(t => t.Id == id);

            if (task == null)
            {
                return;
            }

            tasks.Remove(task);
            await WriteFileAsync(tasks);
        }
    }
}
