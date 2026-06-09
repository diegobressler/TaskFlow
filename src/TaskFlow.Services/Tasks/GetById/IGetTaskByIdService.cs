using TaskFlow.Communication.Responses;

namespace TaskFlow.Services.Tasks.GetById
{
    public interface IGetTaskByIdService
    {
        ResponseTaskJson Execute(Guid id);
    }
}
