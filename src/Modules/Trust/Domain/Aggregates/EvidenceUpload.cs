using NoMoreTears.Modules.Trust.Domain.Exceptions;
using NoMoreTears.Modules.Trust.Domain.ValueObjects;
using NoMoreTears.Shared.Domain;

namespace NoMoreTears.Modules.Trust.Domain.Aggregates;

/// <summary>
///     File uploaded by a participant to be attached to a complaint or evidence once.
/// </summary>
public sealed class EvidenceUpload : AuditableEntity<Guid>
{
    /// <summary>
    ///     User who uploaded the file.
    /// </summary>
    public Guid OwnerId { get; }

    /// <summary>
    ///     Stored file.
    /// </summary>
    public EvidenceFile File { get; }

    /// <summary>
    ///     Incident the file is attached to.
    /// </summary>
    public Guid? IncidentId { get; private set; }

    /// <summary>
    ///     Moment the file was attached.
    /// </summary>
    public DateTimeOffset? AttachedAt { get; private set; }

    /// <summary>
    ///     Whether the file is attached to an incident.
    /// </summary>
    public bool IsAttached => IncidentId is not null;

    private EvidenceUpload()
    {
        File = null!;
    }

    private EvidenceUpload(
        Guid id,
        Guid ownerId,
        EvidenceFile file)
    {
        Id = id;
        OwnerId = ownerId;
        File = file;
    }

    /// <summary>
    ///     Registers a file stored in the object storage.
    /// </summary>
    public static EvidenceUpload Create(
        Guid id,
        Guid ownerId,
        EvidenceFile file,
        DateTimeOffset uploadedAt)
    {
        ArgumentNullException.ThrowIfNull(file);

        if (id == Guid.Empty || ownerId == Guid.Empty)
        {
            throw new InvalidIdentifierException(id == Guid.Empty ? nameof(id) : nameof(ownerId));
        }

        var upload = new EvidenceUpload(id, ownerId, file);
        upload.MarkAsCreated(uploadedAt);

        return upload;
    }

    /// <summary>
    ///     Attaches the file to evidence of an incident on behalf of its owner.
    /// </summary>
    public void AttachTo(
        Guid incidentId,
        Guid userId,
        DateTimeOffset attachedAt)
    {
        if (incidentId == Guid.Empty)
        {
            throw new InvalidIdentifierException(nameof(incidentId));
        }

        // An expired upload is deleted by the cleanup job, so it cannot be attached any more.
        if (userId != OwnerId || IsAttached || attachedAt > CreatedAt + TrustRules.EvidenceUploadAttachPeriod)
        {
            throw new EvidenceUploadNotAvailableException(Id);
        }

        IncidentId = incidentId;
        AttachedAt = attachedAt;
        MarkAsUpdated(attachedAt);
    }
}