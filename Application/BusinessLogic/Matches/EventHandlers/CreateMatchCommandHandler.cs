using Application.BusinessLogic.Matches.Commands;
using Application.BusinessLogic.Matches.Dtos;
using Application.Contracts;
using Application.Exceptions;
using Domain.Entities;
using Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.BusinessLogic.Matches.EventHandlers;

public class CreateMatchCommandHandler(IAppDbContext appDbContext, ICurrentUser currUser) : IRequestHandler<CreateMatchCommand, Guid>
{
    public async Task<Guid> Handle(CreateMatchCommand request, CancellationToken cancellationToken)
    {
        CreateMatchDto matchDto = request.Match;
        Tournament tour = await  appDbContext.Tournaments.FindAsync(request.TournamentId, cancellationToken) ?? throw new NotFoundException("Tournament not found");
        
        if (tour.OrganizerId != currUser.UserId && currUser.Role != UserRole.Admin)
            throw new ForbiddenException("You dont have enough rights");

        var match = await appDbContext.Matches
            .FirstOrDefaultAsync(
                m => 
                    m.TournamentId == request.TournamentId && 
                    m.Round == request.Match.Round &&
                    m.Position == request.Match.Position, cancellationToken) ?? throw new NotFoundException("Match not found");
        
        match.ScheduleStartsAt = matchDto.StartsAt;
        match.ScheduleEndsAt = matchDto.EndsAt;
        match.Participant1Id = matchDto.Team1Id;
        match.Participant2Id = matchDto.Team2Id;
        
        await appDbContext.SaveChangesAsync(cancellationToken);
        
        return match.Id;
    }
}