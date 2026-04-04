import Link from "next/link";
import { useRouter } from "next/router";
import { useState } from "react";

import { PricingAnalysisFormModal } from "@/components/forms/PricingAnalysisFormModal";
import { PricingCompetitorFormModal } from "@/components/forms/PricingCompetitorFormModal";
import { AppShell } from "@/components/layout/AppShell";
import { EmptyState } from "@/components/ui/EmptyState";
import { IconButton } from "@/components/ui/IconButton";
import { LoadingState } from "@/components/ui/LoadingState";
import { Notice } from "@/components/ui/Notice";
import { StatCard } from "@/components/ui/StatCard";
import { useAsyncData } from "@/hooks/useAsyncData";
import { getApiErrorMessage } from "@/services/api";
import {
  formatDateTime,
  formatMoney,
  formatUrlHost
} from "@/services/formatters";
import { getPromptLibraryTemplates } from "@/services/promptLibraryService";
import {
  createPricingCompetitor,
  deletePricingAnalysis,
  exportPricingAnalysis,
  exportPricingAnalysisExcel,
  getPricingAnalysis,
  updatePricingAnalysis
} from "@/services/pricingAnalysisService";
import type {
  CreateOrUpdatePricingAnalysisRequest,
  CreateOrUpdatePricingCompetitorRequest,
  PricingCompetitor,
  PromptLibraryTemplateListItem
} from "@/types/api";

function ArrowLeftIcon() {
  return (
    <svg viewBox="0 0 20 20" fill="none" className="h-4 w-4">
      <path d="M11.5 4.5L6 10l5.5 5.5" stroke="currentColor" strokeWidth="1.8" strokeLinecap="round" strokeLinejoin="round" />
      <path d="M6.5 10H14" stroke="currentColor" strokeWidth="1.8" strokeLinecap="round" />
    </svg>
  );
}

function DownloadIcon() {
  return (
    <svg viewBox="0 0 20 20" fill="none" className="h-4 w-4">
      <path d="M10 4.5v7" stroke="currentColor" strokeWidth="1.8" strokeLinecap="round" />
      <path d="M7.5 9.5 10 12l2.5-2.5" stroke="currentColor" strokeWidth="1.8" strokeLinecap="round" strokeLinejoin="round" />
      <path d="M4.5 14.5h11" stroke="currentColor" strokeWidth="1.8" strokeLinecap="round" />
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

function ChevronRightIcon() {
  return (
    <svg viewBox="0 0 20 20" fill="none" className="h-4 w-4">
      <path d="M8 5.5 12.5 10 8 14.5" stroke="currentColor" strokeWidth="1.8" strokeLinecap="round" strokeLinejoin="round" />
    </svg>
  );
}

function competitorProjectEntries(competitor: PricingCompetitor) {
  return competitor.entries.filter((entry) => entry.billingModel === "project");
}

function competitorRangeLabel(competitor: PricingCompetitor) {
  const projectEntries = competitorProjectEntries(competitor);

  if (projectEntries.length === 0) {
    return "No project pricing";
  }

  const currency = projectEntries[0]?.currency ?? "CAD";
  const prices = projectEntries.map((entry) => entry.price);
  const min = Math.min(...prices);
  const max = Math.max(...prices);

  if (min === max) {
    return formatMoney(min, currency);
  }

  return `${formatMoney(min, currency)} - ${formatMoney(max, currency)}`;
}

function parsePromptVariables(value?: string | null): { industry?: string; location?: string; N?: number | string } | null {
  if (!value) {
    return null;
  }

  try {
    return JSON.parse(value) as { industry?: string; location?: string; N?: number | string };
  } catch {
    return null;
  }
}

export default function PricingAnalysisDetailPage() {
  const router = useRouter();
  const analysisId = typeof router.query.id === "string" ? router.query.id : "";
  const [notice, setNotice] = useState<string | null>(null);
  const [errorNotice, setErrorNotice] = useState<string | null>(null);
  const [isAnalysisModalOpen, setIsAnalysisModalOpen] = useState(false);
  const [isCompetitorModalOpen, setIsCompetitorModalOpen] = useState(false);
  const [isDeleting, setIsDeleting] = useState(false);

  const templateListState = useAsyncData(async () => getPromptLibraryTemplates(), []);

  const analysisState = useAsyncData(
    async () => {
      if (!analysisId) {
        throw new Error("Waiting for pricing analysis id...");
      }

      return getPricingAnalysis(analysisId);
    },
    [analysisId]
  );

  async function reloadAndClear(message?: string) {
    setNotice(message ?? null);
    setErrorNotice(null);
    await analysisState.reload();
  }

  async function handleAnalysisSubmit(values: CreateOrUpdatePricingAnalysisRequest) {
    if (!analysisId) {
      return;
    }

    try {
      await updatePricingAnalysis(analysisId, values);
      setIsAnalysisModalOpen(false);
      await reloadAndClear("Pricing analysis updated.");
    } catch (caughtError) {
      throw new Error(getApiErrorMessage(caughtError, "Unable to save pricing analysis."));
    }
  }

  async function handleCompetitorSubmit(values: CreateOrUpdatePricingCompetitorRequest) {
    if (!analysisId) {
      return;
    }

    try {
      await createPricingCompetitor(analysisId, values);
      setIsCompetitorModalOpen(false);
      await reloadAndClear("Competitor added.");
    } catch (caughtError) {
      throw new Error(getApiErrorMessage(caughtError, "Unable to save competitor."));
    }
  }

  async function handleDeleteAnalysis() {
    if (!analysisId || !analysisState.data) {
      return;
    }

    if (!window.confirm(`Delete pricing analysis "${analysisState.data.name}"?`)) {
      return;
    }

    setIsDeleting(true);
    setErrorNotice(null);
    setNotice(null);

    try {
      await deletePricingAnalysis(analysisId);
      await router.push("/pricing-analyses");
    } catch (caughtError) {
      setErrorNotice(getApiErrorMessage(caughtError, "Unable to delete pricing analysis."));
    } finally {
      setIsDeleting(false);
    }
  }

  async function handleJsonExport() {
    if (!analysisId || !analysisState.data) {
      return;
    }

    try {
      const exportData = await exportPricingAnalysis(analysisId);
      const json = JSON.stringify(exportData, null, 2);
      const blob = new Blob([json], { type: "application/json" });
      const url = URL.createObjectURL(blob);
      const anchor = document.createElement("a");
      anchor.href = url;
      anchor.download = `${analysisState.data.slug}.json`;
      anchor.click();
      URL.revokeObjectURL(url);
      setNotice("JSON export downloaded.");
      setErrorNotice(null);
    } catch (caughtError) {
      setErrorNotice(getApiErrorMessage(caughtError, "Unable to export pricing analysis."));
    }
  }

  async function handleExcelExport() {
    if (!analysisId || !analysisState.data) {
      return;
    }

    try {
      const blob = await exportPricingAnalysisExcel(analysisId);
      const url = URL.createObjectURL(blob);
      const anchor = document.createElement("a");
      anchor.href = url;
      anchor.download = `${analysisState.data.slug}.xlsx`;
      anchor.click();
      URL.revokeObjectURL(url);
      setNotice("Excel export downloaded.");
      setErrorNotice(null);
    } catch (caughtError) {
      setErrorNotice(getApiErrorMessage(caughtError, "Unable to export Excel file."));
    }
  }

  const actionSlot = (
    <div className="flex flex-wrap items-center gap-2">
      <IconButton icon={<ArrowLeftIcon />} label="Back to analyses" onClick={() => void router.push("/pricing-analyses")}>
        Back
      </IconButton>
      <IconButton icon={<DownloadIcon />} label="Export JSON" onClick={() => void handleJsonExport()} disabled={!analysisState.data}>
        JSON
      </IconButton>
      <IconButton icon={<DownloadIcon />} label="Export Excel" onClick={() => void handleExcelExport()} disabled={!analysisState.data}>
        Excel
      </IconButton>
      <IconButton
        icon={<PlusIcon />}
        label="Add competitor"
        variant="secondary"
        onClick={() => setIsCompetitorModalOpen(true)}
        disabled={!analysisState.data}
      >
        Competitor
      </IconButton>
      <IconButton icon={<EditIcon />} label="Edit analysis" onClick={() => setIsAnalysisModalOpen(true)} disabled={!analysisState.data} />
      <IconButton
        icon={<TrashIcon />}
        label="Delete analysis"
        variant="danger"
        onClick={() => void handleDeleteAnalysis()}
        disabled={isDeleting || !analysisState.data}
      />
    </div>
  );

  return (
    <AppShell
      title={analysisState.data?.name ?? "Pricing analysis"}
      description="Review one market at the competitor level, compare price positioning, and open any company for full service-level detail."
      actionSlot={actionSlot}
    >
      {notice ? <Notice kind="success" message={notice} /> : null}
      {errorNotice ? <Notice kind="error" message={errorNotice} /> : null}
      {analysisState.error && analysisState.error !== "Waiting for pricing analysis id..." ? (
        <Notice kind="error" message={analysisState.error} />
      ) : null}

      {analysisState.isLoading && !analysisState.data ? (
        <LoadingState label="Loading pricing analysis..." />
      ) : analysisState.data ? (
        (() => {
          const analysis = analysisState.data;
          const promptVariables = parsePromptVariables(analysis.promptVariablesJson);
          const selectedTemplate =
            (templateListState.data ?? []).find(
              (template: PromptLibraryTemplateListItem) => template.key === analysis.promptTemplateKey
            ) ?? null;

          return (
        <>
          <section className="panel px-6 py-6">
            <div className="flex flex-col gap-6 lg:flex-row lg:items-end lg:justify-between">
              <div>
                <div className="inline-flex rounded-full border border-accent-100 bg-accent-50 px-3 py-1 text-[11px] font-semibold uppercase tracking-[0.22em] text-accent-700">
                  {analysis.industry}
                </div>
                <h3 className="mt-4 text-3xl font-semibold tracking-tight text-ink-900">
                  {analysis.name}
                </h3>
                <p className="mt-2 text-sm text-ink-600">{analysis.location}</p>
                {analysis.description ? (
                  <p className="mt-4 max-w-3xl text-sm leading-6 text-ink-700">
                    {analysis.description}
                  </p>
                ) : null}
              </div>

              <div className="grid min-w-[260px] gap-3 rounded-2xl border border-ink-100 bg-ink-50/60 px-4 py-4 sm:grid-cols-2">
                <div>
                  <div className="text-[11px] font-semibold uppercase tracking-[0.18em] text-ink-500">Competitor records</div>
                  <div className="mt-2 text-2xl font-semibold text-ink-900">{analysis.competitors.length}</div>
                </div>
                <div>
                  <div className="text-[11px] font-semibold uppercase tracking-[0.18em] text-ink-500">Last updated</div>
                  <div className="mt-2 text-sm font-semibold text-ink-900">{formatDateTime(analysis.updatedAtUtc)}</div>
                </div>
              </div>
            </div>
          </section>

          <section className="grid gap-4 xl:grid-cols-4">
            <StatCard label="Competitors" value={analysis.stats.competitorCount} hint="Named companies in this benchmark" />
            <StatCard
              label="Project Min"
              value={formatMoney(
                analysis.stats.minProjectPrice,
                analysis.stats.statsCurrency ?? "CAD"
              )}
              hint="Lowest public project package"
            />
            <StatCard
              label="Project Avg"
              value={formatMoney(
                analysis.stats.averageProjectPrice,
                analysis.stats.statsCurrency ?? "CAD"
              )}
              hint={`${analysis.stats.projectPriceCount} project rows included`}
            />
            <StatCard
              label="Project Max"
              value={formatMoney(
                analysis.stats.maxProjectPrice,
                analysis.stats.statsCurrency ?? "CAD"
              )}
              hint="Upper public project benchmark"
            />
          </section>

          {selectedTemplate ? (
            <section className="panel px-6 py-6">
              <div className="flex flex-col gap-4 lg:flex-row lg:items-start lg:justify-between">
                <div>
                  <h3 className="text-lg font-semibold tracking-tight text-ink-900">Prompt strategy</h3>
                  <p className="mt-1 text-sm text-ink-600">
                    This analysis is linked to a reusable research prompt so your team can run the same benchmark method consistently across markets.
                  </p>
                </div>
                <Link href="/prompt-library" className="text-sm font-semibold text-accent-700 hover:text-accent-800">
                  Open library
                </Link>
              </div>

              <div className="mt-5 grid gap-4 xl:grid-cols-[minmax(0,1fr)_280px]">
                <div className="rounded-2xl border border-ink-100 bg-ink-50/60 px-4 py-4">
                  <div className="text-[11px] font-semibold uppercase tracking-[0.18em] text-ink-500">Template</div>
                  <div className="mt-2 text-base font-semibold text-ink-900">{selectedTemplate.name}</div>
                  <div className="mt-2 text-sm text-ink-600">{selectedTemplate.description ?? "No description."}</div>
                </div>

                <div className="rounded-2xl border border-ink-100 bg-ink-50/60 px-4 py-4">
                  <div className="text-[11px] font-semibold uppercase tracking-[0.18em] text-ink-500">Variables</div>
                  <div className="mt-3 space-y-2 text-sm text-ink-700">
                    <div><span className="font-semibold text-ink-900">Industry:</span> {promptVariables?.industry ?? analysis.industry}</div>
                    <div><span className="font-semibold text-ink-900">Location:</span> {promptVariables?.location ?? analysis.location}</div>
                    <div><span className="font-semibold text-ink-900">Companies:</span> {promptVariables?.N ?? "-"}</div>
                  </div>
                </div>
              </div>
            </section>
          ) : null}

          {analysis.competitors.length > 0 ? (
            <section className="table-shell overflow-hidden">
              <div className="flex flex-col gap-4 border-b border-ink-200 px-6 py-5 sm:flex-row sm:items-end sm:justify-between">
                <div>
                  <h3 className="text-lg font-semibold tracking-tight text-ink-900">Competitor records</h3>
                  <p className="mt-1 text-sm text-ink-600">
                    {analysis.competitors.length} records in this market. Open a company to review the actual services and price points.
                  </p>
                </div>
                <div className="text-xs font-medium uppercase tracking-[0.18em] text-ink-500">
                  Competitor-first view
                </div>
              </div>

              <div className="hidden grid-cols-[minmax(0,1.8fr)_minmax(0,1.35fr)_minmax(0,1fr)_minmax(0,0.95fr)_44px] gap-4 border-b border-ink-100 bg-ink-50/60 px-6 py-3 text-[11px] font-semibold uppercase tracking-[0.16em] text-ink-500 md:grid">
                <div>Competitor</div>
                <div>Market</div>
                <div>Project pricing</div>
                <div>Coverage</div>
                <div></div>
              </div>

              <div className="divide-y divide-ink-100">
                {analysis.competitors.map((competitor) => {
                  const projectEntries = competitorProjectEntries(competitor);
                  const nonProjectCount = competitor.entries.filter((entry) => entry.billingModel !== "project").length;

                  return (
                    <Link
                      key={competitor.id}
                      href={`/pricing-analyses/${analysis.id}/competitors/${competitor.id}`}
                      className="group block px-6 py-5 transition hover:bg-accent-50/40"
                    >
                      <div className="grid gap-4 md:grid-cols-[minmax(0,1.8fr)_minmax(0,1.35fr)_minmax(0,1fr)_minmax(0,0.95fr)_44px] md:items-start">
                        <div className="min-w-0">
                          <div className="font-semibold text-ink-900 transition group-hover:text-accent-700">
                            {competitor.name}
                          </div>
                          <div className="mt-1 text-sm text-ink-600">
                            Click to inspect services
                          </div>
                          <div className="mt-2 text-sm text-accent-700">
                            {formatUrlHost(competitor.sourceUrl)}
                          </div>
                        </div>

                        <div className="min-w-0">
                          <div className="text-sm font-medium text-ink-900">{competitor.location}</div>
                        </div>

                        <div className="min-w-0">
                          <div className="font-medium text-ink-900">{competitorRangeLabel(competitor)}</div>
                          <div className="mt-1 text-sm text-ink-600">
                            {projectEntries.length} project row{projectEntries.length === 1 ? "" : "s"}
                          </div>
                        </div>

                        <div className="min-w-0">
                          <div className="font-medium text-ink-900">{competitor.entries.length} services</div>
                          <div className="mt-1 text-sm text-ink-600">
                            {nonProjectCount} non-project
                          </div>
                        </div>

                        <div className="hidden md:flex md:justify-end">
                          <span className="inline-flex h-8 w-8 items-center justify-center rounded-full border border-ink-200 bg-white text-ink-500 transition group-hover:border-accent-200 group-hover:text-accent-700">
                            <ChevronRightIcon />
                          </span>
                        </div>
                      </div>
                    </Link>
                  );
                })}
              </div>
            </section>
          ) : (
            <EmptyState
              title="No competitor records yet"
              description="Add a competitor to start building this benchmark."
            />
          )}
        </>
          );
        })()
      ) : (
        <EmptyState
          title="Pricing analysis not found"
          description="We couldn't load this market analysis."
        />
      )}

      <PricingAnalysisFormModal
        isOpen={isAnalysisModalOpen}
        initialAnalysis={analysisState.data}
        onClose={() => setIsAnalysisModalOpen(false)}
        onSubmit={handleAnalysisSubmit}
      />

      <PricingCompetitorFormModal
        isOpen={isCompetitorModalOpen}
        nextSortOrder={analysisState.data?.competitors.length ?? 0}
        onClose={() => setIsCompetitorModalOpen(false)}
        onSubmit={handleCompetitorSubmit}
      />
    </AppShell>
  );
}
