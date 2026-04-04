import Link from "next/link";
import { useRouter } from "next/router";
import { useState } from "react";

import { PricingCompetitorFormModal } from "@/components/forms/PricingCompetitorFormModal";
import { PricingEntryFormModal } from "@/components/forms/PricingEntryFormModal";
import { AppShell } from "@/components/layout/AppShell";
import { EmptyState } from "@/components/ui/EmptyState";
import { IconButton } from "@/components/ui/IconButton";
import { LoadingState } from "@/components/ui/LoadingState";
import { Notice } from "@/components/ui/Notice";
import { StatCard } from "@/components/ui/StatCard";
import { useAsyncData } from "@/hooks/useAsyncData";
import { getApiErrorMessage } from "@/services/api";
import {
  formatBillingModel,
  formatMoney,
  formatUrlHost
} from "@/services/formatters";
import {
  createPricingEntry,
  deletePricingCompetitor,
  deletePricingEntry,
  getPricingAnalysis,
  updatePricingCompetitor,
  updatePricingEntry
} from "@/services/pricingAnalysisService";
import type {
  CreateOrUpdatePricingCompetitorRequest,
  CreateOrUpdatePricingEntryRequest,
  PricingBillingModel,
  PricingCompetitor,
  PricingEntry
} from "@/types/api";

function ArrowLeftIcon() {
  return (
    <svg viewBox="0 0 20 20" fill="none" className="h-4 w-4">
      <path d="M11.5 4.5L6 10l5.5 5.5" stroke="currentColor" strokeWidth="1.8" strokeLinecap="round" strokeLinejoin="round" />
      <path d="M6.5 10H14" stroke="currentColor" strokeWidth="1.8" strokeLinecap="round" />
    </svg>
  );
}

function PlusIcon() {
  return (
    <svg viewBox="0 0 20 20" fill="none" className="h-4 w-4">
      <path d="M10 5v10M5 10h10" stroke="currentColor" strokeWidth="1.8" strokeLinecap="round" />
    </svg>
  );
}

function EditIcon() {
  return (
    <svg viewBox="0 0 20 20" fill="none" className="h-4 w-4">
      <path d="M4.5 15.5h2.2l7-7-2.2-2.2-7 7v2.2Z" stroke="currentColor" strokeWidth="1.8" strokeLinejoin="round" />
      <path d="m10.9 6.2 2.2 2.2" stroke="currentColor" strokeWidth="1.8" strokeLinecap="round" />
      <path d="M4.5 15.5H15.5" stroke="currentColor" strokeWidth="1.8" strokeLinecap="round" />
    </svg>
  );
}

function TrashIcon() {
  return (
    <svg viewBox="0 0 20 20" fill="none" className="h-4 w-4">
      <path d="M5.5 6.5h9" stroke="currentColor" strokeWidth="1.8" strokeLinecap="round" />
      <path d="M7 6.5V5a1 1 0 0 1 1-1h4a1 1 0 0 1 1 1v1.5" stroke="currentColor" strokeWidth="1.8" strokeLinecap="round" />
      <path d="M7.5 8.5v5M10 8.5v5M12.5 8.5v5" stroke="currentColor" strokeWidth="1.8" strokeLinecap="round" />
      <path d="M6.5 6.5l.5 8a1 1 0 0 0 1 .9h4a1 1 0 0 0 1-.9l.5-8" stroke="currentColor" strokeWidth="1.8" strokeLinejoin="round" />
    </svg>
  );
}

function benchmarkEntries(entries: PricingEntry[]) {
  const visibleEntries = entries.filter((entry) => !entry.isInferred && entry.price != null);
  const nonAddonEntries = visibleEntries.filter((entry) => entry.billingModel !== "addon");
  return nonAddonEntries.length > 0 ? nonAddonEntries : visibleEntries;
}

function primaryBillingModel(entries: PricingEntry[]): PricingBillingModel | null {
  const rankedEntries = benchmarkEntries(entries);
  if (rankedEntries.length === 0) {
    return null;
  }

  const order: PricingBillingModel[] = ["project", "perUnit", "monthly", "hourly", "addon"];

  return (
    order
      .map((billingModel) => ({
        billingModel,
        count: rankedEntries.filter((entry) => entry.billingModel === billingModel).length
      }))
      .sort((left, right) => right.count - left.count)[0]?.billingModel ?? null
  );
}

function entriesForModel(entries: PricingEntry[], billingModel: PricingBillingModel | null) {
  const candidates = benchmarkEntries(entries);
  if (!billingModel) {
    return candidates;
  }

  return candidates.filter((entry) => entry.billingModel === billingModel);
}

function pricingCopy(billingModel: PricingBillingModel | null) {
  switch (billingModel) {
    case "project":
      return { rangeLabel: "Package range", rowLabel: "Package rows", emptyLabel: "No package pricing", hint: "One-time package pricing" };
    case "perUnit":
      return { rangeLabel: "Per-unit range", rowLabel: "Per-unit rows", emptyLabel: "No per-unit pricing", hint: "Visible per-unit pricing" };
    case "monthly":
      return { rangeLabel: "Monthly range", rowLabel: "Monthly rows", emptyLabel: "No monthly pricing", hint: "Visible monthly pricing" };
    case "hourly":
      return { rangeLabel: "Hourly range", rowLabel: "Hourly rows", emptyLabel: "No hourly pricing", hint: "Visible hourly pricing" };
    case "addon":
      return { rangeLabel: "Add-on range", rowLabel: "Add-on rows", emptyLabel: "No add-on pricing", hint: "Visible add-on pricing" };
    default:
      return { rangeLabel: "Visible range", rowLabel: "Visible rows", emptyLabel: "No visible pricing", hint: "Primary visible pricing rows" };
  }
}

function competitorRangeLabel(competitor: PricingCompetitor, billingModel: PricingBillingModel | null) {
  const relevantEntries = entriesForModel(competitor.entries, billingModel);

  if (relevantEntries.length === 0) {
    return pricingCopy(billingModel).emptyLabel;
  }

  const currency = relevantEntries[0]?.currency ?? "CAD";
  const prices = relevantEntries.map((entry) => entry.price as number);
  const min = Math.min(...prices);
  const max = Math.max(...prices);

  if (min === max) {
    return formatMoney(min, currency);
  }

  return `${formatMoney(min, currency)} - ${formatMoney(max, currency)}`;
}

export default function PricingCompetitorDetailPage() {
  const router = useRouter();
  const analysisId = typeof router.query.id === "string" ? router.query.id : "";
  const competitorId = typeof router.query.competitorId === "string" ? router.query.competitorId : "";
  const [notice, setNotice] = useState<string | null>(null);
  const [errorNotice, setErrorNotice] = useState<string | null>(null);
  const [editingCompetitor, setEditingCompetitor] = useState<PricingCompetitor | null>(null);
  const [editingEntry, setEditingEntry] = useState<PricingEntry | null>(null);
  const [isCompetitorModalOpen, setIsCompetitorModalOpen] = useState(false);
  const [isEntryModalOpen, setIsEntryModalOpen] = useState(false);

  const analysisState = useAsyncData(
    async () => {
      if (!analysisId) {
        throw new Error("Waiting for pricing analysis id...");
      }

      return getPricingAnalysis(analysisId);
    },
    [analysisId]
  );

  const competitor = analysisState.data?.competitors.find((item) => item.id === competitorId) ?? null;
  const analysisEntries = analysisState.data?.competitors.flatMap((item) => item.entries) ?? [];
  const primaryModel = primaryBillingModel(analysisEntries);
  const primaryModelCopy = pricingCopy(primaryModel);

  async function reloadAndClear(message?: string) {
    setNotice(message ?? null);
    setErrorNotice(null);
    await analysisState.reload();
  }

  async function handleCompetitorSubmit(values: CreateOrUpdatePricingCompetitorRequest) {
    if (!competitor) {
      return;
    }

    try {
      await updatePricingCompetitor(competitor.id, values);
      setIsCompetitorModalOpen(false);
      await reloadAndClear("Competitor updated.");
    } catch (caughtError) {
      throw new Error(getApiErrorMessage(caughtError, "Unable to save competitor."));
    }
  }

  async function handleEntrySubmit(values: CreateOrUpdatePricingEntryRequest) {
    if (!competitor) {
      return;
    }

    try {
      if (editingEntry) {
        await updatePricingEntry(editingEntry.id, values);
        await reloadAndClear("Pricing row updated.");
      } else {
        await createPricingEntry(competitor.id, values);
        await reloadAndClear("Pricing row added.");
      }

      setEditingEntry(null);
      setIsEntryModalOpen(false);
    } catch (caughtError) {
      throw new Error(getApiErrorMessage(caughtError, "Unable to save pricing row."));
    }
  }

  async function handleDeleteCompetitor() {
    if (!competitor) {
      return;
    }

    if (!window.confirm(`Delete competitor "${competitor.name}" and all of its pricing rows?`)) {
      return;
    }

    try {
      await deletePricingCompetitor(competitor.id);
      await router.push(`/pricing-analyses/${analysisId}`);
    } catch (caughtError) {
      setErrorNotice(getApiErrorMessage(caughtError, "Unable to delete competitor."));
    }
  }

  async function handleDeleteEntry(entry: PricingEntry) {
    if (!window.confirm(`Delete "${entry.service}"?`)) {
      return;
    }

    try {
      await deletePricingEntry(entry.id);
      await reloadAndClear("Pricing row deleted.");
    } catch (caughtError) {
      setErrorNotice(getApiErrorMessage(caughtError, "Unable to delete pricing row."));
    }
  }

  const actionSlot = (
    <div className="flex flex-wrap items-center gap-2">
      <IconButton
        icon={<ArrowLeftIcon />}
        label="Back to analysis"
        onClick={() => void router.push(`/pricing-analyses/${analysisId}`)}
      >
        Back
      </IconButton>
      {competitor ? (
        <Link
          href={competitor.sourceUrl}
          target="_blank"
          className="inline-flex items-center justify-center rounded-full border border-ink-200 bg-white px-3 py-1.5 text-[11px] font-semibold text-ink-700 transition hover:border-ink-300 hover:bg-ink-50 hover:text-ink-900"
        >
          Source
        </Link>
      ) : null}
      <IconButton
        icon={<PlusIcon />}
        label="Add pricing row"
        variant="secondary"
        onClick={() => {
          setEditingEntry(null);
          setIsEntryModalOpen(true);
        }}
        disabled={!competitor}
      >
        Service
      </IconButton>
      <IconButton
        icon={<EditIcon />}
        label="Edit competitor"
        onClick={() => {
          setEditingCompetitor(competitor);
          setIsCompetitorModalOpen(true);
        }}
        disabled={!competitor}
      />
      <IconButton
        icon={<TrashIcon />}
        label="Delete competitor"
        variant="danger"
        onClick={() => void handleDeleteCompetitor()}
        disabled={!competitor}
      />
    </div>
  );

  return (
    <AppShell
      title={competitor?.name ?? "Competitor"}
      description="Inspect one competitor at a time so pricing, services, and source evidence stay easy to compare."
      actionSlot={actionSlot}
    >
      {notice ? <Notice kind="success" message={notice} /> : null}
      {errorNotice ? <Notice kind="error" message={errorNotice} /> : null}
      {analysisState.error && analysisState.error !== "Waiting for pricing analysis id..." ? (
        <Notice kind="error" message={analysisState.error} />
      ) : null}

      {analysisState.isLoading && !analysisState.data ? (
        <LoadingState label="Loading competitor..." />
      ) : competitor ? (
        <>
          <section className="panel px-6 py-6">
            <div className="flex flex-col gap-6 lg:flex-row lg:items-end lg:justify-between">
              <div>
                <Link
                  href={`/pricing-analyses/${analysisId}`}
                  className="inline-flex rounded-full border border-accent-100 bg-accent-50 px-3 py-1 text-[11px] font-semibold uppercase tracking-[0.22em] text-accent-700"
                >
                  {analysisState.data?.name}
                </Link>
                <h3 className="mt-4 text-3xl font-semibold tracking-tight text-ink-900">
                  {competitor.name}
                </h3>
                <p className="mt-2 text-sm text-ink-600">{competitor.location}</p>
              </div>

              <div className="rounded-2xl border border-ink-100 bg-ink-50/60 px-4 py-4">
                <div className="text-[11px] font-semibold uppercase tracking-[0.18em] text-ink-500">Source</div>
                <Link
                  href={competitor.sourceUrl}
                  target="_blank"
                  className="mt-2 block text-sm font-semibold text-accent-700 hover:text-accent-800"
                >
                  {formatUrlHost(competitor.sourceUrl)}
                </Link>
                <div className="mt-1 text-xs text-ink-500">{competitor.sourceUrl}</div>
              </div>
            </div>
          </section>

          <section className="grid gap-4 xl:grid-cols-4">
            <StatCard label="Pricing rows" value={competitor.entries.length} hint="All public services captured" />
            <StatCard label={primaryModelCopy.rangeLabel} value={competitorRangeLabel(competitor, primaryModel)} hint={primaryModelCopy.hint} />
            <StatCard
              label={primaryModelCopy.rowLabel}
              value={entriesForModel(competitor.entries, primaryModel).length}
              hint="Rows used in the dominant market pricing view"
            />
            <StatCard label="Location" value={competitor.location} hint="Market record stored in the benchmark" />
          </section>

          {competitor.notes ? (
            <section className="panel px-6 py-5">
              <h3 className="text-sm font-semibold uppercase tracking-[0.18em] text-ink-500">Notes</h3>
              <p className="mt-3 text-sm leading-6 text-ink-700">{competitor.notes}</p>
            </section>
          ) : null}

          <section className="table-shell overflow-hidden">
            <div className="flex flex-col gap-4 border-b border-ink-200 px-6 py-5 sm:flex-row sm:items-end sm:justify-between">
              <div>
                <h3 className="text-lg font-semibold tracking-tight text-ink-900">Service pricing</h3>
                <p className="mt-1 text-sm text-ink-600">
                  Click a row to edit it. Delete remains available, but hidden until you hover the row.
                </p>
              </div>
              <div className="text-xs font-medium uppercase tracking-[0.18em] text-ink-500">
                {competitor.entries.length} total rows
              </div>
            </div>

            {competitor.entries.length > 0 ? (
              <div className="overflow-x-auto">
                <table className="table-base">
                  <thead>
                    <tr>
                      <th>Service</th>
                      <th>Billing</th>
                      <th>Price</th>
                      <th>Notes</th>
                      <th className="w-12"></th>
                    </tr>
                  </thead>
                  <tbody className="divide-y divide-ink-100">
                    {competitor.entries
                      .slice()
                      .sort((left, right) => left.service.localeCompare(right.service))
                      .map((entry) => (
                        <tr
                          key={entry.id}
                          className="group cursor-pointer transition hover:bg-accent-50/40"
                          onClick={() => {
                            setEditingEntry(entry);
                            setIsEntryModalOpen(true);
                          }}
                        >
                          <td className="min-w-[16rem]">
                            <div className="font-medium text-ink-900">{entry.service}</div>
                          </td>
                          <td>
                            <div className="flex flex-wrap gap-2">
                              <span className="rounded-full border border-ink-200 bg-ink-50 px-2.5 py-1 text-[11px] font-semibold text-ink-700">
                                {formatBillingModel(entry.billingModel)}
                              </span>
                              {entry.isStartingPrice ? (
                                <span className="rounded-full border border-accent-100 bg-accent-50 px-2.5 py-1 text-[11px] font-semibold text-accent-700">
                                  Starting price
                                </span>
                              ) : null}
                            </div>
                          </td>
                          <td className="whitespace-nowrap font-medium text-ink-900">
                            {formatMoney(entry.price, entry.currency)}
                          </td>
                          <td className="max-w-[28rem]">
                            <span className="text-sm text-ink-600">{entry.note ?? "-"}</span>
                          </td>
                          <td onClick={(event) => event.stopPropagation()}>
                            <div className="flex justify-end gap-1 opacity-0 transition group-hover:opacity-100 group-focus-within:opacity-100">
                              <IconButton
                                icon={<EditIcon />}
                                label="Edit pricing row"
                                onClick={() => {
                                  setEditingEntry(entry);
                                  setIsEntryModalOpen(true);
                                }}
                              />
                              <IconButton
                                icon={<TrashIcon />}
                                label="Delete pricing row"
                                variant="danger"
                                onClick={() => void handleDeleteEntry(entry)}
                              />
                            </div>
                          </td>
                        </tr>
                      ))}
                  </tbody>
                </table>
              </div>
            ) : (
              <div className="px-6 py-10">
                <EmptyState
                  title="No pricing rows yet"
                  description="Add the first captured service for this competitor to build out the benchmark."
                />
              </div>
            )}
          </section>
        </>
      ) : (
        <EmptyState
          title="Competitor not found"
          description="We couldn't load this competitor from the selected analysis."
        />
      )}

      <PricingCompetitorFormModal
        isOpen={isCompetitorModalOpen}
        initialCompetitor={editingCompetitor}
        nextSortOrder={analysisState.data?.competitors.length ?? 0}
        onClose={() => {
          setIsCompetitorModalOpen(false);
          setEditingCompetitor(null);
        }}
        onSubmit={handleCompetitorSubmit}
      />

      <PricingEntryFormModal
        isOpen={isEntryModalOpen}
        initialEntry={editingEntry}
        onClose={() => {
          setIsEntryModalOpen(false);
          setEditingEntry(null);
        }}
        onSubmit={handleEntrySubmit}
      />
    </AppShell>
  );
}
