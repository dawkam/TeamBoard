using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using TeamBoard.Core;
using TeamBoard.Core.Entities;

namespace TeamBoard.Infrastructure.Persistence.Repositories
{
    public class EfBoardRepository(TeamBoardDbContext dbContext, TimeProvider timeProvider, IOptionsMonitor<BoardsOptions> options) : IBoardRepository
    {
        public async Task<Board?> AddAsync(string name, string? description, CancellationToken cancellationToken)
        {
            var boardsOptions = options.CurrentValue;
            int count = await dbContext.Boards.CountAsync(cancellationToken);
            var timeNow = timeProvider.GetUtcNow();
            if (count >= boardsOptions.MaxBoards)
            {
                return null;
            }
            var newBoard = new Board
            {
                Id = Guid.CreateVersion7(timeNow),
                Name = name,
                Description = description,
                CreatedAt = timeNow

            };
            dbContext.Boards.Add(newBoard);
            await dbContext.SaveChangesAsync(cancellationToken);
            return newBoard;
        }

        public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
        {
            var dbBoard = await dbContext.Boards.FindAsync([id], cancellationToken: cancellationToken);
            if (dbBoard == null)
            {
                return false;
            }
            dbContext.Boards.Remove(dbBoard);
            await dbContext.SaveChangesAsync(cancellationToken);
            return true;
        }

        public async Task<IReadOnlyList<Board>> GetAllAsync(CancellationToken cancellationToken)
        {
            return await dbContext.Boards.AsNoTracking().ToListAsync(cancellationToken);
        }

        public async Task<Board?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            return await dbContext.Boards.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }

        public async Task<bool> UpdateAsync(Guid id, string name, string? description, CancellationToken cancellationToken)
        {
            var dbBoard = await dbContext.Boards.FindAsync([id], cancellationToken: cancellationToken);
            if (dbBoard == null)
            {
                return false;
            }
            dbBoard.Name = name;
            dbBoard.Description = description;

            await dbContext.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
