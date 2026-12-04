namespace TeamBoard.Core.Entities
{
    public class TaskItem
    {
        public Guid Id { set; get; }
        public string Title { set; get; } = string.Empty;
        public string? Description { set; get; }
        public TaskItemStatus Status { set; get; } = TaskItemStatus.ToDo;
        public DateOnly? DueDate { set; get; }
        public DateTimeOffset CreatedAt { set; get; }

        public Guid BoardId { set; get; }
        public Board Board { set; get; } = null!;
    }
}