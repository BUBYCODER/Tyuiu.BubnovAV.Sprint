using System.Text.Json;
using TeamTaskTracker.Models;

namespace TeamTaskTracker.Services;

public class TrackerService
{
    private readonly object gate = new();
    private readonly string filePath;
    private TrackerData data;
    public event Action? Changed;

    public TrackerService(IWebHostEnvironment environment)
    {
        filePath = Path.Combine(environment.ContentRootPath, "App_Data", "tracker.json");
        data = File.Exists(filePath)
            ? JsonSerializer.Deserialize<TrackerData>(File.ReadAllText(filePath))
                ?? throw new InvalidDataException("Файл трекера пуст.")
            : CreateDemoData();
    }

    private static TrackerData CreateDemoData() => new()
    {
        Users = new()
        {
            new User { Id = 1, Name = "Андрей" },
            new User { Id = 2, Name = "Мария" },
            new User { Id = 3, Name = "Иван" }
        },
        Projects = new()
        {
            new Project { Id = 1, Name = "Учебный проект", Description = "Разработка приложения на C#" }
        },
        Tasks = new()
        {
            new TaskItem { Id = 1, ProjectId = 1, Title = "Подготовить требования", AssigneeId = 1, Status = WorkStatus.Done },
            new TaskItem { Id = 2, ProjectId = 1, Title = "Разработать интерфейс", AssigneeId = 2, Status = WorkStatus.InProgress },
            new TaskItem { Id = 3, ProjectId = 1, Title = "Проверить приложение", AssigneeId = 3, Status = WorkStatus.Todo }
        }
    };

    private static TrackerData Copy(TrackerData source) =>
        JsonSerializer.Deserialize<TrackerData>(JsonSerializer.Serialize(source))!;

    public TrackerData GetSnapshot()
    {
        lock (gate) return Copy(data);
    }

    // Сохраняем новое состояние до того, как оповещаем открытые страницы.
    private void Update(Action<TrackerData> change)
    {
        lock (gate)
        {
            TrackerData next = Copy(data);
            change(next);
            Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
            string temp = filePath + ".tmp";
            File.WriteAllText(temp, JsonSerializer.Serialize(next, new JsonSerializerOptions { WriteIndented = true }));
            File.Move(temp, filePath, true);
            data = next;
        }
        Changed?.Invoke();
    }

    private static string Required(string value, string message)
    {
        if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException(message);
        return value.Trim();
    }

    public int AddProject(string name, string description)
    {
        int id = 0;
        Update(next =>
        {
            id = next.Projects.Select(p => p.Id).DefaultIfEmpty().Max() + 1;
            next.Projects.Add(new Project
            {
                Id = id, Name = Required(name, "Введите название проекта."),
                Description = description.Trim()
            });
        });
        return id;
    }

    public int AddTask(int projectId, string title, string description, int assigneeId)
    {
        int id = 0;
        Update(next =>
        {
            if (!next.Projects.Any(p => p.Id == projectId))
                throw new ArgumentException("Выберите существующий проект.");
            if (!next.Users.Any(u => u.Id == assigneeId))
                throw new ArgumentException("Выберите ответственного.");
            id = next.Tasks.Select(t => t.Id).DefaultIfEmpty().Max() + 1;
            next.Tasks.Add(new TaskItem
            {
                Id = id, ProjectId = projectId, Title = Required(title, "Введите название задачи."),
                Description = description.Trim(), AssigneeId = assigneeId, Status = WorkStatus.Todo
            });
        });
        return id;
    }

    private static TaskItem FindTask(TrackerData next, int id) =>
        next.Tasks.FirstOrDefault(t => t.Id == id) ?? throw new ArgumentException("Задача не найдена.");

    public void ChangeStatus(int taskId, WorkStatus status)
    {
        if (!Enum.IsDefined(status)) throw new ArgumentException("Неизвестный статус.");
        Update(next => FindTask(next, taskId).ChangeStatus(status));
    }

    public void Assign(int taskId, int userId)
    {
        Update(next =>
        {
            if (!next.Users.Any(u => u.Id == userId))
                throw new ArgumentException("Сотрудник не найден.");
            FindTask(next, taskId).AssigneeId = userId;
        });
    }

    public void AddComment(int taskId, int authorId, string text)
    {
        Update(next =>
        {
            if (!next.Users.Any(u => u.Id == authorId))
                throw new ArgumentException("Выберите автора.");
            FindTask(next, taskId).AddComment(new TaskComment
            {
                AuthorId = authorId, Text = Required(text, "Введите комментарий."),
                CreatedAt = DateTime.Now
            });
        });
    }
}
