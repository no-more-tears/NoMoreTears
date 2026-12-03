using NoMoreTears.Shared.Domain;

namespace NoMoreTears.Modules.Trust.Domain.Exceptions;

/// <summary>
///     The uploaded file belongs to another user or is already attached.
/// </summary>
public sealed class EvidenceUploadNotAvailableException(Guid uploadId)
    : DomainException($"Evidence file '{uploadId}' is not available.");