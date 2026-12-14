using Microsoft.AspNetCore.Mvc;
using TeamBoard.Api.Dtos;
using TeamBoard.Api.Dtos.TaskItems;
using TeamBoard.Core;

namespace TeamBoard.Api.Controllers
{
    [Route("api/boards/{boardId:guid}/[controller]")]
    [ApiController]
    public class TaskItemsController(ITaskItemRepository repository) : ControllerBase
    {
        [HttpGet()]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PagedResponse<TaskItemSummaryResponse>>> GetAll(Guid boardId, [FromQuery] TaskItemQuery query, CancellationToken cancellationToken)
        {
            bool isBoardExist = await repository.IsBoardExistAsync(boardId, cancellationToken);
            if (!isBoardExist)
            {
                return Problem("Board doesn't exist!", statusCode: StatusCodes.Status404NotFound);
            }
            var taskItems = await repository.GetAllAsync(boardId, query.Status, query.Page, query.PageSize, cancellationToken);
            var result = taskItems.Items.Select(x => x.ToResponse()).ToList();
            return Ok(new PagedResponse<TaskItemSummaryResponse>(result, query.Page, query.PageSize, taskItems.TotalCount));
        }

        [HttpGet("{taskId:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TaskItemResponse>> GetById(Guid boardId, Guid taskId, CancellationToken cancellationToken)
        {
            var taskItem = await repository.GetByIdAsync(boardId, taskId, cancellationToken);

            if (taskItem is null)
            {
                return NotFound();
            }

            return Ok(taskItem.ToResponse());
        }

        [HttpPost()]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<TaskItemResponse>> Create(Guid boardId, CreateTaskItemRequest request, CancellationToken cancellationToken)
        {
            bool isBoardExist = await repository.IsBoardExistAsync(boardId, cancellationToken);
            if (!isBoardExist)
            {
                return Problem("Board doesn't exist!", statusCode: StatusCodes.Status404NotFound);
            }
            var addedTaskItem = await repository.AddAsync(boardId, request.Title, request.Description, request.DueDate, cancellationToken);
            if (addedTaskItem == null)
            {
                return Problem("Task items limit reached!", statusCode: StatusCodes.Status409Conflict);
            }
            return CreatedAtAction(nameof(GetById), new { boardId, taskId = addedTaskItem.Id }, addedTaskItem.ToResponse());
        }

        [HttpPut("{taskId:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> Update(Guid boardId, Guid taskId, UpdateTaskItemRequest request, CancellationToken cancellationToken)
        {
            bool isUpdated = await repository.UpdateAsync(boardId, taskId, request.Title, request.Description, request.DueDate, request.Status, cancellationToken);
            if (!isUpdated)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpDelete("{taskId:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> Delete(Guid boardId, Guid taskId, CancellationToken cancellationToken)
        {
            if (!await repository.DeleteAsync(boardId, taskId, cancellationToken))
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}

