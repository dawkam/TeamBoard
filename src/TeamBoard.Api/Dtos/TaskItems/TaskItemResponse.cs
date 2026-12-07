using TeamBoard.Core.Entities;

namespace TeamBoard.Api.Dtos.TaskItems
{
    public class TaskItemResponse(Guid Id, string Title, string? Description, TaskItemStatus Status, DateOnly? DueDate, DateTimeOffset CreatedAt, Guid BoardId);
}
