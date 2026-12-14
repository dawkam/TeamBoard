namespace TeamBoard.Core.Entities
{
    public record PageResult<T>(IReadOnlyList<T> Items, int TotalCount);
}
