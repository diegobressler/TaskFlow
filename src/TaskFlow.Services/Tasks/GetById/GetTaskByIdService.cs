using TaskFlow.Communication.Responses;
using TaskFlow.Domain.Repositories;
using TaskFlow.Exception;
using TaskFlow.Exception.ExceptionsBase;

namespace TaskFlow.Services.Tasks.GetById
{
    public class GetTaskByIdService : IGetTaskByIdService
    {
        private readonly ITaskRepository _repository;

        public GetTaskByIdService(ITaskRepository repository)
        {
            _repository = repository;
        }

        public ResponseTaskJson Execute(Guid id)
        {
            var task = _repository.GetById(id);

            if (task is null)
            {
                throw new NotFoundException(ResourceErrorMessages.TASK_NOT_FOUND);
            }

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
