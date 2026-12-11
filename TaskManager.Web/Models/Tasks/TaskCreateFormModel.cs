namespace TaskManager.Web.Models.Tasks;

using System.ComponentModel.DataAnnotations;
using TaskManager.Domain.Enums;

public sealed class TaskCreateFormModel
{
    [Required(ErrorMessage = "El título es obligatorio.")]
    [StringLength(200, ErrorMessage = "El titulo no puede superar los 200 caracteres.")]
    public string Title { get; set; } = string.Empty;

    [StringLength(4000, ErrorMessage = "La descripción no puede superar los 4000 caracteres.")]
    public string? Description { get; set; }

    public TaskPriority Priority { get; set; } = TaskPriority.Medium;

    [DataType(DataType.Date)]
    public DateTime? DueDate { get; set; }
}
