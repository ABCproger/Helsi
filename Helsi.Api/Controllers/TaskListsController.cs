using Helsi.Api.Controllers.Base;
using Helsi.Api.Dto;
using Helsi.Application.Abstractions;
using Helsi.Shared;
using Microsoft.AspNetCore.Mvc;

namespace Helsi.Api.Controllers;

[ApiController]
[Route("tasklists")]
public class TaskListsController(ITaskListService taskListService) : BaseController
{
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromHeader]Guid userId,
        [FromBody] CreateTaskListRequest request,
        CancellationToken ct)
    {
        var result = await taskListService.CreateAsync(userId, request.Name, ct);

        if (result.IsFailure)
        {
            return HandleFailResult(result);
        }

        return CreatedAtAction(
            nameof(GetById),
            new { taskListId = result.Value }, 
            new { id = result.Value } 
        );
    }
    
    [HttpPut("{taskListId:guid}")]
    public async Task<IActionResult> Update(
        [FromHeader]Guid userId,
        Guid taskListId,
        [FromBody] UpdateTaskListRequest request,
        CancellationToken ct)
    {
        var result = await taskListService.UpdateAsync(userId, taskListId, request.Name, ct);
        if (result.IsFailure)
        {
            return HandleFailResult(result);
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
            return HandleFailResult(result);
        }
        return NoContent();
    }
    
    [HttpGet("{taskListId:guid}")]
    public async Task<IActionResult> GetById([FromHeader]Guid userId, Guid taskListId, CancellationToken ct)
    {
        var result = await taskListService.GetByIdAsync(userId, taskListId, ct);

        if (result.IsFailure)
        {
            return HandleFailResult(result);
        }
        
        var list = result.Value;
        return Ok(new TaskListDto(list.Id.Value, list.Name.Value, list.OwnerId.Value));
    }
    
    [HttpGet]
    public async Task<IActionResult> Get(
        [FromHeader]Guid userId,
        [FromQuery] int page = 1,
        [FromQuery] int size = 20,
        CancellationToken ct = default)
    {
        var result = await taskListService.GetPagedAsync(userId, page, size, ct);
        if (result.IsFailure)
        {
            return HandleFailResult(result);
        }

        var items = result.Value.Items
            .Select(x => new TaskListItemDto(x.Id.Value, x.Name.Value))
            .ToList();

        return Ok(new PagedResponse<TaskListItemDto>(items, result.Value.Total, result.Value.Page, result.Value.Size));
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
            return HandleFailResult(result);
        }
        return NoContent();
    }
    
    [HttpGet("{taskListId:guid}/users")]
    public async Task<IActionResult> GetUsers(
        [FromHeader]Guid userId,
        Guid taskListId,
        CancellationToken ct)
    {
        var result = await taskListService.GetUsersAsync(userId, taskListId, ct);

        if (result.IsFailure)
        {
            return HandleFailResult(result);
        }
        
        return Ok(new TaskListSharedUsersDto(result.Value));
    }
    
    [HttpDelete("{taskListId:guid}/users/{removeUserId:guid}")]
    public async Task<IActionResult> RemoveUser(
        [FromHeader]Guid userId,
        Guid taskListId,
        Guid removeUserId,
        CancellationToken ct)
    {
        var result = await taskListService.RemoveUserAsync(userId, taskListId, removeUserId, ct);
        if (result.IsFailure)
        {
            return HandleFailResult(result);
        }
        return NoContent();
    }
}