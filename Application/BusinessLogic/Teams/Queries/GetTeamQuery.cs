using Application.BusinessLogic.Teams.Dtos;
using Application.Contracts;
using MediatR;

namespace Application.BusinessLogic.Teams.Queries;

public record GetTeamQuery(Guid TeamId) : IRequest<TeamDto>, ICacheable
{
    public string CacheKey { get; } = $"teams:{TeamId}";
    public TimeSpan CacheDuration { get; } = TimeSpan.FromMinutes(5);
}