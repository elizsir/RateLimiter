using System.Text.Json.Serialization;

namespace RateLimiter.Reader.Domain.Models;

public record UserRequest
{
    [JsonPropertyName("user_id")]
    public int UserId { get; }

    [JsonPropertyName("endpoint")]
    public string Endpoint { get; }

    public UserRequest(int userId, string endpoint)
    {
        UserId = userId;
        Endpoint = endpoint;
    }
}
