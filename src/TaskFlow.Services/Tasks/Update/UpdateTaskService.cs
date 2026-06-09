using TaskFlow.Communication.Requests;
using TaskFlow.Communication.Responses;
using TaskFlow.Domain.Repositories;
using TaskFlow.Exception;
using TaskFlow.Exception.ExceptionsBase;

namespace TaskFlow.Services.Tasks.Update
{
    public class UpdateTaskService : IUpdateTaskService
    {
        private readonly ITaskRepository _repository;

        public UpdateTaskService(ITaskRepository repository)
        {
            _repository = repository;
        }

        public ResponseTaskJson Execute(Guid id, RequestTaskJson request)
        {
            TaskValidationHelper.Validate(request);

            var task = _repository.GetById(id);

            if (task is null)
            {
                throw new NotFoundException(ResourceErrorMessages.TASK_NOT_FOUND);
            }

            task.Name = request.Name;
            task.Description = request.Description;
            task.Priority = request.Priority;
            task.DueDate = request.DueDate;
            task.Status = request.Status;

            _repository.Update(task);

            return new ResponseTaskJson
            {
                Id = task.Id,
                Name = task.Name,
                Description = task.Description,
                Priority = task.Priority,
                DueDate = task.DueDate,
                Status = task.Status,
            };
        }
    }
}
