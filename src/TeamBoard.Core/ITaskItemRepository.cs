using TeamBoard.Core.Entities;
using TeamBoard.Core.ReadModels;

namespace TeamBoard.Core
{
    public interface ITaskItemRepository
    {
        Task<bool> IsBoardExistAsync(Guid boardId, CancellationToken cancellationToken);
        Task<PageResult<TaskItemSummary>> GetAllAsync(Guid boardId, TaskItemStatus? status, int page, int pageSize, CancellationToken cancellationToken);

        Task<TaskItem?> GetByIdAsync(Guid boardId, Guid taskId, CancellationToken cancellationToken);

        Task<TaskItem?> AddAsync(Guid boardId, string title, string? description, DateOnly? dueDate, CancellationToken cancellationToken);

        Task<bool> UpdateAsync(Guid boardId, Guid taskId, string title, string? description, DateOnly? dueDate, TaskItemStatus status, CancellationToken cancellationToken);

        Task<bool> DeleteAsync(Guid boardId, Guid taskId, CancellationToken cancellationToken);
    }
}
