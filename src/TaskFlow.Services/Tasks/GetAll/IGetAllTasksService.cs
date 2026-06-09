using TaskFlow.Communication.Responses;

namespace TaskFlow.Services.Tasks.GetAll
{
    public interface IGetAllTasksService
    {
        ResponseTasksJson Execute();
    }
}
