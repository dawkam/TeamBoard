using Microsoft.Extensions.Options;
using System.Collections.Concurrent;
using TeamBoard.Core;
using TeamBoard.Core.Entities;

namespace TeamBoard.Infrastructure.Persistence.Repositories
{
    public class InMemoryBoardRepository(TimeProvider timeProvider, IOptionsMonitor<BoardsOptions> options) : IBoardRepository
    {
        private readonly ConcurrentDictionary<Guid, Board> _boards = [];

        public Task<Board?> AddAsync(string name, string? description, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var boardsOptions = options.CurrentValue;
            if (_boards.Count >= boardsOptions.MaxBoards)
            {
                return Task.FromResult<Board?>(null);
            }
            var newBoard = new Board
            {
                Id = Guid.NewGuid(),
                Name = name,
                Description = description,
                CreatedAt = timeProvider.GetUtcNow()

            };
            if (!_boards.TryAdd(newBoard.Id, newBoard))
            {
                throw new ArgumentException($"There is already record with guid: {newBoard.Id}");
            }
            return Task.FromResult<Board?>(newBoard);
        }

        public Task<IReadOnlyList<Board>> GetAllAsync(CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult<IReadOnlyList<Board>>(_boards.Values.ToList().AsReadOnly());
        }

        public Task<Board?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            _boards.TryGetValue(id, out var board);
            return Task.FromResult(board);
        }

        public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(_boards.TryRemove(id, out var _));
        }

        public Task<bool> UpdateAsync(Guid id, string name, string? description, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            Board newBoard = new()
            {
                Id = id,
                Name = name,
                Description = description
            };
            if (!_boards.TryGetValue(id, out var existing) ||
                    !_boards.TryUpdate(id, newBoard, existing))
            {
                return Task.FromResult(false);
            }
            return Task.FromResult(true);
        }
    }
}
