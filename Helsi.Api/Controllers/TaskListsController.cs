using Helsi.Api.Dto;
using Helsi.Application.Abstractions;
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
        var taskListResult = await taskListService.CreateAsync(userId, request.TaskListName, ct);

        if (taskListResult.IsFailure)
        {
            return BadRequest(taskListResult.Error);
        }
        
        Guid createdId = taskListResult.Value;

        return CreatedAtAction(
            nameof(GetById),
            new { taskListId = createdId }, 
            new { id = createdId } 
        );
    }
    
    [HttpPut("{taskListId:guid}")]
    public async Task<IActionResult> Update(
        [FromHeader]Guid userId,
        Guid taskListId,
        CancellationToken ct)
    {
        
        return NoContent();
    }
    
    [HttpDelete("{taskListId:guid}")]
    public async Task<IActionResult> Delete(
        [FromHeader]Guid userId,
        Guid taskListId,
        CancellationToken ct)
    {
        await taskListService.DeleteAsync(userId, taskListId, ct);
        return NoContent();
    }
    
    [HttpGet("{taskListId:guid}")]
    public async Task<IActionResult> GetById([FromHeader]Guid userId, Guid taskListId, CancellationToken ct)
    {
        var listResult = await taskListService.GetByIdAsync(userId, taskListId, ct);
        
        var list = listResult.Value;
        if (list is null)
            return NotFound();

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
        
        var paged = pagedResult.Value;

        var items = paged.Items
            .Select(x => new TaskListItemDto(x.Id.Value, x.Name.Value))
            .ToList();

        return Ok(new PagedResponse<TaskListItemDto>(items, paged.Total, paged.Page, paged.Size));
    }
    
    [HttpPost("{taskListId:guid}/users/{targetUserId:guid}")]
    public async Task<IActionResult> AddUser(
        [FromHeader]Guid userId,
        Guid taskListId,
        Guid addUserId,
        CancellationToken ct)
    {
        return NoContent();
    }
    
    [HttpGet("{taskListId:guid}/users")]
    public async Task<IActionResult> GetUsers(
        [FromHeader]Guid userId,
        Guid taskListId,
        CancellationToken ct)
    {
        return Ok();
    }
    
    [HttpDelete("{taskListId:guid}/users/{targetUserId:guid}")]
    public async Task<IActionResult> RemoveUser(
        [FromHeader]Guid userId,
        Guid taskListId,
        Guid removeUserId,
        CancellationToken ct)
    {
        return NoContent();
    }
}