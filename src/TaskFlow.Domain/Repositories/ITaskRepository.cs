using TaskFlow.Domain.Entities;

namespace TaskFlow.Domain.Repositories
{
    public interface ITaskRepository
    {
        void Add(TaskItem task);
        List<TaskItem> GetAll();
        TaskItem? GetById(Guid id);
        void Update(TaskItem task);
        void Delete(Guid id);
    }
}
