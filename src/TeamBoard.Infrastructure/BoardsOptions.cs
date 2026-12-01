using System.ComponentModel.DataAnnotations;

namespace TeamBoard.Infrastructure
{
    public class BoardsOptions
    {
        [Range(1, 10000)]
        public int MaxBoards { get; set; } = 0;
    }
}
