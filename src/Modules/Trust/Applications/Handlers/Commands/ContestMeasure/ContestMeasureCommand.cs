using NoMoreTears.Modules.Trust.Applications.Handlers.Authorization;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.ContestMeasure;

/// <summary>
///     Subject contests a temporary measure.
/// </summary>
public sealed record ContestMeasureCommand(
    Guid UserId,
    Guid MeasureId,
    string Statement) : ICommand<MeasureResponse>, ITrustParticipantRequest;