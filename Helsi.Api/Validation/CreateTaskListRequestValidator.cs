using FluentValidation;
using Helsi.Api.Dto;

namespace Helsi.Api.Validation;

public class CreateTaskListRequestValidator: AbstractValidator<CreateTaskListRequest>
{
    public CreateTaskListRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(255).WithMessage("Title must be <= 255 characters");
    }
}