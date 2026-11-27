using Application.BusinessLogic.Tournaments.Commands;
using Application.BusinessLogic.Tournaments.Dtos;
using Application.BusinessLogic.Tournaments.Events;
using Application.Contracts;
using Application.Exceptions;
using Domain.Entities;
using Domain.Enums;
using MediatR;

namespace Application.BusinessLogic.Tournaments.EventHandlers;

public class UpdateTournamentCommandHandler(IAppDbContext appDbContext, ICurrentUser currUser, IAccessService<Tournament> auth, IPublisher publisher) : IRequestHandler<UpdateTournamentCommand>
{
    public async Task Handle(UpdateTournamentCommand request, CancellationToken cancellationToken)
    {
        UpdatedTournamentDto updated = request.Tournament;

        Tournament tournament =
            await auth.GetAuthorizedAsync(request.TournamentId, currUser.UserId, cancellationToken);

       if(tournament.Status > TournamentStatus.Ready)
           throw new ConflictException($"Cannot update tournament while it is in progress or finished");

        tournament.Description = updated.Description ?? tournament.Description;
        tournament.GameId = updated.GameId ?? tournament.GameId;
        tournament.Name = updated.Name ?? tournament.Name;
        tournament.StartsAt = updated.StartsAt ?? tournament.StartsAt;
        tournament.EndsAt = updated.EndsAt ?? tournament.EndsAt;
        tournament.RegistrationClosesAt = updated.RegistrationClosesAt ?? tournament.RegistrationClosesAt;
        tournament.RegistrationOpensAt = updated.RegistrationOpensAt ?? tournament.RegistrationOpensAt;

        if (updated.ParticipantsCount != null && tournament.ParticipantsCount != updated.ParticipantsCount)
        {
            tournament.ParticipantsCount = updated.ParticipantsCount.Value;
            await appDbContext.Tournaments.Entry(tournament).Collection(t => t.Matches!)
                .LoadAsync(cancellationToken);
            appDbContext.Matches.RemoveRange(tournament.Matches!);
            await publisher.Publish(new TournamentParticipantCountUpdatedEvent(tournament), cancellationToken);
            await appDbContext.Matches.AddRangeAsync(tournament.Matches!, cancellationToken);
        }

        await appDbContext.SaveChangesAsync(cancellationToken);
    }
}