using TaskFlow.Communication.Enums;

namespace TaskFlow.Communication.Requests
{
    public class RequestTaskJson
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public TaskPriority Priority { get; set; }
        public DateTime DueDate { get; set; }
        public TaskItemStatus Status { get; set; }
    }
}
