using Application.BusinessLogic.Auth.Commands;
using Application.Contracts;
using Application.Exceptions;
using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using MediatR;

namespace Application.BusinessLogic.Auth.EventHandlers;

public class RefreshTokensCommandHandler(IAppDbContext appDbContext, IAuthTokensHandler tokensHandler) : IRequestHandler<RefreshTokensCommand, Dictionary<string, string>>
{
    public async Task<Dictionary<string, string>> Handle(RefreshTokensCommand request, CancellationToken cancellationToken)
    {
        _ = request.RefreshToken ?? throw new NotFoundException("Refresh token doesn't exist");
        
        bool isValid = await tokensHandler.ValidateTokenAsync(request.RefreshToken);
        
        if (!isValid)
            throw new ConflictException("Refresh token doesn't valid");

        var tokenFromDb = await appDbContext.AuthTokens.FirstOrDefaultAsync(t => t.Jti == tokensHandler.GetClaim("Authentication"), cancellationToken) 
                          ?? throw new Exception("Refresh token doesn't exist");
        
        await appDbContext.AuthTokens.Entry(tokenFromDb).Reference(t => t.User).LoadAsync(cancellationToken);
        _ = tokenFromDb.User ?? throw new Exception("User doesn't exist");
        
        var tokens = tokensHandler.CreateTokens(tokenFromDb.UserId, tokenFromDb.User.UserRole, out string refreshJti);

        tokenFromDb.Jti = refreshJti;
        await appDbContext.SaveChangesAsync(cancellationToken);
        return tokens;
    }
}