namespace TeamBoard.Core.ReadModels
{
    public record PageResult<T>(IReadOnlyList<T> Items, int TotalCount);
}
