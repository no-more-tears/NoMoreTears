namespace NoMoreTears.Modules.Trust.Contracts.Requests;

/// <summary>
///     Evidence of a party during the evidence collection.
/// </summary>
public sealed record SubmitEvidenceRequest(
    string Statement,
    IReadOnlyList<Guid>? FileIds);