using TeamBoard.Core.Entities;

namespace TeamBoard.Api.Dtos.TaskItems
{
    public static class TaskItemMapping
    {
        public static TaskItemResponse ToResponse(this TaskItem taskItem)
        {
            return new TaskItemResponse(Id: taskItem.Id,
                Title: taskItem.Title,
                Description: taskItem.Description,
                Status: taskItem.Status,
                DueDate: taskItem.DueDate,
                CreatedAt: taskItem.CreatedAt,
                BoardId: taskItem.BoardId);
        }
    }
}
