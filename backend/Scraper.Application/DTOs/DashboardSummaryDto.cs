namespace Scraper.Application.DTOs;

public sealed record DashboardSummaryDto(
    int TotalSources,
    int ActiveSources,
    int JobsToday,
    int PendingJobs,
    int RunningJobs,
    int SucceededJobs,
    int FailedJobs,
    int TotalResults,
    IReadOnlyList<RecentJobDto> RecentJobs);
