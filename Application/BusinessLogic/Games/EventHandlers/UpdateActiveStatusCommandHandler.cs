using Application.BusinessLogic.Games.Commands;
using Application.Contracts;
using Application.Exceptions;
using Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.BusinessLogic.Games.EventHandlers;

public class UpdateActiveStatusCommandHandler(IAppDbContext appDbContext, ICurrentUser currUser) : IRequestHandler<UpdateActiveStatusCommand>
{
    public async Task Handle(UpdateActiveStatusCommand request, CancellationToken cancellationToken)
    {
        var gameInfo = await appDbContext.Games.FindAsync(request.GameId, cancellationToken) 
                       ?? throw new NotFoundException("Game not found");
        
        if (currUser.Role != UserRole.Admin)
            throw new ForbiddenException("You don't have enough rights");
        
        gameInfo.IsActive = request.IsActive;
        await appDbContext.SaveChangesAsync(cancellationToken);
    }
}