namespace NoMoreTears.Modules.Requests.Applications.Handlers.Commands.LiftClientRestriction;

/// <summary>
///     Lifts a publication restriction of a client. Sent by the Requests consumers.
///     The client and the kind let the lifting be recorded when it arrives before the restriction itself.
/// </summary>
public sealed record LiftClientRestrictionCommand(
    Guid RestrictionId,
    Guid ClientId,
    string Kind,
    DateTimeOffset LiftedAt) : ICommand;