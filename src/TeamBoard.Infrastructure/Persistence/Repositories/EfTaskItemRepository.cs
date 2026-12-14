using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using TeamBoard.Core;
using TeamBoard.Core.Entities;
using TeamBoard.Core.ReadModels;

namespace TeamBoard.Infrastructure.Persistence.Repositories
{
    public class EfTaskItemRepository(TeamBoardDbContext dbContext, TimeProvider timeProvider, IOptionsMonitor<TaskItemsOptions> options) : ITaskItemRepository
    {
        public async Task<bool> IsBoardExistAsync(Guid boardId, CancellationToken cancellationToken)
        {
            return await dbContext.Boards.AnyAsync(x => x.Id == boardId, cancellationToken);
        }

        public async Task<TaskItem?> AddAsync(Guid boardId, string title, string? description, DateOnly? dueDate, CancellationToken cancellationToken)
        {
            var taskItemsOptions = options.CurrentValue;

            int count = await dbContext.TaskItems.Where(x => x.BoardId == boardId).CountAsync(cancellationToken);
            var timeNow = timeProvider.GetUtcNow();
            if (count >= taskItemsOptions.MaxTaskItems)
            {
                return null;
            }
            var newTaskItem = new TaskItem
            {
                Id = Guid.CreateVersion7(timeNow),
                Title = title,
                Description = description,
                CreatedAt = timeNow,
                DueDate = dueDate,
                Status = TaskItemStatus.ToDo,
                BoardId = boardId
            };
            dbContext.TaskItems.Add(newTaskItem);
            await dbContext.SaveChangesAsync(cancellationToken);
            return newTaskItem;
        }

        public async Task<bool> DeleteAsync(Guid boardId, Guid taskId, CancellationToken cancellationToken)
        {
            var dbTaskItem = await dbContext.TaskItems.FirstOrDefaultAsync(x => x.Id == taskId && x.BoardId == boardId, cancellationToken);
            if (dbTaskItem == null)
            {
                return false;
            }
            dbContext.TaskItems.Remove(dbTaskItem);
            await dbContext.SaveChangesAsync(cancellationToken);
            return true;
        }

        public async Task<PageResult<TaskItemSummary>> GetAllAsync(Guid boardId, TaskItemStatus? status, int page, int pageSize, CancellationToken cancellationToken)
        {
            var matchingData = dbContext.TaskItems.Where(x => x.BoardId == boardId && (status == null || x.Status == status));
            int totalCount = await matchingData.CountAsync(cancellationToken);
            var result = await matchingData
                .OrderBy(x => x.CreatedAt)
                .ThenBy(x => x.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new TaskItemSummary(x.Id, x.Title, x.Status, x.DueDate, x.CreatedAt))
                .ToListAsync(cancellationToken);
            return new PageResult<TaskItemSummary>(result, totalCount);
        }

        public async Task<TaskItem?> GetByIdAsync(Guid boardId, Guid taskId, CancellationToken cancellationToken)
        {
            return await dbContext.TaskItems.AsNoTracking().FirstOrDefaultAsync(x => x.BoardId == boardId && x.Id == taskId, cancellationToken);
        }

        public async Task<bool> UpdateAsync(Guid boardId, Guid taskId, string title, string? description, DateOnly? dueDate, TaskItemStatus status, CancellationToken cancellationToken)
        {
            var taskItem = await dbContext.TaskItems.FirstOrDefaultAsync(x => x.Id == taskId && x.BoardId == boardId, cancellationToken);
            if (taskItem == null)
            {
                return false;
            }
            taskItem.Title = title;
            taskItem.Description = description;
            taskItem.DueDate = dueDate;
            taskItem.Status = status;

            await dbContext.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}

