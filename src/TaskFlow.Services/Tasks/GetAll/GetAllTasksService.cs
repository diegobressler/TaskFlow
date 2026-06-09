using TaskFlow.Communication.Responses;
using TaskFlow.Domain.Repositories;

namespace TaskFlow.Services.Tasks.GetAll
{
    public class GetAllTasksService : IGetAllTasksService
    {
        private readonly ITaskRepository _repository;

        public GetAllTasksService(ITaskRepository repository)
        {
            _repository = repository;
        }

        public ResponseTasksJson Execute()
        {
            var tasks = _repository.GetAll();

            return new ResponseTasksJson
            {
                Tasks = tasks.Select(task => new ResponseShortTaskJson
                {
                    Id = task.Id,
                    Name = task.Name,
                    Priority = task.Priority,
                    DueDate = task.DueDate,
                    Status = task.Status,
                }).ToList(),
            };
        }
    }
}
