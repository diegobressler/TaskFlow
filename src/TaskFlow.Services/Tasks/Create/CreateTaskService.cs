using TaskFlow.Communication.Requests;
using TaskFlow.Communication.Responses;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Repositories;

namespace TaskFlow.Services.Tasks.Create
{
    public class CreateTaskService : ICreateTaskService
    {
        private readonly ITaskRepository _repository;

        public CreateTaskService(ITaskRepository repository)
        {
            _repository = repository;
        }

        public ResponseRegisteredTaskJson Execute(RequestTaskJson request)
        {
            TaskValidationHelper.ValidateForCreate(request);

            var task = new TaskItem
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Description = request.Description,
                Priority = request.Priority,
                DueDate = request.DueDate,
                Status = request.Status,
            };

            _repository.Add(task);

            return new ResponseRegisteredTaskJson { Id = task.Id };
        }
    }
}
