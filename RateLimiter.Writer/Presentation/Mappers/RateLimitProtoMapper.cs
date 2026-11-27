using Riok.Mapperly.Abstractions;
using RateLimiter.Writer.Domain.Models;

namespace RateLimiter.Writer.Presentation.Mappers;

[Mapper]
public partial class RateLimitProtoMapper
{
    public partial RateLimit ToDomain(CreateLimitRequest request);
    public partial RateLimit ToDomain(UpdateLimitRequest request);

    public partial CreateLimitResponse ToCreateResponse(RateLimit limit);
    public partial UpdateLimitResponse ToUpdateResponse(RateLimit limit);
}