import Link from "next/link";
import { useRouter } from "next/router";
import { useState } from "react";

import { CompanyFormModal } from "@/components/forms/CompanyFormModal";
import { AppShell } from "@/components/layout/AppShell";
import { Button } from "@/components/ui/Button";
import { EmptyState } from "@/components/ui/EmptyState";
import { LoadingState } from "@/components/ui/LoadingState";
import { Notice } from "@/components/ui/Notice";
import { StatusBadge } from "@/components/ui/StatusBadge";
import { useAsyncData } from "@/hooks/useAsyncData";
import { getApiErrorMessage } from "@/services/api";
import {
  getCompany,
  getCompanyLocations,
  syncCompany,
  toggleCompany,
  updateCompany
} from "@/services/companyService";
import { formatCoordinates, formatDateTime } from "@/services/formatters";
import type { CreateOrUpdateCompanyRequest } from "@/types/api";

export default function CompanyDetailPage() {
  const router = useRouter();
  const companyId = typeof router.query.id === "string" ? router.query.id : "";
  const [notice, setNotice] = useState<string | null>(null);
  const [errorNotice, setErrorNotice] = useState<string | null>(null);
  const [isSyncing, setIsSyncing] = useState(false);
  const [isEditOpen, setIsEditOpen] = useState(false);
  const [isStatusUpdating, setIsStatusUpdating] = useState(false);

  const companyState = useAsyncData(
    async () => {
      if (!companyId) {
        throw new Error("Waiting for company id...");
      }

      return getCompany(companyId);
    },
    [companyId]
  );

  const locationsState = useAsyncData(
    async () => {
      if (!companyId) {
        return [];
      }

      return getCompanyLocations(companyId);
    },
    [companyId]
  );

  async function handleSync() {
    if (!companyId) {
      return;
    }

    setIsSyncing(true);
    setNotice(null);
    setErrorNotice(null);

    try {
      await syncCompany(companyId);
      setNotice("Company sync queued.");
      await Promise.all([companyState.reload(), locationsState.reload()]);
    } catch (caughtError) {
      setErrorNotice(getApiErrorMessage(caughtError, "Unable to queue company sync."));
    } finally {
      setIsSyncing(false);
    }
  }

  async function handleSubmit(values: CreateOrUpdateCompanyRequest) {
    if (!companyId) {
      return;
    }

    try {
      await updateCompany(companyId, values);
      setIsEditOpen(false);
      setNotice("Company updated.");
      setErrorNotice(null);
      await Promise.all([companyState.reload(), locationsState.reload()]);
    } catch (caughtError) {
      throw new Error(getApiErrorMessage(caughtError, "Unable to save company."));
    }
  }

  async function handleToggle() {
    if (!companyId || !companyState.data) {
      return;
    }

    setIsStatusUpdating(true);
    setNotice(null);
    setErrorNotice(null);

    try {
      const response = await toggleCompany(companyId);
      setNotice(response.isActive ? "Company activated." : "Company paused.");
      await companyState.reload();
    } catch (caughtError) {
      setErrorNotice(getApiErrorMessage(caughtError, "Unable to update company status."));
    } finally {
      setIsStatusUpdating(false);
    }
  }

  return (
    <AppShell
      title={companyState.data?.name ?? "Company"}
      description="Review the live company catalog, validate location coverage, and trigger a fresh sync whenever the data needs updating."
      actionSlot={
        <div className="flex gap-3">
          <Button variant="ghost" onClick={() => void router.push("/companies")}>
            Back to companies
          </Button>
          <Button variant="ghost" onClick={() => setIsEditOpen(true)} disabled={!companyState.data}>
            Edit company
          </Button>
          <Button
            variant={companyState.data?.isActive ? "danger" : "secondary"}
            onClick={() => void handleToggle()}
            disabled={isStatusUpdating || !companyState.data}
          >
            {companyState.data?.isActive ? "Pause" : "Activate"}
          </Button>
          <Button variant="secondary" onClick={() => void handleSync()} disabled={isSyncing || !companyState.data?.isActive}>
            {isSyncing ? "Queueing..." : "Run sync"}
          </Button>
        </div>
      }
    >
      {notice ? <Notice kind="success" message={notice} /> : null}
      {errorNotice ? <Notice kind="error" message={errorNotice} /> : null}
      {companyState.error && companyState.error !== "Waiting for company id..." ? (
        <Notice kind="error" message={companyState.error} />
      ) : null}
      {locationsState.error ? <Notice kind="error" message={locationsState.error} /> : null}

      {companyState.isLoading && !companyState.data ? (
        <LoadingState label="Loading company..." />
      ) : companyState.data ? (
        <>
          <section className="grid gap-4 lg:grid-cols-3">
            <div className="panel px-5 py-5">
              <p className="text-xs font-semibold uppercase tracking-[0.2em] text-accent-700">Catalog</p>
              <div className="mt-3 text-3xl font-bold text-ink-900">{companyState.data.locationCount}</div>
              <p className="mt-2 text-sm text-ink-700">Active locations currently in the company snapshot.</p>
            </div>
            <div className="panel px-5 py-5">
              <p className="text-xs font-semibold uppercase tracking-[0.2em] text-accent-700">Status</p>
              <div className="mt-3">
                <span
                  className={`inline-flex rounded-full px-2.5 py-1 text-xs font-semibold ${
                    companyState.data.isActive ? "bg-emerald-100 text-emerald-800" : "bg-slate-100 text-slate-700"
                  }`}
                >
                  {companyState.data.isActive ? "Active" : "Inactive"}
                </span>
              </div>
              <p className="mt-3 text-sm text-ink-700">Adapter: {companyState.data.adapterKey}</p>
            </div>
            <div className="panel px-5 py-5">
              <p className="text-xs font-semibold uppercase tracking-[0.2em] text-accent-700">Last sync</p>
              <div className="mt-3 text-lg font-bold text-ink-900">
                {formatDateTime(companyState.data.lastSyncedAtUtc)}
              </div>
              <p className="mt-2 text-sm text-ink-700">
                Latest job:{" "}
                {companyState.data.latestJobStatus ? (
                  <StatusBadge status={companyState.data.latestJobStatus} />
                ) : (
                  "None"
                )}
              </p>
            </div>
          </section>

          <section className="panel px-5 py-5">
            <div className="flex flex-col gap-4 lg:flex-row lg:items-start lg:justify-between">
              <div>
                <p className="text-xs font-semibold uppercase tracking-[0.2em] text-accent-700">Company Profile</p>
                <h3 className="mt-2 text-xl font-bold text-ink-900">{companyState.data.name}</h3>
                <p className="mt-2 text-sm text-ink-600">{companyState.data.industry}</p>
              </div>
              <Link
                href={companyState.data.website}
                target="_blank"
                className="max-w-full truncate text-sm font-medium text-accent-700 hover:text-accent-800"
                title={companyState.data.website}
              >
                {companyState.data.website}
              </Link>
            </div>

            <div className="mt-5 grid gap-4 border-t border-ink-100 pt-4 md:grid-cols-3">
              <div>
                <div className="text-xs font-semibold uppercase tracking-[0.16em] text-ink-500">Slug</div>
                <div className="mt-2 text-sm font-medium text-ink-900">{companyState.data.slug}</div>
              </div>
              <div>
                <div className="text-xs font-semibold uppercase tracking-[0.16em] text-ink-500">Industry</div>
                <div className="mt-2 text-sm font-medium text-ink-900">{companyState.data.industry}</div>
              </div>
              <div>
                <div className="text-xs font-semibold uppercase tracking-[0.16em] text-ink-500">Adapter</div>
                <div className="mt-2 text-sm font-medium text-ink-900">{companyState.data.adapterKey}</div>
              </div>
              <div>
                <div className="text-xs font-semibold uppercase tracking-[0.16em] text-ink-500">Created</div>
                <div className="mt-2 text-sm font-medium text-ink-900">
                  {formatDateTime(companyState.data.createdAtUtc)}
                </div>
              </div>
            </div>
          </section>

          {locationsState.isLoading && !locationsState.data ? (
            <LoadingState label="Loading company locations..." />
          ) : locationsState.data && locationsState.data.length > 0 ? (
            <section className="table-shell">
              <div className="flex items-center justify-between border-b border-ink-200 px-5 py-4">
                <div>
                  <h3 className="text-lg font-bold text-ink-900">Current locations</h3>
                  <p className="mt-1 text-sm text-ink-700">
                    {locationsState.data.length} active locations in the latest company snapshot.
                  </p>
                </div>
              </div>

              <div className="overflow-x-auto">
                <table className="table-base">
                  <thead>
                    <tr>
                      <th>Name</th>
                      <th>Address</th>
                      <th>Phone</th>
                      <th>Coordinates</th>
                      <th>External ID</th>
                      <th>Updated</th>
                    </tr>
                  </thead>
                  <tbody className="divide-y divide-ink-100">
                    {locationsState.data.map((location) => (
                      <tr key={location.id}>
                        <td>
                          <div className="font-semibold text-ink-900">
                            {location.locationName ?? "Unnamed location"}
                          </div>
                        </td>
                        <td>
                          {[location.street, location.city, location.region, location.postalCode, location.country]
                            .filter(Boolean)
                            .join(", ") || "No address data"}
                        </td>
                        <td>{location.phone ?? "-"}</td>
                        <td>{formatCoordinates(location.latitude, location.longitude)}</td>
                        <td>{location.externalId ?? "-"}</td>
                        <td>{formatDateTime(location.updatedAtUtc)}</td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            </section>
          ) : (
            <EmptyState
              title="No company locations yet"
              description="Run the first sync to populate this company's live location catalog."
            />
          )}
        </>
      ) : (
        <EmptyState
          title="Company not found"
          description="We couldn't load this company record."
        />
      )}

      <CompanyFormModal
        isOpen={isEditOpen}
        initialCompany={companyState.data}
        onClose={() => setIsEditOpen(false)}
        onSubmit={handleSubmit}
      />
    </AppShell>
  );
}
