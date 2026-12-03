namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Commands.PlanDistribution;

/// <summary>
///     Plans the distribution of a published or republished request. Sent by the Dispatch consumers.
/// </summary>
public sealed record PlanDistributionCommand(
    Guid RequestId,
    int PublicationNumber,
    Guid CategoryId,
    double Latitude,
    double Longitude,
    DateTimeOffset PublishedAt,
    DateTimeOffset AcceptanceDeadline) : ICommand;