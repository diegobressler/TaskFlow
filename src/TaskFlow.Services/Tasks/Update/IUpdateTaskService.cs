using TaskFlow.Communication.Requests;
using TaskFlow.Communication.Responses;

namespace TaskFlow.Services.Tasks.Update
{
    public interface IUpdateTaskService
    {
        ResponseTaskJson Execute(Guid id, RequestTaskJson request);
    }
}
