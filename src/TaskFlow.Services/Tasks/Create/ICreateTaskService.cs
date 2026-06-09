using TaskFlow.Communication.Requests;
using TaskFlow.Communication.Responses;

namespace TaskFlow.Services.Tasks.Create
{
    public interface ICreateTaskService
    {
        ResponseRegisteredTaskJson Execute(RequestTaskJson request);
    }
}
