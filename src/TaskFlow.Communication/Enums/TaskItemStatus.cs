using System.Text.Json.Serialization;

namespace TaskFlow.Communication.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum TaskItemStatus
    {
        Pending = 1,
        InProgress = 2,
        Completed = 3,
    }
}
