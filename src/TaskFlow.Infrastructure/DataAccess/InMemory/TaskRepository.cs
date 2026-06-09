using System.Collections.Concurrent;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Repositories;

namespace TaskFlow.Infrastructure.DataAccess.InMemory
{
    public class TaskRepository : ITaskRepository
    {
        private readonly ConcurrentDictionary<Guid, TaskItem> _tasks = new();

        public void Add(TaskItem task)
        {
            _tasks.TryAdd(task.Id, task);
        }

        public List<TaskItem> GetAll()
        {
            return _tasks.Values.ToList();
        }

        public TaskItem? GetById(Guid id)
        {
            _tasks.TryGetValue(id, out var task);
            return task;
        }

        public void Update(TaskItem task)
        {
            _tasks[task.Id] = task;
        }

        public void Delete(Guid id)
        {
            _tasks.TryRemove(id, out _);
        }
    }
}
