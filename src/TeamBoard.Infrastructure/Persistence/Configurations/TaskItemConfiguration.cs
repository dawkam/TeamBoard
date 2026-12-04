using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeamBoard.Core.Entities;

namespace TeamBoard.Infrastructure.Persistence.Configurations
{
    internal class TaskItemConfiguration : IEntityTypeConfiguration<TaskItem>
    {
        public void Configure(EntityTypeBuilder<TaskItem> builder)
        {
            builder.Property(x => x.Title).IsRequired().HasMaxLength(50);
            builder.Property(x => x.Description).HasMaxLength(500);
            builder.Property(x => x.Status).HasMaxLength(50).HasConversion<string>();
            builder.HasOne(x => x.Board)
                .WithMany(y => y.Tasks)
                 .HasForeignKey(z => z.BoardId)
                 .IsRequired(true).OnDelete(DeleteBehavior.Cascade);

        }
    }
}
