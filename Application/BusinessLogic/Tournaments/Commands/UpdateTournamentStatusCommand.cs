using Application.Contracts;
using Domain.Enums;
using MediatR;

namespace Application.BusinessLogic.Tournaments.Commands;

public record UpdateTournamentStatusCommand(Guid UserId, Guid TournamentId, TournamentStatus NewStatus) : IRequest, ICacheInvalidator
{
    public string GetCacheKey() => $"users:{UserId}:tournaments";
}