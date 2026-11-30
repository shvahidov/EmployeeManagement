using MediatR;

namespace Application.Features.Statistics.GetStatistics;

public record GetStatisticsQuery(bool IncludePayroll = false)
    : IRequest<GetStatisticsResponse>;
