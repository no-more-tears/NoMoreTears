namespace NoMoreTears.Modules.Dispatch.Contracts.Responses;

public sealed record ActiveAssignmentResponse(
    Guid RequestId,
    DateTimeOffset AcceptedAt);