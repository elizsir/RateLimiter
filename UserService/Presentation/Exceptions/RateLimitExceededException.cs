namespace UserService.Presentation.Exceptions;

public class RateLimitExceededException(string endpoint)
    : Exception($"The allowed number of requests per minute to endpoint '{endpoint}' has been exceeded");