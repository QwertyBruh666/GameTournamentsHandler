using Application.BusinessLogic.Tournaments.Dtos;
using Application.Contracts;
using MediatR;

namespace Application.BusinessLogic.Tournaments.Queries;

public record GetUserTournamentsQuery(Guid UserId) : IRequest<List<TournamentDto>>, ICacheable
{
    public string CacheKey { get; } = $"users:{UserId}:tournaments";
    public TimeSpan CacheDuration { get; } = TimeSpan.FromMinutes(5);
}