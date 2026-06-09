using TaskFlow.Communication.Enums;

namespace TaskFlow.Communication.Responses
{
    public class ResponseShortTaskJson
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public TaskPriority Priority { get; set; }
        public DateTime DueDate { get; set; }
        public TaskStatus Status { get; set; }
    }
}
