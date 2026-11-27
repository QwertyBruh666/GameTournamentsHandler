using Domain.Enums;

namespace Application.Contracts;

public interface IAuthTokensHandler
{
    Dictionary<string, string> CreateTokens(Guid userId, UserRole role, out string jti);
    Task<bool> ValidateTokenAsync(string token);
    string? GetClaim(string claimType);
}