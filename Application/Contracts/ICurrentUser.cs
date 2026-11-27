using Domain.Enums;

namespace Application.Contracts;

public interface ICurrentUser
{
    Guid UserId { get; }
    UserRole Role { get; }
}