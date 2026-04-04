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
import { useAsyncData } from "@/hooks/useAsyncData";
import { getApiErrorMessage } from "@/services/api";
import {
  formatBillingModel,
  formatDateTime,
  formatMoney,
  formatUrlHost,
  toSentenceCase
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
  PricingAnalysisDetail,
  PricingBillingModel,
  PricingEntry,
  PricingConfidenceLevel,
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
      return {
        columnLabel: "Package pricing",
        emptyLabel: "No package pricing",
        metricLabel: "Typical package",
        rowLabel: "package rows"
      };
    case "perUnit":
      return {
        columnLabel: "Per-unit pricing",
        emptyLabel: "No per-unit pricing",
        metricLabel: "Typical per-unit",
        rowLabel: "per-unit rows"
      };
    case "monthly":
      return {
        columnLabel: "Monthly pricing",
        emptyLabel: "No monthly pricing",
        metricLabel: "Typical monthly",
        rowLabel: "monthly rows"
      };
    case "hourly":
      return {
        columnLabel: "Hourly pricing",
        emptyLabel: "No hourly pricing",
        metricLabel: "Typical hourly",
        rowLabel: "hourly rows"
      };
    case "addon":
      return {
        columnLabel: "Add-on pricing",
        emptyLabel: "No add-on pricing",
        metricLabel: "Typical add-on",
        rowLabel: "add-on rows"
      };
    default:
      return {
        columnLabel: "Visible pricing",
        emptyLabel: "No visible pricing",
        metricLabel: "Typical visible",
        rowLabel: "visible rows"
      };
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

function pricedEntries(entries: PricingEntry[]) {
  return entries.filter((entry) => entry.price != null);
}

function formatMoneyPrecise(value?: number | null, currency = "CAD"): string {
  if (value == null) {
    return "-";
  }

  return new Intl.NumberFormat(undefined, {
    style: "currency",
    currency,
    minimumFractionDigits: value % 1 === 0 ? 0 : 2,
    maximumFractionDigits: 2
  }).format(value);
}

function parseExtractionNotes(value?: string | null): string[] {
  if (!value) {
    return [];
  }

  try {
    const parsed = JSON.parse(value) as unknown;

    if (Array.isArray(parsed)) {
      return parsed.map((item) => String(item));
    }

    if (parsed && typeof parsed === "object") {
      return Object.entries(parsed as Record<string, unknown>).map(([key, note]) => {
        if (Array.isArray(note)) {
          return `${toSentenceCase(key)}: ${note.join(", ")}`;
        }

        return `${toSentenceCase(key)}: ${String(note)}`;
      });
    }

    return [String(parsed)];
  } catch {
    return [value];
  }
}

function formatConfidenceLabel(value: PricingConfidenceLevel) {
  return value.charAt(0).toUpperCase() + value.slice(1);
}

function CompactMetric({
  label,
  value,
  hint
}: {
  label: string;
  value: string | number;
  hint: string;
}) {
  return (
    <div className="rounded-2xl border border-ink-100 bg-white px-4 py-4 shadow-sm">
      <div className="text-[11px] font-semibold uppercase tracking-[0.2em] text-ink-500">{label}</div>
      <div className="mt-2 text-[28px] font-semibold leading-none text-ink-900">{value}</div>
      <div className="mt-2 text-xs leading-5 text-ink-600">{hint}</div>
    </div>
  );
}

function DistributionPanel({
  title,
  subtitle,
  items
}: {
  title: string;
  subtitle: string;
  items: Array<{ label: string; value: number }>;
}) {
  const maxValue = Math.max(...items.map((item) => item.value), 1);
  const tones = [
    "from-accent-100 via-accent-500 to-accent-700",
    "from-[#dbeafe] via-[#60a5fa] to-[#2563eb]",
    "from-[#ede9fe] via-[#a78bfa] to-[#7c3aed]",
    "from-[#ecfccb] via-[#84cc16] to-[#4d7c0f]",
    "from-[#f3e8ff] via-[#d8b4fe] to-[#9333ea]"
  ];

  return (
    <section className="panel px-5 py-5 sm:px-6">
      <div>
        <h3 className="text-lg font-semibold tracking-tight text-ink-900">{title}</h3>
        <p className="mt-1 text-sm text-ink-600">{subtitle}</p>
      </div>

      <div className="mt-6 space-y-4">
        {items.map((item, index) => {
          const width = Math.max((item.value / maxValue) * 100, item.value > 0 ? 8 : 0);

          return (
            <div key={`${item.label}-${index}`} className="grid grid-cols-[minmax(0,150px)_minmax(0,1fr)_42px] items-center gap-3">
              <div className="text-sm font-medium text-ink-700">{item.label}</div>
              <div className="h-2.5 rounded-full bg-ink-100">
                <div
                  className={`h-full rounded-full bg-gradient-to-r ${tones[index % tones.length]}`}
                  style={{ width: `${width}%` }}
                />
              </div>
              <div className="text-right text-sm font-semibold text-ink-900">{item.value}</div>
            </div>
          );
        })}
      </div>
    </section>
  );
}

function CoveragePanel({
  verifiedCount,
  inferredCount,
  highConfidenceCount,
  mediumConfidenceCount,
  lowConfidenceCount
}: {
  verifiedCount: number;
  inferredCount: number;
  highConfidenceCount: number;
  mediumConfidenceCount: number;
  lowConfidenceCount: number;
}) {
  const total = Math.max(verifiedCount + inferredCount, 1);
  const verifiedDegrees = (verifiedCount / total) * 360;
  const donutStops = `#0f766e 0deg ${verifiedDegrees}deg, #d7e0eb ${verifiedDegrees}deg 360deg`;
  const confidenceRows = [
    { label: "High confidence", value: highConfidenceCount, dot: "bg-[#0f766e]" },
    { label: "Medium confidence", value: mediumConfidenceCount, dot: "bg-[#06b6d4]" },
    { label: "Low confidence", value: lowConfidenceCount, dot: "bg-ink-300" }
  ];

  return (
    <section className="panel px-5 py-5 sm:px-6">
      <div>
        <h3 className="text-lg font-semibold tracking-tight text-ink-900">Coverage profile</h3>
        <p className="mt-1 text-sm text-ink-600">Verified visibility versus inferred-only competitors in this report.</p>
      </div>

      <div className="mt-6 grid gap-6 lg:grid-cols-[180px_minmax(0,1fr)] lg:items-center">
        <div className="mx-auto flex h-44 w-44 items-center justify-center rounded-full bg-ink-50">
          <div
            className="flex h-36 w-36 items-center justify-center rounded-full"
            style={{ background: `conic-gradient(${donutStops})` }}
          >
            <div className="flex h-20 w-20 flex-col items-center justify-center rounded-full bg-white text-center">
              <div className="text-[10px] font-semibold uppercase tracking-[0.18em] text-ink-500">Visible</div>
              <div className="mt-1 text-2xl font-semibold text-ink-900">{verifiedCount}</div>
            </div>
          </div>
        </div>

        <div className="space-y-5">
          <div className="grid grid-cols-2 gap-3">
            <div className="rounded-2xl border border-ink-100 bg-ink-50/70 px-4 py-4">
              <div className="text-[11px] font-semibold uppercase tracking-[0.16em] text-ink-500">Verified</div>
              <div className="mt-2 text-2xl font-semibold text-ink-900">{verifiedCount}</div>
            </div>
            <div className="rounded-2xl border border-ink-100 bg-ink-50/70 px-4 py-4">
              <div className="text-[11px] font-semibold uppercase tracking-[0.16em] text-ink-500">Inferred only</div>
              <div className="mt-2 text-2xl font-semibold text-ink-900">{inferredCount}</div>
            </div>
          </div>

          <div className="space-y-3">
            {confidenceRows.map((row) => (
              <div key={row.label} className="flex items-center gap-3 text-sm">
                <span className={`h-2.5 w-2.5 rounded-full ${row.dot}`} />
                <span className="flex-1 text-ink-700">{row.label}</span>
                <span className="font-semibold text-ink-900">{row.value}</span>
              </div>
            ))}
          </div>
        </div>
      </div>
    </section>
  );
}

function CompetitorBenchmarkPanel({
  competitors,
  billingModel,
  copy
}: {
  competitors: PricingCompetitor[];
  billingModel: PricingBillingModel | null;
  copy: ReturnType<typeof pricingCopy>;
}) {
  const snapshots = competitors
    .map((competitor) => {
      const prices = entriesForModel(competitor.entries, billingModel).map((entry) => entry.price as number);
      const highest = prices.length > 0 ? Math.max(...prices) : null;

      return {
        id: competitor.id,
        name: competitor.name,
        location: competitor.location,
        highest,
        label: competitorRangeLabel(competitor, billingModel)
      };
    })
    .sort((left, right) => (right.highest ?? -1) - (left.highest ?? -1))
    .slice(0, 6);

  const maxValue = Math.max(...snapshots.map((item) => item.highest ?? 0), 1);

  return (
    <section className="panel px-5 py-5 sm:px-6">
      <div>
        <h3 className="text-lg font-semibold tracking-tight text-ink-900">Price benchmark snapshot</h3>
        <p className="mt-1 text-sm text-ink-600">Highest visible price point by competitor, focused on {copy.columnLabel.toLowerCase()}.</p>
      </div>

      <div className="mt-6 space-y-4">
        {snapshots.map((snapshot) => (
          <div key={snapshot.id} className="grid grid-cols-[minmax(0,170px)_minmax(0,1fr)_100px] items-center gap-3">
            <div className="min-w-0">
              <div className="truncate text-sm font-medium text-ink-700">{snapshot.name}</div>
              <div className="truncate text-xs text-ink-500">{snapshot.location}</div>
            </div>
            <div className="h-2.5 rounded-full bg-ink-100">
              <div
                className="h-full rounded-full bg-gradient-to-r from-[#dbeafe] via-[#60a5fa] to-[#2563eb]"
                style={{ width: `${snapshot.highest == null ? 0 : Math.max((snapshot.highest / maxValue) * 100, 8)}%` }}
              />
            </div>
            <div className="text-right text-sm font-semibold text-ink-900">{snapshot.label}</div>
          </div>
        ))}
      </div>
    </section>
  );
}

function ProtocolPanel({
  analysis,
  selectedTemplate,
  promptVariables
}: {
  analysis: PricingAnalysisDetail;
  selectedTemplate: PromptLibraryTemplateListItem | null;
  promptVariables: { industry?: string; location?: string; N?: number | string } | null;
}) {
  const extractionNotes = parseExtractionNotes(analysis.extractionNotesJson).slice(0, 4);

  return (
    <section className="panel px-5 py-5 sm:px-6">
      <div className="flex items-start justify-between gap-4">
        <div>
          <h3 className="text-lg font-semibold tracking-tight text-ink-900">Research protocol</h3>
          <p className="mt-1 text-sm text-ink-600">Prompt strategy, extraction context, and benchmark notes for this market.</p>
        </div>
        <Link href="/settings" className="text-sm font-semibold text-accent-700 hover:text-accent-800">
          Open settings
        </Link>
      </div>

      <div className="mt-5 grid gap-3">
        <div className="rounded-2xl border border-ink-100 bg-ink-50/70 px-4 py-4">
          <div className="text-[11px] font-semibold uppercase tracking-[0.16em] text-ink-500">Prompt template</div>
          <div className="mt-2 text-base font-semibold text-ink-900">{selectedTemplate?.name ?? "No template linked"}</div>
          <div className="mt-2 text-sm leading-6 text-ink-600">
            {selectedTemplate?.description ?? "This benchmark is running without a named prompt template."}
          </div>
        </div>

        <div className="grid gap-3 sm:grid-cols-3">
          <div className="rounded-2xl border border-ink-100 bg-white px-4 py-4">
            <div className="text-[11px] font-semibold uppercase tracking-[0.16em] text-ink-500">Industry</div>
            <div className="mt-2 text-sm font-semibold text-ink-900">{promptVariables?.industry ?? analysis.industry}</div>
          </div>
          <div className="rounded-2xl border border-ink-100 bg-white px-4 py-4">
            <div className="text-[11px] font-semibold uppercase tracking-[0.16em] text-ink-500">Location</div>
            <div className="mt-2 text-sm font-semibold text-ink-900">{promptVariables?.location ?? analysis.location}</div>
          </div>
          <div className="rounded-2xl border border-ink-100 bg-white px-4 py-4">
            <div className="text-[11px] font-semibold uppercase tracking-[0.16em] text-ink-500">Target count</div>
            <div className="mt-2 text-sm font-semibold text-ink-900">{promptVariables?.N ?? "-"}</div>
          </div>
        </div>

        <div className="rounded-2xl border border-ink-100 bg-white px-4 py-4">
          <div className="flex flex-wrap items-center gap-4 text-sm">
            <div>
              <span className="font-semibold text-ink-900">Updated:</span> {formatDateTime(analysis.updatedAtUtc)}
            </div>
            <div>
              <span className="font-semibold text-ink-900">Extraction date:</span>{" "}
              {analysis.extractionDateUtc ? formatDateTime(analysis.extractionDateUtc) : "-"}
            </div>
          </div>

          {extractionNotes.length > 0 ? (
            <div className="mt-4 space-y-2">
              {extractionNotes.map((note) => (
                <div key={note} className="text-sm leading-6 text-ink-600">
                  {note}
                </div>
              ))}
            </div>
          ) : null}
        </div>
      </div>
    </section>
  );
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

  const analysis = analysisState.data;
  const promptVariables = parsePromptVariables(analysis?.promptVariablesJson);
  const selectedTemplate =
    analysis && templateListState.data
      ? templateListState.data.find((template) => template.key === analysis.promptTemplateKey) ?? null
      : null;
  const allEntries = analysis?.competitors.flatMap((competitor) => competitor.entries) ?? [];
  const visibleCompetitors =
    analysis?.competitors.filter((competitor) => competitor.pricingVisible && competitor.sourceType === "firstParty").length ?? 0;
  const inferredCompetitors =
    analysis?.competitors.filter((competitor) => competitor.sourceType !== "firstParty" || !competitor.pricingVisible).length ?? 0;
  const pricedVisibleRows = allEntries.filter((entry) => !entry.isInferred && entry.price != null).length;
  const perUnitRows = allEntries.filter((entry) => entry.billingModel === "perUnit").length;
  const billingOrder: PricingBillingModel[] = ["project", "perUnit", "monthly", "addon", "hourly"];
  const billingDistribution = billingOrder
    .map((billingModel) => ({
      label: formatBillingModel(billingModel),
      value: allEntries.filter((entry) => entry.billingModel === billingModel).length
    }))
    .filter((item) => item.value > 0);
  const confidenceDistribution = {
    high: analysis?.competitors.filter((competitor) => competitor.confidence === "high").length ?? 0,
    medium: analysis?.competitors.filter((competitor) => competitor.confidence === "medium").length ?? 0,
    low: analysis?.competitors.filter((competitor) => competitor.confidence === "low").length ?? 0
  };
  const primaryModel = primaryBillingModel(allEntries);
  const primaryModelEntries = entriesForModel(allEntries, primaryModel);
  const primaryModelCopy = pricingCopy(primaryModel);
  const primaryModelAverage =
    primaryModelEntries.length > 0
      ? primaryModelEntries.reduce((sum, entry) => sum + (entry.price ?? 0), 0) / primaryModelEntries.length
      : null;
  const primaryModelCurrency =
    primaryModelEntries[0]?.currency ?? analysis?.stats.statsCurrency ?? "CAD";

  return (
    <AppShell
      title={analysis?.name ?? "Pricing analysis"}
      description="Read one market as a compact intelligence report with benchmark mix, pricing structure, and competitor-level records."
      actionSlot={actionSlot}
    >
      {notice ? <Notice kind="success" message={notice} /> : null}
      {errorNotice ? <Notice kind="error" message={errorNotice} /> : null}
      {analysisState.error && analysisState.error !== "Waiting for pricing analysis id..." ? (
        <Notice kind="error" message={analysisState.error} />
      ) : null}

      {analysisState.isLoading && !analysis ? (
        <LoadingState label="Loading pricing analysis..." />
      ) : analysis ? (
        <>
          <section className="panel px-5 py-5 sm:px-6">
            <div className="flex flex-col gap-6 xl:flex-row xl:items-end xl:justify-between">
              <div className="min-w-0">
                <div className="inline-flex rounded-full bg-accent-50 px-3 py-1 text-[11px] font-semibold uppercase tracking-[0.2em] text-accent-700">
                  {analysis.industry}
                </div>
                <h3 className="mt-4 max-w-4xl text-[34px] font-semibold leading-[1.04] tracking-tight text-ink-900 sm:text-[42px]">
                  {analysis.name}
                </h3>
                <p className="mt-2 text-sm text-ink-600">{analysis.location}</p>
                {analysis.description ? (
                  <p className="mt-4 max-w-3xl text-sm leading-6 text-ink-700">{analysis.description}</p>
                ) : null}
              </div>

              <div className="grid min-w-[280px] gap-3 rounded-[28px] border border-ink-100 bg-ink-50/70 px-4 py-4 sm:grid-cols-2">
                <div>
                  <div className="text-[11px] font-semibold uppercase tracking-[0.18em] text-ink-500">Competitor records</div>
                  <div className="mt-2 text-3xl font-semibold text-ink-900">{analysis.competitors.length}</div>
                </div>
                <div>
                  <div className="text-[11px] font-semibold uppercase tracking-[0.18em] text-ink-500">Last updated</div>
                  <div className="mt-2 text-sm font-semibold text-ink-900">{formatDateTime(analysis.updatedAtUtc)}</div>
                </div>
              </div>
            </div>
          </section>

          <section className="grid gap-4 xl:grid-cols-5">
            <CompactMetric label="Competitors" value={analysis.stats.competitorCount} hint="Companies included in this market report." />
            <CompactMetric label="Verified" value={visibleCompetitors} hint="First-party pricing visible on a live source page." />
            <CompactMetric label="Inferred" value={inferredCompetitors} hint="Benchmarks without public pricing on the source site." />
            <CompactMetric label="Pricing rows" value={pricedVisibleRows} hint={`${perUnitRows} per-unit rows currently normalized.`} />
            <CompactMetric
              label={primaryModelCopy.metricLabel}
              value={formatMoneyPrecise(primaryModelAverage, primaryModelCurrency)}
              hint={`${primaryModelEntries.length} ${primaryModelCopy.rowLabel} in the current benchmark mix.`}
            />
          </section>

          <section className="grid gap-4 xl:grid-cols-[minmax(0,1.15fr)_minmax(0,0.9fr)]">
            <DistributionPanel
              title="Pricing row distribution"
              subtitle="A quick read on how this market expresses pricing across packages, memberships, add-ons, and per-unit rows."
              items={billingDistribution}
            />
            <CoveragePanel
              verifiedCount={visibleCompetitors}
              inferredCount={inferredCompetitors}
              highConfidenceCount={confidenceDistribution.high}
              mediumConfidenceCount={confidenceDistribution.medium}
              lowConfidenceCount={confidenceDistribution.low}
            />
          </section>

          <section className="grid gap-4 xl:grid-cols-[minmax(0,1.05fr)_minmax(0,0.95fr)]">
            <CompetitorBenchmarkPanel competitors={analysis.competitors} billingModel={primaryModel} copy={primaryModelCopy} />
            <ProtocolPanel analysis={analysis} selectedTemplate={selectedTemplate} promptVariables={promptVariables} />
          </section>

          {analysis.competitors.length > 0 ? (
            <section className="table-shell overflow-hidden">
              <div className="flex flex-col gap-4 border-b border-ink-200 px-5 py-5 sm:flex-row sm:items-end sm:justify-between sm:px-6">
                <div>
                  <h3 className="text-lg font-semibold tracking-tight text-ink-900">Competitor records</h3>
                  <p className="mt-1 text-sm text-ink-600">
                    Open a company to inspect its actual services, notes, and pricing rows.
                  </p>
                </div>
                <div className="text-[11px] font-semibold uppercase tracking-[0.18em] text-ink-500">
                  Compact competitor view
                </div>
              </div>

              <div className="hidden grid-cols-[minmax(0,1.75fr)_minmax(0,1.2fr)_minmax(0,0.95fr)_minmax(0,0.95fr)_minmax(0,0.8fr)_44px] gap-4 border-b border-ink-100 bg-ink-50/70 px-5 py-3 text-[11px] font-semibold uppercase tracking-[0.16em] text-ink-500 md:grid md:px-6">
                <div>Competitor</div>
                <div>Market</div>
                <div>{primaryModelCopy.columnLabel}</div>
                <div>Coverage</div>
                <div>Confidence</div>
                <div></div>
              </div>

              <div className="divide-y divide-ink-100">
                {analysis.competitors.map((competitor) => {
                  const primaryEntriesForCompetitor = entriesForModel(competitor.entries, primaryModel);
                  const nonProjectCount = competitor.entries.filter((entry) => entry.billingModel !== "project").length;

                  return (
                    <Link
                      key={competitor.id}
                      href={`/pricing-analyses/${analysis.id}/competitors/${competitor.id}`}
                      className="group block px-5 py-5 transition hover:bg-accent-50/40 md:px-6"
                    >
                      <div className="grid gap-4 md:grid-cols-[minmax(0,1.75fr)_minmax(0,1.2fr)_minmax(0,0.95fr)_minmax(0,0.95fr)_minmax(0,0.8fr)_44px] md:items-start">
                        <div className="min-w-0">
                          <div className="font-semibold text-ink-900 transition group-hover:text-accent-700">
                            {competitor.name}
                          </div>
                          <div className="mt-1 text-sm text-ink-600">Click to inspect services</div>
                          <div className="mt-2 text-sm text-accent-700">
                            {formatUrlHost(competitor.website || competitor.sourceUrl)}
                          </div>
                        </div>

                        <div className="min-w-0 text-sm text-ink-700">{competitor.location}</div>

                        <div className="min-w-0">
                          <div className="text-sm font-semibold text-ink-900">{competitorRangeLabel(competitor, primaryModel)}</div>
                          <div className="mt-1 text-xs text-ink-500">
                            {primaryEntriesForCompetitor.length} {primaryModelCopy.rowLabel}
                          </div>
                        </div>

                        <div className="min-w-0">
                          <div className="text-sm font-semibold text-ink-900">{competitor.entries.length} services</div>
                          <div className="mt-1 text-xs text-ink-500">{nonProjectCount} non-project</div>
                        </div>

                        <div className="min-w-0">
                          <div className="inline-flex rounded-full border border-ink-200 bg-white px-2.5 py-1 text-xs font-semibold text-ink-700">
                            {formatConfidenceLabel(competitor.confidence)}
                          </div>
                          <div className="mt-2 text-xs text-ink-500">
                            {competitor.pricingVisible ? "Public pricing visible" : "Inferred only"}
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
