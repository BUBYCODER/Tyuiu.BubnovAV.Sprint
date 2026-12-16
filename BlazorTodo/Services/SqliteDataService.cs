using System.ComponentModel.DataAnnotations;
using BlazorTodo.Data;
using BlazorTodo.Models;
using Microsoft.EntityFrameworkCore;

namespace BlazorTodo.Services;

public class SqliteDataService(IDbContextFactory<ApplicationDbContext> factory) : IDataService
{
    public async Task<List<TaskItem>> GetTaskItemsAsync(string ownerId)
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.TaskItems.AsNoTracking().Where(t => t.OwnerId == ownerId)
            .OrderBy(t => t.Id).ToListAsync();
    }

    public async Task<TaskItem?> GetTaskAsync(string ownerId, int id)
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.TaskItems.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id && t.OwnerId == ownerId);
    }

    public async Task SaveAsync(string ownerId, TaskItem item)
    {
        Validator.ValidateObject(item, new ValidationContext(item), true);
        await using var db = await factory.CreateDbContextAsync();
        if (item.Id == 0)
        {
            db.TaskItems.Add(new TaskItem
            {
                OwnerId = ownerId, Title = item.Title.Trim(), Description = item.Description.Trim(),
                CreatedDate = DateTime.Now, FinishDate = item.FinishDate, IsDone = item.IsDone
            });
        }
        else
        {
            var stored = await db.TaskItems.FirstOrDefaultAsync(t => t.Id == item.Id && t.OwnerId == ownerId)
                ?? throw new InvalidOperationException("Задача не найдена.");
            stored.Title = item.Title.Trim();
            stored.Description = item.Description.Trim();
            stored.FinishDate = item.FinishDate;
            stored.IsDone = item.IsDone;
        }
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(string ownerId, int id)
    {
        await using var db = await factory.CreateDbContextAsync();
        var item = await db.TaskItems.FirstOrDefaultAsync(t => t.Id == id && t.OwnerId == ownerId);
        if (item is null) return;
        db.TaskItems.Remove(item);
        await db.SaveChangesAsync();
    }
}
