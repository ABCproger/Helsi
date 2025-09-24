using Helsi.Api.Dto;
using Helsi.Application.Abstractions;
using Helsi.Shared;
using Microsoft.AspNetCore.Mvc;

namespace Helsi.Api.Controllers;

[ApiController]
[Route("tasklists")]
public class TaskListsController(ITaskListService taskListService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromHeader]Guid userId,
        [FromBody] CreateTaskListRequest request,
        CancellationToken ct)
    {
        var taskListResult = await taskListService.CreateAsync(userId, request.Name, ct);

        if (taskListResult.IsFailure)
        {
            return BadRequest(taskListResult.Error);
        }

        return CreatedAtAction(
            nameof(GetById),
            new { taskListId = taskListResult.Value }, 
            new { id = taskListResult.Value } 
        );
    }
    
    [HttpPut("{taskListId:guid}")]
    public async Task<IActionResult> Update(
        [FromHeader]Guid userId,
        Guid taskListId,
        [FromBody] UpdateTaskListRequest request,
        CancellationToken ct)
    {
        var updateResult = await taskListService.UpdateAsync(userId, taskListId, request.Name, ct);
        if (updateResult.IsFailure)
        {
            if (updateResult.Error.Type == ErrorType.Validation)
            {
                return BadRequest(updateResult.Error);
            }

            if (updateResult.Error.Type == ErrorType.NotFound)
            {
                return NotFound();
            }

            if (updateResult.Error.Type == ErrorType.AccessDenied)
            {
                return StatusCode(StatusCodes.Status403Forbidden, updateResult.Error);
            }
        }
        return NoContent();
    }
    
    [HttpDelete("{taskListId:guid}")]
    public async Task<IActionResult> Delete(
        [FromHeader]Guid userId,
        Guid taskListId,
        CancellationToken ct)
    {
        var result = await taskListService.DeleteAsync(userId, taskListId, ct);
        if (result.IsFailure)
        {
            if (result.Error.Type == ErrorType.Failure)
            {
                return BadRequest(result.Error);
            }

            if (result.Error.Type == ErrorType.AccessDenied)
            {
                return StatusCode(StatusCodes.Status403Forbidden, result.Error);
            }
        }
        return NoContent();
    }
    
    [HttpGet("{taskListId:guid}")]
    public async Task<IActionResult> GetById([FromHeader]Guid userId, Guid taskListId, CancellationToken ct)
    {
        var listResult = await taskListService.GetByIdAsync(userId, taskListId, ct);

        if (listResult.IsFailure)
        {
            if (listResult.Error.Type == ErrorType.NotFound)
            {
                return NotFound();
            }
            return BadRequest(listResult.Error);
        }
        
        var list = listResult.Value;

        return Ok(new TaskListDto(list.Id.Value, list.Name.Value, list.OwnerId.Value));
    }
    
    [HttpGet]
    public async Task<IActionResult> Get(
        [FromHeader]Guid userId,
        [FromQuery] int page = 1,
        [FromQuery] int size = 20,
        CancellationToken ct = default)
    {
        var pagedResult = await taskListService.GetPagedAsync(userId, page, size, ct);
        if (pagedResult.IsFailure)
        {
            if (pagedResult.Error.Type == ErrorType.NotFound)
            {
                return NotFound(pagedResult.Error);
            }
            return BadRequest(pagedResult.Error);
        }

        var items = pagedResult.Value.Items
            .Select(x => new TaskListItemDto(x.Id.Value, x.Name.Value))
            .ToList();

        return Ok(new PagedResponse<TaskListItemDto>(items, pagedResult.Value.Total, pagedResult.Value.Page, pagedResult.Value.Size));
    }
    
    [HttpPost("{taskListId:guid}/users/{addUserId:guid}")]
    public async Task<IActionResult> AddUser(
        [FromHeader]Guid userId,
        Guid taskListId,
        Guid addUserId,
        CancellationToken ct)
    {
        var result = await taskListService.AddUserAsync(userId, taskListId, addUserId, ct);
        if (result.IsFailure)
        {
            if (result.Error.Type == ErrorType.Validation)
            {
                return BadRequest(result.Error);
            }

            if (result.Error.Type == ErrorType.NotFound)
            {
                return NotFound(result.Error);
            }

            if (result.Error.Type == ErrorType.Conflict)
            {
                return Conflict(result.Error);
            }
        }
        return NoContent();
    }
    
    [HttpGet("{taskListId:guid}/users")]
    public async Task<IActionResult> GetUsers(
        [FromHeader]Guid userId,
        Guid taskListId,
        CancellationToken ct)
    {
        var sharedUsersResult = await taskListService.GetUsersAsync(userId, taskListId, ct);

        if (sharedUsersResult.IsFailure)
        {
            if (sharedUsersResult.Error.Type == ErrorType.NotFound)
            {
                return NotFound();
            }

            if (sharedUsersResult.Error.Type == ErrorType.AccessDenied)
            {
                return StatusCode(StatusCodes.Status403Forbidden, sharedUsersResult.Error);
            }
            return BadRequest(sharedUsersResult.Error);
        }
        
        return Ok(new TaskListSharedUsersDto(sharedUsersResult.Value));
    }
    
    [HttpDelete("{taskListId:guid}/users/{removeUserId:guid}")]
    public async Task<IActionResult> RemoveUser(
        [FromHeader]Guid userId,
        Guid taskListId,
        Guid removeUserId,
        CancellationToken ct)
    {
        var removeResult = await taskListService.RemoveUserAsync(userId, taskListId, removeUserId, ct);
        if (removeResult.IsFailure)
        {
            if(removeResult.Error.Type == ErrorType.Validation)
            {
                return BadRequest(removeResult.Error);
            }

            if (removeResult.Error.Type == ErrorType.NotFound)
            {
                return NotFound(removeResult.Error);
            }

            if (removeResult.Error.Type == ErrorType.AccessDenied)
            {
                return StatusCode(StatusCodes.Status403Forbidden, removeResult.Error);
            }
        }
        return NoContent();
    }
}