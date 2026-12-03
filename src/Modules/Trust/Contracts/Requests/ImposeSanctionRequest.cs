namespace NoMoreTears.Modules.Trust.Contracts.Requests;

/// <summary>
///     Sanction on a party of an incident with a confirmed violation.
/// </summary>
public sealed record ImposeSanctionRequest(
    string SubjectRole,
    int Step,
    string Justification);