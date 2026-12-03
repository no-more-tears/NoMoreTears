using NoMoreTears.Shared.Domain;

namespace NoMoreTears.Modules.Dispatch.Domain.Exceptions;

/// <summary>
///     Thrown when the work schedule of a master is invalid.
/// </summary>
public sealed class InvalidWorkScheduleException(string message)
    : DomainException(message);