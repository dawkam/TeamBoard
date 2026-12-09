using TeamBoard.Core.Entities;

namespace TeamBoard.Core
{
    public interface ITaskItemRepository
    {
        Task<bool> IsBoardExistAsync(Guid boardId, CancellationToken cancellationToken);
        Task<IReadOnlyList<TaskItem>> GetAllAsync(Guid boardId, CancellationToken cancellationToken);

        Task<TaskItem?> GetByIdAsync(Guid boardId, Guid taskId, CancellationToken cancellationToken);

        Task<TaskItem?> AddAsync(Guid boardId, string title, string? description, DateOnly? dueDate, CancellationToken cancellationToken);

        Task<bool> UpdateAsync(Guid boardId, Guid taskId, string title, string? description, DateOnly? dueDate, TaskItemStatus status, CancellationToken cancellationToken);

        Task<bool> DeleteAsync(Guid boardId, Guid taskId, CancellationToken cancellationToken);
    }
}
