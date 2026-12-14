using TeamBoard.Core.Entities;

namespace TeamBoard.Api.Dtos.TaskItems
{
    public record TaskItemSummaryResponse(
        Guid Id,
        string Title,
        TaskItemStatus Status,
        DateOnly? DueDate,
        DateTimeOffset CreatedAt);
}
