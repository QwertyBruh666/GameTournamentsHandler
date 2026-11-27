using Application.BusinessLogic.Tournaments.Commands;
using Application.Contracts;
using Application.Exceptions;
using Domain.Entities;
using MediatR;

namespace Application.BusinessLogic.Tournaments.EventHandlers;

public class UpdateTournamentStatusCommandHandler(IAppDbContext appDbContext, ICurrentUser currUser, IAccessService<Tournament> auth) : IRequestHandler<UpdateTournamentStatusCommand>
{
    public async Task Handle(UpdateTournamentStatusCommand request, CancellationToken cancellationToken)
    {
        Tournament tournament = await auth.GetAuthorizedAsync(request.TournamentId, currUser.UserId, cancellationToken);
        if (request.NewStatus - tournament.Status != 1)
            throw new ConflictException("Wrong status transition");
        tournament.Status = request.NewStatus;
        await appDbContext.SaveChangesAsync(cancellationToken);
    }
}