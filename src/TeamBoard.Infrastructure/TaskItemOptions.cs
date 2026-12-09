using System.ComponentModel.DataAnnotations;

namespace TeamBoard.Infrastructure
{
    public class TaskItemOptions
    {
        [Range(1, 10000)]
        public int MaxTaskItems { get; set; } = 0;
    }
}
