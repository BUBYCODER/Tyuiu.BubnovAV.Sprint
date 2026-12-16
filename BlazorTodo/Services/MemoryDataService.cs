using System.ComponentModel.DataAnnotations;
using BlazorTodo.Models;

namespace BlazorTodo.Services;

// Альтернативный источник данных из третьей лекции, для демонстрации DI.
public class MemoryDataService : IDataService
{
    private readonly List<TaskItem> tasks = new();
    private int nextId = 1;
    private static TaskItem Copy(TaskItem t) => new()
    {
        Id = t.Id, Title = t.Title, Description = t.Description, OwnerId = t.OwnerId,
        CreatedDate = t.CreatedDate, FinishDate = t.FinishDate, IsDone = t.IsDone
    };
    public Task<List<TaskItem>> GetTaskItemsAsync(string ownerId)
    {
        lock (tasks) return Task.FromResult(tasks.Where(t => t.OwnerId == ownerId).Select(Copy).ToList());
    }
    public Task<TaskItem?> GetTaskAsync(string ownerId, int id)
    {
        lock (tasks)
        {
            var item = tasks.FirstOrDefault(t => t.OwnerId == ownerId && t.Id == id);
            return Task.FromResult(item is null ? null : Copy(item));
        }
    }
    public Task SaveAsync(string ownerId, TaskItem item)
    {
        Validator.ValidateObject(item, new ValidationContext(item), true);
        lock (tasks)
        {
            var updated = Copy(item);
            updated.OwnerId = ownerId;
            updated.Title = updated.Title.Trim();
            updated.Description = updated.Description.Trim();
            if (item.Id == 0)
            {
                updated.Id = nextId++;
                updated.CreatedDate = DateTime.Now;
                tasks.Add(updated);
            }
            else
            {
                int index = tasks.FindIndex(t => t.OwnerId == ownerId && t.Id == item.Id);
                if (index < 0) throw new InvalidOperationException("Задача не найдена.");
                updated.CreatedDate = tasks[index].CreatedDate;
                tasks[index] = updated;
            }
        }
        return Task.CompletedTask;
    }
    public Task DeleteAsync(string ownerId, int id)
    {
        lock (tasks) tasks.RemoveAll(t => t.OwnerId == ownerId && t.Id == id);
        return Task.CompletedTask;
    }
}
