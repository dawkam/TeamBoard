using Microsoft.EntityFrameworkCore;
using TeamBoard.Core.Entities;
using TeamBoard.Infrastructure.Persistence.Configurations;

namespace TeamBoard.Infrastructure
{
    public class TeamBoardDbContext(DbContextOptions<TeamBoardDbContext> dbContextOptions) : DbContext(dbContextOptions)
    {
        public DbSet<Board> Boards => Set<Board>();
        public DbSet<TaskItem> TaskItems => Set<TaskItem>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(BoardConfiguration).Assembly);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(TaskItemConfiguration).Assembly);
        }
    }
}
