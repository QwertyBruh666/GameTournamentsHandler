using Application.BusinessLogic.Matches.Dtos;
using Application.Contracts;
using MediatR;

namespace Application.BusinessLogic.Matches.Queries;

public record GetMatchQuery(Guid MatchId) : IRequest<MatchDto>, ICacheable
{
    public TimeSpan CacheDuration { get; } = TimeSpan.FromMinutes(5);
    public string CacheKey { get; } = $"matches:{MatchId}";
}