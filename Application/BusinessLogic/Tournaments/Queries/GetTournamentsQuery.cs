using System.Text.Json;
using Application.BusinessLogic.Tournaments.Criteria;
using Application.BusinessLogic.Tournaments.Dtos;
using Application.Contracts;
using MediatR;

namespace Application.BusinessLogic.Tournaments.Queries;

public record GetTournamentsQuery(TournamentFilter Filter) : IRequest<List<TournamentDto>>, ICacheable
{
    public string CacheKey => Filter.IsEmpty ? "tournaments" : "";
    public TimeSpan CacheDuration { get; } = TimeSpan.FromMinutes(5);
}