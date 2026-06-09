namespace TaskFlow.Exception.ExceptionsBase
{
    public class ErrorOnValidationException : TaskFlowException
    {
        public List<string> Errors { get; set; }

        public ErrorOnValidationException(List<string> errorMessages) : base(string.Empty)
        {
            Errors = errorMessages;
        }
    }
}
