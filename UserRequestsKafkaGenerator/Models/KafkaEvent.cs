using System.Text.Json.Serialization;

namespace UserRequestsKafkaGenerator.Models;

public record KafkaEvent
{
    [JsonPropertyName("user_id")]
    public int UserId {get; }
    
    [JsonPropertyName("endpoint")]
    public string Endpoint {get; }
    
    public KafkaEvent(int userId, string endpoint)
    {
        UserId = userId;
        Endpoint = endpoint;
    }
}