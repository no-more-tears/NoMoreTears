using NoMoreTears.Shared.Domain;

namespace NoMoreTears.Modules.Requests.Domain.Exceptions;

/// <summary>
///     Thrown when a client reports a no-show after the assigned master marked the request as done.
/// </summary>
public sealed class NoShowAfterCompletionException()
    : DomainException("A no-show cannot be reported after the master marked the request as done.");
