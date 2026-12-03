namespace NoMoreTears.Modules.Trust.Contracts.Requests;

/// <summary>
///     Statement of a participant: an appeal or a contest of a measure.
/// </summary>
public sealed record StatementRequest(
    string Statement);