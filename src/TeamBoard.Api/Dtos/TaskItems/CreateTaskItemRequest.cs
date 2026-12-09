using System.ComponentModel.DataAnnotations;

namespace TeamBoard.Api.Dtos.TaskItems
{
    public record CreateTaskItemRequest([Required, StringLength(50)] string Title, [StringLength(500)] string? Description, DateOnly? DueDate);
}
