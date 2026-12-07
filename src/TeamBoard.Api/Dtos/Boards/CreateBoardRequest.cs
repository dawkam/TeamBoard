using System.ComponentModel.DataAnnotations;

namespace TeamBoard.Api.Dtos.Boards
{
    public record CreateBoardRequest([Required, StringLength(50)] string Name, [StringLength(500)] string? Description);
}
