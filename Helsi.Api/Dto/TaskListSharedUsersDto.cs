using Helsi.Domain.TaskLists;
using Helsi.Domain.ValueObjects;

namespace Helsi.Api.Dto;

public record TaskListSharedUsersDto(SharedUserCollection Users);