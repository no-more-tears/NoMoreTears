using NoMoreTears.Shared.Domain;

namespace NoMoreTears.Modules.Trust.Domain.Exceptions;

/// <summary>
///     The uploaded file belongs to another user, is already attached or is too old to be attached.
/// </summary>
public sealed class EvidenceUploadNotAvailableException(Guid uploadId)
    : DomainException($"Evidence file '{uploadId}' is not available.");