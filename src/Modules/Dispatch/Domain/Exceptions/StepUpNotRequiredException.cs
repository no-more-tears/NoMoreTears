using NoMoreTears.Shared.Domain;

namespace NoMoreTears.Modules.Dispatch.Domain.Exceptions;

/// <summary>
///     Thrown when the step-up verification is confirmed for a master who is not suspected of automation.
/// </summary>
public sealed class StepUpNotRequiredException()
    : DomainException("The master is not waiting for a step-up verification.");