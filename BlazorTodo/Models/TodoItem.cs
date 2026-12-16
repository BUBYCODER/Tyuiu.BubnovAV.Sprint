using System.ComponentModel.DataAnnotations;

namespace BlazorTodo.Models;

public class TodoItem
{
    public int Id { get; set; }
    [Required(ErrorMessage = "Введите название дела.")]
    [StringLength(120, ErrorMessage = "Название не должно превышать 120 символов.")]
    public string Title { get; set; } = "";
    public bool IsDone { get; set; }
}
