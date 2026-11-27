using Application.BusinessLogic.Tournaments.Commands;
using Application.BusinessLogic.Tournaments.Dtos;
using Application.BusinessLogic.Tournaments.Events;
using Application.Contracts;
using Application.Exceptions;
using Domain.Entities;
using Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.BusinessLogic.Tournaments.EventHandlers;

public class CreateTournamentCommandHandler(IAppDbContext appDbContext, ICurrentUser currUser, IPublisher publisher) : IRequestHandler<CreateTournamentCommand, Guid>
{
    public async Task<Guid> Handle(CreateTournamentCommand request, CancellationToken cancellationToken)
    {
        CreateTournamentDto tournamentDto = request.Tournament;
        
        if (currUser.Role != UserRole.Admin || currUser.Role != UserRole.Organizer)
            throw new ForbiddenException("You don't have enough rights");
        
        var tournament = new Tournament
        {
            OrganizerId = currUser.UserId, 
            Name = tournamentDto.Name, 
            Description = tournamentDto.Description, 
            GameId = tournamentDto.GameId, 
            RegistrationOpensAt = tournamentDto.RegistrationOpensAt, 
            RegistrationClosesAt = tournamentDto.RegistrationClosesAt, 
            StartsAt = tournamentDto.StartsAt, 
            EndsAt = tournamentDto.EndsAt,
            ParticipantsCount = tournamentDto.ParticipantsCount
        };

        await publisher.Publish(new TournamentParticipantCountUpdatedEvent(tournament), cancellationToken);
        await appDbContext.Tournaments.AddAsync(tournament, cancellationToken);
        await appDbContext.SaveChangesAsync(cancellationToken);
        
        return tournament.Id;
    }
}