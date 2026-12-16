using BlazorTodo.Models;

namespace BlazorTodo.Services;

public interface IDataService
{
    Task<List<TaskItem>> GetTaskItemsAsync(string ownerId);
    Task<TaskItem?> GetTaskAsync(string ownerId, int id);
    Task SaveAsync(string ownerId, TaskItem item);
    Task DeleteAsync(string ownerId, int id);
}
