using System.Globalization;
using Grpc.Core;
using Grpc.Core.Interceptors;
using UserService.Presentation.Exceptions;

namespace UserService.Presentation.Interceptors;

public class UserIdInterceptor : Interceptor
{
    public override async Task<TResponse> UnaryServerHandler<TRequest, TResponse>(
        TRequest request,
        ServerCallContext context,
        UnaryServerMethod<TRequest, TResponse> continuation)
    {
        var userId = context.RequestHeaders.GetValue("user_id")?.Trim();

        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new MissingUserIdException();
        }

        if (!int.TryParse(userId, NumberStyles.None, CultureInfo.InvariantCulture, out var parsedUserId)
            || parsedUserId <= 0
            || parsedUserId.ToString(CultureInfo.InvariantCulture) != userId)
        {
            throw new InvalidUserIdException();
        }

        context.UserState["UserId"] = userId;

        return await continuation(request, context);
    }
}