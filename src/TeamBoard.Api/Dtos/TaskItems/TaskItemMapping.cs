using TeamBoard.Core.Entities;
using TeamBoard.Core.ReadModels;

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

        public static TaskItemSummaryResponse ToResponse(this TaskItemSummary summary)
        {
            return new TaskItemSummaryResponse(
                Id: summary.Id,
                Title: summary.Title,
                Status: summary.Status,
                DueDate: summary.DueDate,
                CreatedAt: summary.CreatedAt);
        }
    }
}
