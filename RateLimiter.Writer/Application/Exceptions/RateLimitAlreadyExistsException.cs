namespace RateLimiter.Writer.Application.Exceptions;

public class RateLimitAlreadyExistsException() : Exception("RateLimit with this route already exists");