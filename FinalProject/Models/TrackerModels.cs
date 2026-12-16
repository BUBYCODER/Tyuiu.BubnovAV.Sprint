namespace TeamTaskTracker.Models;

public enum WorkStatus
{
    Todo,
    InProgress,
    Done
}

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}

public class Project
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
}

public class TaskItem
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public int AssigneeId { get; set; }
    public WorkStatus Status { get; set; }
    public List<TaskComment> Comments { get; set; } = new();

    public void ChangeStatus(WorkStatus status) => Status = status;

    public void AddComment(TaskComment comment) => Comments.Add(comment);
}

public class TaskComment
{
    public int AuthorId { get; set; }
    public string Text { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}

public class TrackerData
{
    public List<User> Users { get; set; } = new();
    public List<Project> Projects { get; set; } = new();
    public List<TaskItem> Tasks { get; set; } = new();
}
