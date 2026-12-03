using FluentValidation;
using NoMoreTears.Modules.Trust.Applications.Handlers.Validation;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Queries.GetEvidenceFile;

public sealed class GetEvidenceFileQueryValidator : AbstractValidator<GetEvidenceFileQuery>
{
    public GetEvidenceFileQueryValidator()
    {
        RuleFor(query => query.IncidentId).RequiredId("Incident id");

        RuleFor(query => query.EvidenceId).RequiredId("Evidence id");

        RuleFor(query => query.FileIndex).GreaterThanOrEqualTo(0).WithMessage("File index must not be negative.");
    }
}