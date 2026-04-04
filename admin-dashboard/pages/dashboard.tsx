import { AppShell } from "@/components/layout/AppShell";
import { EmptyState } from "@/components/ui/EmptyState";
import { LoadingState } from "@/components/ui/LoadingState";
import { Notice } from "@/components/ui/Notice";
import { StatCard } from "@/components/ui/StatCard";
import { StatusBadge } from "@/components/ui/StatusBadge";
import { useAsyncData } from "@/hooks/useAsyncData";
import { formatDateTime } from "@/services/formatters";
import { getDashboardSummary } from "@/services/dashboardService";

export default function DashboardPage() {
  const { data, error, isLoading, reload } = useAsyncData(async () => getDashboardSummary(), []);

  return (
    <AppShell
      title="Overview"
      description="Monitor benchmark coverage, location catalog health, and the latest run activity across your account."
    >
      {error ? <Notice kind="error" message={`${error} Try refreshing the page.`} /> : null}

      {isLoading && !data ? (
        <LoadingState label="Loading overview..." />
      ) : data ? (
        <>
          <div className="grid gap-4 sm:grid-cols-2 xl:grid-cols-4">
            <StatCard label="Total Companies" value={data.totalCompanies} hint={`${data.activeCompanies} active`} />
            <StatCard
              label="Current Locations"
              value={data.totalLocations}
              hint="Active company catalog rows"
            />
            <StatCard
              label="Sync Jobs Today"
              value={data.syncJobsToday}
              hint={`${data.pendingSyncJobs} pending / ${data.runningSyncJobs} running`}
            />
            <StatCard
              label="Sync Outcomes"
              value={data.succeededSyncJobs}
              hint={`${data.failedSyncJobs} failed`}
            />
          </div>

          <section className="table-shell">
            <div className="flex items-center justify-between border-b border-ink-200 px-5 py-4">
              <div>
                <h3 className="text-lg font-bold text-ink-900">Recent jobs</h3>
                <p className="mt-1 text-sm text-ink-700">Latest company sync activity across the platform.</p>
              </div>

              <button
                type="button"
                className="rounded-xl border border-ink-200 px-4 py-2 text-sm font-semibold text-ink-700 transition hover:bg-ink-50"
                onClick={() => void reload()}
              >
                Refresh
              </button>
            </div>

            {data.recentSyncJobs.length === 0 ? (
              <EmptyState
                title="No run activity yet"
                description="Create a company and launch a sync to start populating recent activity."
              />
            ) : (
              <div className="overflow-x-auto">
                <table className="table-base">
                  <thead>
                    <tr>
                      <th>Company</th>
                      <th>Status</th>
                      <th>Created</th>
                      <th>Started</th>
                      <th>Finished</th>
                      <th>Attempt</th>
                    </tr>
                  </thead>
                  <tbody className="divide-y divide-ink-100">
                    {data.recentSyncJobs.map((job) => (
                      <tr key={job.id}>
                        <td>
                          <div className="font-semibold text-ink-900">{job.companyName}</div>
                          <div className="mt-1 text-xs text-ink-500">{job.id}</div>
                        </td>
                        <td>
                          <StatusBadge status={job.status} />
                          {job.errorMessage ? (
                            <div className="mt-2 max-w-md text-xs text-danger">{job.errorMessage}</div>
                          ) : null}
                        </td>
                        <td>{formatDateTime(job.createdAtUtc)}</td>
                        <td>{formatDateTime(job.startedAtUtc)}</td>
                        <td>{formatDateTime(job.finishedAtUtc)}</td>
                        <td>{job.attemptCount}</td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            )}
          </section>
        </>
      ) : (
        <EmptyState
          title="Overview unavailable"
          description="We couldn't load account metrics yet. Refresh the page once the API is available."
        />
      )}
    </AppShell>
  );
}
