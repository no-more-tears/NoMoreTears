using NoMoreTears.Modules.Trust.Applications.Handlers.Authorization;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.UploadEvidenceFile;

/// <summary>
///     Participant uploads a file for a complaint or evidence.
/// </summary>
public sealed record UploadEvidenceFileCommand(
    Guid UserId,
    Stream Content,
    string ContentType,
    long SizeInBytes) : ICommand<EvidenceUploadResponse>, ITrustParticipantRequest;