namespace TeamBoard.Api.Dtos.Boards
{
    public record BoardResponse(Guid Id, string Name, string? Description, DateTimeOffset CreatedAt);
}
