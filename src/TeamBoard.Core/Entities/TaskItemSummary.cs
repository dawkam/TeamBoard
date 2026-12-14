namespace TeamBoard.Core.Entities
{
    public record TaskItemSummary(
        Guid Id,
        string Title,
        TaskItemStatus Status,
        DateOnly? DueDate,
        DateTimeOffset CreatedAt);
}
