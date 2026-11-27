namespace RateLimiter.Reader.Application.Exceptions;

public sealed class RateLimitExceededException() : Exception("RPM limit exceeded");