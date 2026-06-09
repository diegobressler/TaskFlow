namespace TaskFlow.Services.Tasks.Delete
{
    public interface IDeleteTaskService
    {
        void Execute(Guid id);
    }
}
