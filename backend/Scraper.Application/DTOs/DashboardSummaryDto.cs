namespace Scraper.Application.DTOs;

public sealed record DashboardSummaryDto(
    int TotalCompanies,
    int ActiveCompanies,
    int TotalLocations,
    int SyncJobsToday,
    int PendingSyncJobs,
    int RunningSyncJobs,
    int SucceededSyncJobs,
    int FailedSyncJobs,
    IReadOnlyList<RecentSyncJobDto> RecentSyncJobs);
