using Velake.Core;
using Velake.Extensions;

namespace Velake;

internal sealed class DefaultCurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    public string Id { get; } = accessor.HttpContext?.User.GetUserId() ?? throw new UnauthorizedAccessException("An HTTP request is required.");
}
