using TeamBoard.Core.Entities;

namespace TeamBoard.Core.ReadModels
{
    public record TaskItemSummary(
        Guid Id,
        string Title,
        TaskItemStatus Status,
        DateOnly? DueDate,
        DateTimeOffset CreatedAt);
}
