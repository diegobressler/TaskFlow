namespace TaskFlow.Exception.ExceptionsBase
{
    public class NotFoundException : TaskFlowException
    {
        public NotFoundException(string message) : base(message)
        {
        }
    }
}
