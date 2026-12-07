using TeamBoard.Core.Entities;

namespace TeamBoard.Api.Dtos.TaskItems
{
    public record UpdateTaskItemRequest(string Title, string Description, DateOnly? DueDate, TaskItemStatus Status);
}
