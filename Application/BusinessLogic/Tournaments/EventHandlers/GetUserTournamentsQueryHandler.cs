using Application.BusinessLogic.Tournaments.Dtos;
using Application.BusinessLogic.Tournaments.Queries;
using Application.Contracts;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.BusinessLogic.Tournaments.EventHandlers;

public class GetUserTournamentsQueryHandler(IAppDbContext appDbContext) : IRequestHandler<GetUserTournamentsQuery, List<TournamentDto>>
{
    public async Task<List<TournamentDto>> Handle(GetUserTournamentsQuery request, CancellationToken cancellationToken)
    {
        return await appDbContext.Tournaments
            .Where(t => t.OrganizerId == request.UserId ||
                        t.Participants!.Any(p => p.Team!.Members!.Any(m => m.UserId == request.UserId)))
            .Select(t => 
                new TournamentDto(
                    t.Id,
                    t.Name,
                    t.Description,
                    new OrganizerDto(t.OrganizerId, t.Organizer!.UserName, t.Organizer.Email),
                    new TournamentGameDto(t.GameId,  t.Game!.Name),
                    t.WinnerId == null ? null : new TournamentWinnerDto(t.WinnerId.Value, t.Winner!.Team!.Name),
                    t.Status,
                    t.RegistrationOpensAt, t.RegistrationClosesAt,
                    t.StartsAt, t.EndsAt,
                    t.ParticipantsCount)).ToListAsync(cancellationToken);
    }
}