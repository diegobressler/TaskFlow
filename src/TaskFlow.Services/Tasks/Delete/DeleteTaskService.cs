using TaskFlow.Domain.Repositories;
using TaskFlow.Exception;
using TaskFlow.Exception.ExceptionsBase;

namespace TaskFlow.Services.Tasks.Delete
{
    public class DeleteTaskService : IDeleteTaskService
    {
        private readonly ITaskRepository _repository;

        public DeleteTaskService(ITaskRepository repository)
        {
            _repository = repository;
        }

        public void Execute(Guid id)
        {
            var task = _repository.GetById(id);

            if (task is null)
            {
                throw new NotFoundException(ResourceErrorMessages.TASK_NOT_FOUND);
            }

            _repository.Delete(id);
        }
    }
}
