using FluentValidation;
using TaskFlow.Communication.Requests;

namespace TaskFlow.Services.Tasks
{
    public class TaskValidator : AbstractValidator<RequestTaskJson>
    {
        public TaskValidator()
        {
            RuleFor(task => task.Name)
                .NotEmpty().WithMessage("Name is required!")
                .MaximumLength(100).WithMessage("Name must have a maximum of 100 characters!");

            RuleFor(task => task.Description)
                .MaximumLength(500).WithMessage("Description must have a maximum of 500 characters!")
                .When(task => string.IsNullOrWhiteSpace(task.Description) == false);

            RuleFor(task => task.Priority)
                .IsInEnum().WithMessage("Priority must be high, medium or low!");

            RuleFor(task => task.Status)
                .IsInEnum().WithMessage("Status must be pending, inProgress or completed!");
        }
    }
}
