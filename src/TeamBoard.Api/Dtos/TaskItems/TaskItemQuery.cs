using System.ComponentModel.DataAnnotations;
using TeamBoard.Core.Entities;

namespace TeamBoard.Api.Dtos.TaskItems
{
    public record TaskItemQuery
    {
        [EnumDataType(typeof(TaskItemStatus))]
        public TaskItemStatus? Status { get; init; }
        [Range(1, 10000)]
        public int Page { get; init; } = 1;
        [Range(1, 100)]
        public int PageSize { get; init; } = 20;
    }
}
