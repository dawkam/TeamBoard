using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using TeamBoard.Core;
using TeamBoard.Core.Entities;

namespace TeamBoard.Infrastructure.Persistence.Repositories
{
    internal class EfBoardRepository(TeamBoardDbContext dbContext, TimeProvider timeProvider, IOptionsMonitor<BoardsOptions> options) : IBoardRepository
    {
        public async Task<Board?> AddAsync(string name, string? description, CancellationToken cancellationToken)
        {
            var boardsOptions = options.CurrentValue;
            int count = await dbContext.Boards.CountAsync(cancellationToken);
            if (count >= boardsOptions.MaxBoards)
            {
                return null;
            }
            var newBoard = new Board
            {
                Id = Guid.CreateVersion7(timeProvider.GetUtcNow()),
                Name = name,
                Description = description,
                CreatedAt = timeProvider.GetUtcNow()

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
            return true;
        }

        public async Task<IReadOnlyList<Board>> GetAllAsync(CancellationToken cancellationToken)
        {
            return [.. dbContext.Boards];
        }

        public async Task<Board?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            return await dbContext.Boards.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }

        public async Task<bool> UpdateAsync(Board board, CancellationToken cancellationToken)
        {
            var dbBoard = await dbContext.Boards.FindAsync([board.Id], cancellationToken: cancellationToken);
            if (dbBoard == null)
            {
                return false;
            }
            dbBoard.Name = board.Name;
            dbBoard.Description = board.Description;

            await dbContext.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
