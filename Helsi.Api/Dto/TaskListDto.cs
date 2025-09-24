namespace Helsi.Api.Dto;

public sealed record TaskListDto(Guid Id, string TaskListName, Guid OwnerId);