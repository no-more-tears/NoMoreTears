using NoMoreTears.Shared.Domain;

namespace NoMoreTears.Modules.Trust.Domain.Exceptions;

/// <summary>
///     Thrown when an arbiter decides an incident taken into review by another arbiter.
/// </summary>
public sealed class ArbiterMismatchException()
    : DomainException("Only the arbiter who took the incident into review can decide it.");
