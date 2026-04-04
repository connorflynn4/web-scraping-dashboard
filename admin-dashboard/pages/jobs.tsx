import { useState } from "react";

import { JobCreateModal } from "@/components/forms/JobCreateModal";
import { AppShell } from "@/components/layout/AppShell";
import { Button } from "@/components/ui/Button";
import { EmptyState } from "@/components/ui/EmptyState";
import { LoadingState } from "@/components/ui/LoadingState";
import { Notice } from "@/components/ui/Notice";
import { StatusBadge } from "@/components/ui/StatusBadge";
import { useAsyncData } from "@/hooks/useAsyncData";
import { getApiErrorMessage } from "@/services/api";
import { formatDateTime } from "@/services/formatters";
import { createJob, getJobs, retryJob } from "@/services/jobService";
import { getSources } from "@/services/sourceService";

type NoticeState = { kind: "success" | "error"; message: string } | null;

export default function JobsPage() {
  const [isCreateModalOpen, setIsCreateModalOpen] = useState(false);
  const [notice, setNotice] = useState<NoticeState>(null);
  const [busyJobId, setBusyJobId] = useState<string | null>(null);

  const jobsState = useAsyncData(async () => getJobs(), []);
  const sourcesState = useAsyncData(async () => getSources(), []);

  async function handleCreateJob(sourceId: string) {
    try {
      await createJob({ sourceId });
      setNotice({ kind: "success", message: "Job queued." });
      setIsCreateModalOpen(false);
      await jobsState.reload();
    } catch (caughtError) {
      throw new Error(getApiErrorMessage(caughtError, "Unable to create job."));
    }
  }

  async function handleRetry(jobId: string) {
    setBusyJobId(jobId);
    setNotice(null);

    try {
      await retryJob(jobId);
      setNotice({ kind: "success", message: "Retry job queued." });
      await jobsState.reload();
    } catch (caughtError) {
      setNotice({
        kind: "error",
        message: getApiErrorMessage(caughtError, "Unable to retry job.")
      });
    } finally {
      setBusyJobId(null);
    }
  }

  return (
    <AppShell
      title="Runs"
      description="Launch new sync runs, monitor execution status, and retry failed work from one streamlined queue."
      actionSlot={
        <Button variant="secondary" onClick={() => setIsCreateModalOpen(true)}>
          Trigger job
        </Button>
      }
    >
      {notice ? <Notice kind={notice.kind} message={notice.message} /> : null}
      {jobsState.error ? <Notice kind="error" message={jobsState.error} /> : null}

      {jobsState.isLoading && !jobsState.data ? (
        <LoadingState label="Loading jobs..." />
      ) : jobsState.data && jobsState.data.length > 0 ? (
        <section className="table-shell">
          <div className="overflow-x-auto">
            <table className="table-base">
              <thead>
                <tr>
                  <th>Status</th>
                  <th>Source</th>
                  <th>Created</th>
                  <th>Started</th>
                  <th>Finished</th>
                  <th>Attempt</th>
                  <th>Error</th>
                  <th className="text-right">Actions</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-ink-100">
                {jobsState.data.map((job) => (
                  <tr key={job.id}>
                    <td>
                      <StatusBadge status={job.status} />
                    </td>
                    <td>
                      <div className="font-semibold text-ink-900">{job.sourceName}</div>
                      <div className="mt-1 text-xs text-ink-500">{job.id}</div>
                    </td>
                    <td>{formatDateTime(job.createdAtUtc)}</td>
                    <td>{formatDateTime(job.startedAtUtc)}</td>
                    <td>{formatDateTime(job.finishedAtUtc)}</td>
                    <td>{job.attemptCount}</td>
                    <td className="max-w-sm">
                      {job.errorMessage ? (
                        <span className="text-xs leading-5 text-danger">{job.errorMessage}</span>
                      ) : (
                        "-"
                      )}
                    </td>
                    <td>
                      <div className="flex justify-end">
                        {job.status === "failed" ? (
                          <Button
                            variant="ghost"
                            onClick={() => void handleRetry(job.id)}
                            disabled={busyJobId === job.id}
                          >
                            Retry
                          </Button>
                        ) : (
                          <span className="text-xs text-ink-500">-</span>
                        )}
                      </div>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </section>
      ) : (
        <EmptyState
          title="No jobs queued"
          description="Start a run from any active connector to build your execution history."
        />
      )}

      <JobCreateModal
        isOpen={isCreateModalOpen}
        sources={sourcesState.data ?? []}
        onClose={() => setIsCreateModalOpen(false)}
        onSubmit={handleCreateJob}
      />
    </AppShell>
  );
}
