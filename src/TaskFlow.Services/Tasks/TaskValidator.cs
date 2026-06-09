using FluentValidation;
using TaskFlow.Communication.Requests;
using TaskFlow.Exception;

namespace TaskFlow.Services.Tasks
{
    public class TaskValidator : AbstractValidator<RequestTaskJson>
    {
        public TaskValidator()
        {
            RuleFor(task => task.Name)
                .NotEmpty().WithMessage(ResourceErrorMessages.NAME_REQUIRED)
                .MaximumLength(100).WithMessage(ResourceErrorMessages.NAME_MAX_LENGTH);

            RuleFor(task => task.Description)
                .MaximumLength(500).WithMessage(ResourceErrorMessages.DESCRIPTION_MAX_LENGTH)
                .When(task => string.IsNullOrWhiteSpace(task.Description) == false);

            RuleFor(task => task.Priority)
                .IsInEnum().WithMessage(ResourceErrorMessages.PRIORITY_INVALID);

            RuleFor(task => task.Status)
                .IsInEnum().WithMessage(ResourceErrorMessages.STATUS_INVALID);
        }
    }
}
