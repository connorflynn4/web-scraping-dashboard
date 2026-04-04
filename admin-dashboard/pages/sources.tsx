import { useState } from "react";

import { SourceFormModal } from "@/components/forms/SourceFormModal";
import { AppShell } from "@/components/layout/AppShell";
import { Button } from "@/components/ui/Button";
import { EmptyState } from "@/components/ui/EmptyState";
import { LoadingState } from "@/components/ui/LoadingState";
import { Notice } from "@/components/ui/Notice";
import { StatusBadge } from "@/components/ui/StatusBadge";
import { useAsyncData } from "@/hooks/useAsyncData";
import { getApiErrorMessage } from "@/services/api";
import { formatDateTime } from "@/services/formatters";
import { createSource, getSource, getSources, toggleSource, updateSource } from "@/services/sourceService";
import type { CreateOrUpdateSourceRequest, SourceDetail, SourceListItem } from "@/types/api";

type NoticeState = { kind: "success" | "error"; message: string } | null;

export default function SourcesPage() {
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [editingSource, setEditingSource] = useState<SourceDetail | null>(null);
  const [notice, setNotice] = useState<NoticeState>(null);
  const [isActionBusy, setIsActionBusy] = useState<string | null>(null);

  const { data, error, isLoading, reload } = useAsyncData(async () => getSources(), []);

  function openCreateModal() {
    setEditingSource(null);
    setIsModalOpen(true);
  }

  async function openEditModal(source: SourceListItem) {
    setIsActionBusy(source.id);
    setNotice(null);

    try {
      const fullSource = await getSource(source.id);
      setEditingSource(fullSource);
      setIsModalOpen(true);
    } catch (caughtError) {
      setNotice({
        kind: "error",
        message: getApiErrorMessage(caughtError, "Unable to load source details.")
      });
    } finally {
      setIsActionBusy(null);
    }
  }

  async function handleSubmit(values: CreateOrUpdateSourceRequest) {
    try {
      if (editingSource) {
        await updateSource(editingSource.id, values);
        setNotice({ kind: "success", message: "Source updated." });
      } else {
        await createSource(values);
        setNotice({ kind: "success", message: "Source created." });
      }

      setIsModalOpen(false);
      setEditingSource(null);
      await reload();
    } catch (caughtError) {
      throw new Error(getApiErrorMessage(caughtError, "Unable to save source."));
    }
  }

  async function handleToggle(sourceId: string) {
    setIsActionBusy(sourceId);
    setNotice(null);

    try {
      const response = await toggleSource(sourceId);
      setNotice({
        kind: "success",
        message: response.isActive ? "Source activated." : "Source paused."
      });
      await reload();
    } catch (caughtError) {
      setNotice({
        kind: "error",
        message: getApiErrorMessage(caughtError, "Unable to toggle source.")
      });
    } finally {
      setIsActionBusy(null);
    }
  }

  return (
    <AppShell
      title="Connectors"
      description="Manage the source endpoints, extraction modes, and connector settings that power your account."
      actionSlot={
        <Button variant="secondary" onClick={openCreateModal}>
          New connector
        </Button>
      }
    >
      {notice ? <Notice kind={notice.kind} message={notice.message} /> : null}
      {error ? <Notice kind="error" message={error} /> : null}

      {isLoading && !data ? (
        <LoadingState label="Loading sources..." />
      ) : data && data.length > 0 ? (
        <section className="table-shell">
          <div className="overflow-x-auto">
            <table className="table-base">
              <thead>
                <tr>
                  <th>Name</th>
                  <th>Source Type</th>
                  <th>Extraction</th>
                  <th>Status</th>
                  <th>Created</th>
                  <th>Latest Job</th>
                  <th className="text-right">Actions</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-ink-100">
                {data.map((source) => (
                  <tr key={source.id}>
                    <td>
                      <div className="font-semibold text-ink-900">{source.name}</div>
                      <div className="mt-1 text-xs text-ink-500">{source.baseUrl}</div>
                    </td>
                    <td className="capitalize">{source.sourceType}</td>
                    <td className="capitalize">{source.extractionMode ?? "-"}</td>
                    <td>
                      <span
                        className={`inline-flex rounded-full px-2.5 py-1 text-xs font-semibold ${
                          source.isActive ? "bg-emerald-100 text-emerald-800" : "bg-slate-100 text-slate-700"
                        }`}
                      >
                        {source.isActive ? "Active" : "Inactive"}
                      </span>
                    </td>
                    <td>{formatDateTime(source.createdAtUtc)}</td>
                    <td>{source.latestJobStatus ? <StatusBadge status={source.latestJobStatus} /> : "-"}</td>
                    <td>
                      <div className="flex justify-end gap-2">
                        <Button
                          variant="ghost"
                          onClick={() => void openEditModal(source)}
                          disabled={isActionBusy === source.id}
                        >
                          Edit
                        </Button>
                        <Button
                          variant={source.isActive ? "danger" : "secondary"}
                          onClick={() => void handleToggle(source.id)}
                          disabled={isActionBusy === source.id}
                        >
                          {source.isActive ? "Pause" : "Activate"}
                        </Button>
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
          title="No connectors yet"
          description="Add a connector to start collecting live location and pricing data."
        />
      )}

      <SourceFormModal
        isOpen={isModalOpen}
        initialSource={editingSource}
        onClose={() => {
          setIsModalOpen(false);
          setEditingSource(null);
        }}
        onSubmit={handleSubmit}
      />
    </AppShell>
  );
}
