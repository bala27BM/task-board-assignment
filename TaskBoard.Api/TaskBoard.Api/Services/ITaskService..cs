using TaskBoard.Api.Models;

namespace TaskBoard.Api.Services
{
    public interface ITaskService
    {
        Task<List<TaskItem>> GetTasksAsync();

        Task<TaskItem?> GetTaskAsync(int id);

        Task<TaskItem> CreateTaskAsync(TaskItem task);

        Task UpdateTaskAsync(TaskItem task);

        Task DeleteTaskAsync(int id);
    }
}
