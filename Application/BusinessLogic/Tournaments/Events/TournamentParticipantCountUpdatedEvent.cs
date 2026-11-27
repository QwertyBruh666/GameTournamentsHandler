using Domain.Entities;
using MediatR;

namespace Application.BusinessLogic.Tournaments.Events;

public record TournamentParticipantCountUpdatedEvent(Tournament Tournament) : INotification;