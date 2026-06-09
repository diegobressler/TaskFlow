using FluentValidation;
using TaskFlow.Communication.Requests;
using TaskFlow.Exception;

namespace TaskFlow.Services.Tasks
{
    public class CreateTaskValidator : AbstractValidator<RequestTaskJson>
    {
        public CreateTaskValidator()
        {
            Include(new TaskValidator());

            RuleFor(task => task.DueDate)
                .GreaterThan(DateTime.UtcNow).WithMessage(ResourceErrorMessages.DUE_DATE_CANNOT_BE_IN_PAST);
        }
    }
}
