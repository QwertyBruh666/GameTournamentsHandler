using Application.BusinessLogic.Tournaments.Dtos;
using Application.Contracts;
using MediatR;

namespace Application.BusinessLogic.Tournaments.Commands;

public record UpdateTournamentCommand(Guid UserId, Guid TournamentId,  UpdatedTournamentDto Tournament) : IRequest, ICacheInvalidator
{
    public string GetCacheKey() => $"users:{UserId}:tournaments";
}