using System.ComponentModel.DataAnnotations;
using TeamBoard.Core.Entities;

namespace TeamBoard.Api.Dtos.TaskItems
{
    public record UpdateTaskItemRequest([Required, StringLength(50)] string Title, [StringLength(500)] string? Description, DateOnly? DueDate, TaskItemStatus Status);
}
