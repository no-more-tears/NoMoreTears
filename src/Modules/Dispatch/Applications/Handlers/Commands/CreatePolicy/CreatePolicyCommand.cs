using NoMoreTears.Modules.Dispatch.Contracts.Requests;

namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Commands.CreatePolicy;

/// <summary>
///     Creates a new version of the dispatch parameters (FR-DSP-02, FR-DSP-03).
/// </summary>
public sealed record CreatePolicyCommand(
    Guid CreatedBy,
    CreatePolicyRequest Policy) : ICommand<DispatchPolicyResponse>;