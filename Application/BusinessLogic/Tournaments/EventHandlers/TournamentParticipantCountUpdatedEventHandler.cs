using Application.BusinessLogic.Tournaments.Events;
using Domain.Entities;
using MediatR;

namespace Application.BusinessLogic.Tournaments.EventHandlers;

public class TournamentParticipantCountUpdatedEventHandler : INotificationHandler<TournamentParticipantCountUpdatedEvent>
{
    private void CreateMatchGrid(Guid tournamentId, Match match, int currRound, List<Match> matches)
    {
        if(currRound <= 0)
            return;
        
        match.TournamentId = tournamentId;
        match.Round = currRound;
        
        matches.Add(match);
        
        Match daughterMatch1 = new Match
        {
            TournamentId = tournamentId,
            NextMatchId =  match.Id,
        };
        Match daughterMatch2 = new Match
        {
            TournamentId = tournamentId,
            NextMatchId =  match.Id,
        };
        
        CreateMatchGrid(tournamentId, daughterMatch1, currRound - 1, matches);
        CreateMatchGrid(tournamentId, daughterMatch2, currRound - 1, matches);
    }

    private void SetPositions(List<Match> matches, int roundCount)
    {
        List<int> currPossesInRound = Enumerable.Repeat(1, roundCount).ToList();
        foreach (var match in matches)
        {
            match.Position = currPossesInRound[match.Round!.Value - 1];
            currPossesInRound[match.Round!.Value - 1] += 1;
        }
    }
    
    public Task Handle(TournamentParticipantCountUpdatedEvent request, CancellationToken cancellationToken)
    {
        Tournament tournament = request.Tournament;
        
        int nextPowerOfTwo = 2;
        while(nextPowerOfTwo < Math.Ceiling((double)tournament.ParticipantsCount / 2))
            nextPowerOfTwo *= 2;
        
        int roundCount = (int)Math.Log2(nextPowerOfTwo) + 1;
        tournament.Matches = [];

        Match finalMatch = new Match();
        CreateMatchGrid(tournament.Id, finalMatch, roundCount, tournament.Matches);
        SetPositions(tournament.Matches, roundCount);
        return Task.CompletedTask;
    }
}