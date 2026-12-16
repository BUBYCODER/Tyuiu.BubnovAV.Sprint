using System.ComponentModel.DataAnnotations;

namespace BlazorTodo.Models;

public class TaskItem
{
    public int Id { get; set; }
    [Required(ErrorMessage = "Введите заголовок задачи.")]
    [StringLength(120, ErrorMessage = "Заголовок не должен превышать 120 символов.")]
    public string Title { get; set; } = "";
    [Required(ErrorMessage = "Введите описание задачи.")]
    [StringLength(1000, ErrorMessage = "Описание не должно превышать 1000 символов.")]
    public string Description { get; set; } = "";
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public DateTime? FinishDate { get; set; }
    public bool IsDone { get; set; }
    public string OwnerId { get; set; } = "";
}
