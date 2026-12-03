using NoMoreTears.Shared.Domain;

namespace NoMoreTears.Modules.Dispatch.Domain.Exceptions;

/// <summary>
///     Thrown when coordinates or the service area of a master are invalid.
/// </summary>
public sealed class InvalidServiceAreaException(string message)
    : DomainException(message);