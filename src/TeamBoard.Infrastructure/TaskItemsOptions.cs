using System.ComponentModel.DataAnnotations;

namespace TeamBoard.Infrastructure
{
    public class TaskItemsOptions
    {
        [Range(1, 10000)]
        public int MaxTaskItems { get; set; } = 0;
    }
}
