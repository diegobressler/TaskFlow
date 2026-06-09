using System.Text.Json.Serialization;

namespace TaskFlow.Communication.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum TaskStatus
    {
        Pending = 1,
        InProgress = 2,
        Completed = 3,
    }
}
