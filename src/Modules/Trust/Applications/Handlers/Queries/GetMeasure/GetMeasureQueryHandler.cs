namespace NoMoreTears.Modules.Trust.Applications.Handlers.Queries.GetMeasure;

public sealed class GetMeasureQueryHandler(
    IMeasureService measureService) : IQueryHandler<GetMeasureQuery, MeasureResponse>
{
    public async Task<MeasureResponse> Handle(
        GetMeasureQuery request,
        CancellationToken cancellationToken)
    {
        return await measureService.GetAsync(request.MeasureId, cancellationToken);
    }
}