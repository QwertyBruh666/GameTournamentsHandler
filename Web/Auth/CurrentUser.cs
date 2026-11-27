using System.Security.Claims;
using Application.Contracts;
using Domain.Enums;

namespace Web.Auth;

public class CurrentUser : ICurrentUser
{
    public Guid UserId { get; }
    public UserRole Role { get; }

    public CurrentUser(IHttpContextAccessor accessor)
    {
        UserId = Guid.Parse(accessor.HttpContext?.User.FindFirst(c => c.Type == ClaimTypes.Name)?.Value ?? "");
        Role = Enum.Parse<UserRole>(accessor.HttpContext?.User.FindFirst(c => c.Type == ClaimTypes.Role)!.Value ?? "", true) ;
    }
}