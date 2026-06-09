using System.Text.Json.Serialization;

namespace TaskFlow.Communication.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum TaskPriority
    {
        High = 1,
        Medium = 2,
        Low = 3,
    }
}
