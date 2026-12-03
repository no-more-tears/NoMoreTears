namespace NoMoreTears.Modules.Dispatch.Domain.Enums;

/// <summary>
///     How an accepted request ended for the master.
/// </summary>
public enum AssignmentOutcome
{
    Completed,
    NoShow,
    RefusedByMaster,
    CancelledByClient
}