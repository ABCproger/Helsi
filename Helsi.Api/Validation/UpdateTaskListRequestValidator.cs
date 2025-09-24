using FluentValidation;
using Helsi.Api.Dto;

namespace Helsi.Api.Validation;

public class UpdateTaskListRequestValidator: AbstractValidator<UpdateTaskListRequest>
{
public  UpdateTaskListRequestValidator()
{
    RuleFor(x => x.Name)
        .NotEmpty().WithMessage("Name is required")
        .MaximumLength(255).WithMessage("Title must be <= 255 characters");
}
}