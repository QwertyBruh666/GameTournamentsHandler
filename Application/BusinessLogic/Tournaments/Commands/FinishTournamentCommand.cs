using Application.Contracts;
using MediatR;

namespace Application.BusinessLogic.Tournaments.Commands;

public record FinishTournamentCommand(Guid UserId, Guid TournamentId) : IRequest, ICacheInvalidator
{
    public string GetCacheKey() => $"users:{UserId}:tournaments";
}