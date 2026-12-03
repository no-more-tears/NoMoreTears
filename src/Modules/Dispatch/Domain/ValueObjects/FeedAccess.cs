namespace NoMoreTears.Modules.Dispatch.Domain.ValueObjects;

/// <summary>
///     Snapshot of what Masters decides about the feed of a master (FR-DSP-01, FR-MST-03, FR-MST-05):
///     the categories the master may receive, the zone, the schedule and the availability switch.
/// </summary>
public sealed record FeedAccess
{
    /// <summary>
    ///     Verified categories of a verified master with a verified zone; empty when the master has no feed.
    /// </summary>
    public IReadOnlyList<Guid> CategoryIds { get; }

    /// <summary>
    ///     Zone served by the master.
    /// </summary>
    public ServiceArea ServiceArea { get; }

    /// <summary>
    ///     Working hours of the master.
    /// </summary>
    public WorkSchedule WorkSchedule { get; }

    /// <summary>
    ///     Availability switch of the master.
    /// </summary>
    public bool IsAvailable { get; }

    /// <summary>
    ///     End of an active suspension; <see cref="DateTimeOffset.MaxValue"/> means until it is lifted.
    /// </summary>
    public DateTimeOffset? SuspendedUntil { get; }

    private FeedAccess(
        IReadOnlyList<Guid> categoryIds,
        ServiceArea serviceArea,
        WorkSchedule workSchedule,
        bool isAvailable,
        DateTimeOffset? suspendedUntil)
    {
        CategoryIds = categoryIds;
        ServiceArea = serviceArea;
        WorkSchedule = workSchedule;
        IsAvailable = isAvailable;
        SuspendedUntil = suspendedUntil;
    }

    /// <summary>
    ///     Creates a feed access snapshot.
    /// </summary>
    public static FeedAccess Of(
        IReadOnlyCollection<Guid> categoryIds,
        ServiceArea serviceArea,
        WorkSchedule workSchedule,
        bool isAvailable,
        DateTimeOffset? suspendedUntil)
    {
        ArgumentNullException.ThrowIfNull(categoryIds);
        ArgumentNullException.ThrowIfNull(serviceArea);
        ArgumentNullException.ThrowIfNull(workSchedule);

        return new FeedAccess(
            [.. categoryIds.Where(categoryId => categoryId != Guid.Empty).Distinct()],
            serviceArea,
            workSchedule,
            isAvailable,
            suspendedUntil);
    }

    /// <inheritdoc />
    public bool Equals(FeedAccess? other)
    {
        return other is not null
            && CategoryIds.SequenceEqual(other.CategoryIds)
            && Equals(ServiceArea, other.ServiceArea)
            && Equals(WorkSchedule, other.WorkSchedule)
            && IsAvailable == other.IsAvailable
            && Nullable.Equals(SuspendedUntil, other.SuspendedUntil);
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        var hash = new HashCode();

        foreach (var categoryId in CategoryIds)
        {
            hash.Add(categoryId);
        }

        hash.Add(ServiceArea);
        hash.Add(WorkSchedule);
        hash.Add(IsAvailable);
        hash.Add(SuspendedUntil);

        return hash.ToHashCode();
    }
}