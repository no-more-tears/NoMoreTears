using NoMoreTears.Modules.Masters.Domain.Exceptions;
using NoMoreTears.Modules.Masters.Domain.ValueObjects;

namespace NoMoreTears.Modules.Masters.Domain.Entities;

/// <summary>
///     One source of the block of verification until a human check: a manual hold of PlatformSupport,
///     for example after a suspected duplicate account, or a temporary measure of Trust.
///     Verification stays blocked while at least one source remains.
/// </summary>
public sealed class VerificationHold
{
    /// <summary>
    ///     Unique identifier of the hold.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    ///     Temporary measure of Trust that placed the hold; empty for a manual hold.
    /// </summary>
    public Guid? MeasureId { get; private set; }

    /// <summary>
    ///     Reason of the hold.
    /// </summary>
    public Reason Reason { get; private set; }

    /// <summary>
    ///     Moment the hold was placed.
    /// </summary>
    public DateTimeOffset PlacedAt { get; private set; }

    /// <summary>
    ///     Whether the hold was placed by a person, not by a temporary measure.
    /// </summary>
    public bool IsManual => MeasureId is null;

    /// <summary>
    ///     Used only by persistence to materialize the hold.
    /// </summary>
    private VerificationHold()
    {
        Reason = null!;
    }

    private VerificationHold(
        Guid id,
        Guid? measureId,
        Reason reason,
        DateTimeOffset placedAt)
    {
        Id = id;
        MeasureId = measureId;
        Reason = reason;
        PlacedAt = placedAt;
    }

    /// <summary>
    ///     Creates a manual hold. Only the <see cref="Aggregates.Master"/> aggregate places holds.
    /// </summary>
    internal static VerificationHold Manual(
        Reason reason,
        DateTimeOffset placedAt)
    {
        ArgumentNullException.ThrowIfNull(reason);

        return new VerificationHold(Guid.CreateVersion7(placedAt), null, reason, placedAt);
    }

    /// <summary>
    ///     Creates a hold of a temporary measure. Only the <see cref="Aggregates.Master"/> aggregate places holds.
    /// </summary>
    internal static VerificationHold OfMeasure(
        Guid measureId,
        Reason reason,
        DateTimeOffset placedAt)
    {
        ArgumentNullException.ThrowIfNull(reason);

        if (measureId == Guid.Empty)
        {
            throw new InvalidIdentifierException(nameof(measureId));
        }

        return new VerificationHold(Guid.CreateVersion7(placedAt), measureId, reason, placedAt);
    }
}
