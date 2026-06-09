using FluentValidation;
using TaskFlow.Communication.Requests;

namespace TaskFlow.Services.Tasks
{
    public class CreateTaskValidator : AbstractValidator<RequestTaskJson>
    {
        public CreateTaskValidator()
        {
            Include(new TaskValidator());

            RuleFor(task => task.DueDate)
                .GreaterThan(DateTime.UtcNow).WithMessage("Due date cannot be in the past!");
        }
    }
}
