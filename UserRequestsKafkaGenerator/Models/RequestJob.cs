namespace UserRequestsKafkaGenerator.Models;

public class RequestJob
{
    public int UserId { get; }
    public string Endpoint { get; set; }
    public int Rpm { get; set; }
    public CancellationTokenSource Cts { get; } = new();

    public RequestJob(int userId, string endpoint, int rpm)
    {
        UserId = userId;
        Endpoint = endpoint;
        Rpm = rpm;
    }
}
