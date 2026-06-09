using TaskFlow.Communication.Requests;
using TaskFlow.Exception.ExceptionsBase;

namespace TaskFlow.Services.Tasks
{
    public static class TaskValidationHelper
    {
        public static void Validate(RequestTaskJson request)
        {
            var result = new TaskValidator().Validate(request);

            if (result.IsValid == false)
            {
                var errorMessages = result.Errors.Select(error => error.ErrorMessage).ToList();
                throw new ErrorOnValidationException(errorMessages);
            }
        }

        public static void ValidateForCreate(RequestTaskJson request)
        {
            var result = new CreateTaskValidator().Validate(request);

            if (result.IsValid == false)
            {
                var errorMessages = result.Errors.Select(error => error.ErrorMessage).ToList();
                throw new ErrorOnValidationException(errorMessages);
            }
        }
    }
}
