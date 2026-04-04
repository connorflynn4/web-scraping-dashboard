import Link from "next/link";
import { useMemo, useState } from "react";

import { PricingAnalysisFormModal } from "@/components/forms/PricingAnalysisFormModal";
import { AppShell } from "@/components/layout/AppShell";
import { Button } from "@/components/ui/Button";
import { EmptyState } from "@/components/ui/EmptyState";
import { LoadingState } from "@/components/ui/LoadingState";
import { Notice } from "@/components/ui/Notice";
import { useAsyncData } from "@/hooks/useAsyncData";
import { getApiErrorMessage } from "@/services/api";
import { formatDateTime } from "@/services/formatters";
import { createPricingAnalysis, getPricingAnalyses } from "@/services/pricingAnalysisService";
import type { PricingAnalysisListItem, CreateOrUpdatePricingAnalysisRequest } from "@/types/api";

type NoticeState = { kind: "success" | "error"; message: string } | null;

function formatCompactNumber(value: number) {
  return new Intl.NumberFormat(undefined, { notation: "compact", maximumFractionDigits: 1 }).format(value);
}

function formatAverage(value: number) {
  return new Intl.NumberFormat(undefined, { maximumFractionDigits: 1 }).format(value);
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
    <div className="px-4 py-4 sm:px-5">
      <div className="text-[11px] font-semibold uppercase tracking-[0.22em] text-ink-500">{label}</div>
      <div className="mt-2 text-[28px] font-semibold leading-none text-ink-900">{value}</div>
      <div className="mt-2 text-xs leading-5 text-ink-600">{hint}</div>
    </div>
  );
}

function AnalysisBarChart({ analyses }: { analyses: PricingAnalysisListItem[] }) {
  const topAnalyses = [...analyses].sort((left, right) => right.entryCount - left.entryCount).slice(0, 6);
  const maxValue = Math.max(...topAnalyses.map((analysis) => analysis.entryCount), 1);

  return (
    <div className="panel px-5 py-5 sm:px-6">
      <div className="flex items-end justify-between gap-4">
        <div>
          <h3 className="text-lg font-semibold tracking-tight text-ink-900">Market depth</h3>
          <p className="mt-1 text-sm text-ink-600">Pricing rows captured across the most developed benchmarks.</p>
        </div>
        <div className="rounded-full bg-ink-50 px-3 py-1 text-[11px] font-semibold uppercase tracking-[0.18em] text-ink-500">
          Row volume
        </div>
      </div>

      <div className="mt-6 space-y-4">
        {topAnalyses.map((analysis) => {
          const width = Math.max((analysis.entryCount / maxValue) * 100, 8);

          return (
            <div key={analysis.id} className="grid grid-cols-[minmax(0,170px)_minmax(0,1fr)_56px] items-center gap-3">
              <div className="truncate text-sm font-medium text-ink-700">{analysis.name}</div>
              <div className="h-2.5 rounded-full bg-ink-100">
                <div
                  className="h-full rounded-full bg-gradient-to-r from-accent-100 via-accent-500 to-accent-700"
                  style={{ width: `${width}%` }}
                />
              </div>
              <div className="text-right text-sm font-semibold text-ink-900">{analysis.entryCount}</div>
            </div>
          );
        })}
      </div>
    </div>
  );
}

function CompetitorMixPanel({ analyses }: { analyses: PricingAnalysisListItem[] }) {
  const topAnalyses = [...analyses].sort((left, right) => right.competitorCount - left.competitorCount).slice(0, 5);
  const totalCompetitors = topAnalyses.reduce((sum, analysis) => sum + analysis.competitorCount, 0);

  const stops =
    totalCompetitors === 0
      ? "rgba(215,224,235,1) 0deg 360deg"
      : topAnalyses
          .reduce(
            (accumulator, analysis, index) => {
              const palette = ["#0f766e", "#06b6d4", "#8b5cf6", "#c4b5fd", "#d7e0eb"];
              const start = accumulator.angle;
              const degrees = (analysis.competitorCount / totalCompetitors) * 360;
              const end = start + degrees;
              accumulator.segments.push(`${palette[index] ?? "#d7e0eb"} ${start}deg ${end}deg`);
              accumulator.angle = end;
              return accumulator;
            },
            { angle: 0, segments: [] as string[] }
          )
          .segments.join(", ");

  return (
    <div className="panel px-5 py-5 sm:px-6">
      <div className="flex items-end justify-between gap-4">
        <div>
          <h3 className="text-lg font-semibold tracking-tight text-ink-900">Competitor mix</h3>
          <p className="mt-1 text-sm text-ink-600">Where the current benchmark coverage is concentrated.</p>
        </div>
        <div className="rounded-full bg-accent-50 px-3 py-1 text-[11px] font-semibold uppercase tracking-[0.18em] text-accent-700">
          Top markets
        </div>
      </div>

      <div className="mt-6 grid gap-6 lg:grid-cols-[minmax(0,1fr)_180px] lg:items-center">
        <div className="space-y-3">
          {topAnalyses.map((analysis, index) => {
            const palette = ["bg-[#0f766e]", "bg-[#06b6d4]", "bg-[#8b5cf6]", "bg-[#c4b5fd]", "bg-ink-200"];
            const share = totalCompetitors === 0 ? 0 : Math.round((analysis.competitorCount / totalCompetitors) * 100);

            return (
              <div key={analysis.id} className="flex items-center gap-3 text-sm">
                <span className={`h-2.5 w-2.5 rounded-full ${palette[index] ?? "bg-ink-200"}`} />
                <span className="min-w-0 flex-1 truncate text-ink-700">{analysis.name}</span>
                <span className="font-semibold text-ink-900">{analysis.competitorCount}</span>
                <span className="w-10 text-right text-ink-500">{share}%</span>
              </div>
            );
          })}
        </div>

        <div className="mx-auto flex h-44 w-44 items-center justify-center rounded-full bg-ink-50">
          <div
            className="flex h-36 w-36 items-center justify-center rounded-full"
            style={{ background: `conic-gradient(${stops})` }}
          >
            <div className="flex h-20 w-20 flex-col items-center justify-center rounded-full bg-white text-center">
              <div className="text-[10px] font-semibold uppercase tracking-[0.18em] text-ink-500">Tracked</div>
              <div className="mt-1 text-2xl font-semibold text-ink-900">{totalCompetitors}</div>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
}

function AnalysisCard({ analysis }: { analysis: PricingAnalysisListItem }) {
  return (
    <Link
      href={`/pricing-analyses/${analysis.id}`}
      className="panel group px-5 py-5 transition hover:-translate-y-0.5 hover:border-accent-200 hover:shadow-[0_18px_40px_-26px_rgba(15,23,42,0.45)]"
    >
      <div className="flex items-start justify-between gap-4">
        <div className="min-w-0">
          <div className="inline-flex rounded-full bg-accent-50 px-3 py-1 text-[11px] font-semibold uppercase tracking-[0.2em] text-accent-700">
            {analysis.location}
          </div>
          <h3 className="mt-4 text-[31px] font-semibold leading-[1.05] tracking-tight text-ink-900 group-hover:text-accent-700 sm:text-[35px]">
            {analysis.name}
          </h3>
          <p className="mt-2 text-sm text-ink-600">{analysis.industry}</p>
        </div>
        <div className="rounded-2xl border border-ink-200 bg-white px-3 py-2 text-right shadow-sm">
          <div className="text-xl font-semibold text-ink-900">{analysis.competitorCount}</div>
          <div className="text-xs text-ink-500">competitors</div>
        </div>
      </div>

      <div className="mt-5 grid gap-3 sm:grid-cols-3">
        <div className="rounded-2xl border border-ink-100 bg-ink-50/70 px-4 py-3.5">
          <div className="text-[11px] font-semibold uppercase tracking-[0.16em] text-ink-500">Pricing rows</div>
          <div className="mt-2 text-2xl font-semibold text-ink-900">{analysis.entryCount}</div>
        </div>
        <div className="rounded-2xl border border-ink-100 bg-ink-50/70 px-4 py-3.5">
          <div className="text-[11px] font-semibold uppercase tracking-[0.16em] text-ink-500">Updated</div>
          <div className="mt-2 text-sm font-semibold text-ink-900">{formatDateTime(analysis.updatedAtUtc)}</div>
        </div>
        <div className="rounded-2xl border border-ink-100 bg-ink-50/70 px-4 py-3.5">
          <div className="text-[11px] font-semibold uppercase tracking-[0.16em] text-ink-500">Slug</div>
          <div className="mt-2 truncate text-sm font-semibold text-ink-900">{analysis.slug}</div>
        </div>
      </div>

      <div className="mt-5 flex items-center justify-between border-t border-ink-100 pt-4 text-sm">
        <span className="text-ink-600">Open benchmark and export data</span>
        <span className="font-semibold text-accent-700">View analysis</span>
      </div>
    </Link>
  );
}

export default function PricingAnalysesPage() {
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [notice, setNotice] = useState<NoticeState>(null);
  const [industryFilter, setIndustryFilter] = useState("all");

  const analysesState = useAsyncData(async () => getPricingAnalyses(), []);

  const industries = useMemo(() => {
    const values = new Set((analysesState.data ?? []).map((analysis) => analysis.industry));
    return ["all", ...Array.from(values)];
  }, [analysesState.data]);

  const filteredAnalyses = useMemo(() => {
    const analyses = analysesState.data ?? [];
    if (industryFilter === "all") {
      return analyses;
    }

    return analyses.filter((analysis) => analysis.industry === industryFilter);
  }, [analysesState.data, industryFilter]);

  const summary = useMemo(() => {
    const analyses = filteredAnalyses;
    const marketCount = analyses.length;
    const competitors = analyses.reduce((total, analysis) => total + analysis.competitorCount, 0);
    const entries = analyses.reduce((total, analysis) => total + analysis.entryCount, 0);
    const averageRows = marketCount === 0 ? 0 : entries / marketCount;
    const lastUpdated =
      analyses.length === 0
        ? null
        : [...analyses].sort((left, right) => Date.parse(right.updatedAtUtc) - Date.parse(left.updatedAtUtc))[0]?.updatedAtUtc ?? null;

    return { marketCount, competitors, entries, averageRows, lastUpdated };
  }, [filteredAnalyses]);

  async function handleSubmit(values: CreateOrUpdatePricingAnalysisRequest) {
    try {
      await createPricingAnalysis(values);
      setNotice({ kind: "success", message: "Pricing analysis created." });
      setIsModalOpen(false);
      await analysesState.reload();
    } catch (caughtError) {
      throw new Error(getApiErrorMessage(caughtError, "Unable to save pricing analysis."));
    }
  }

  return (
    <AppShell
      title="Pricing Intelligence"
      description="Compare markets, monitor coverage quality, and open any benchmark as a compact analytics report for strategy and client delivery."
      actionSlot={
        <Button variant="secondary" onClick={() => setIsModalOpen(true)}>
          New analysis
        </Button>
      }
    >
      {notice ? <Notice kind={notice.kind} message={notice.message} /> : null}
      {analysesState.error ? <Notice kind="error" message={analysesState.error} /> : null}

      <section className="panel overflow-hidden px-0 py-0">
        <div className="grid divide-y divide-ink-100 sm:grid-cols-2 sm:divide-x sm:divide-y-0 xl:grid-cols-4">
          <CompactMetric
            label="Markets"
            value={summary.marketCount}
            hint="Benchmarks currently available to your team."
          />
          <CompactMetric
            label="Competitors"
            value={formatCompactNumber(summary.competitors)}
            hint="Named competitors tracked across the current view."
          />
          <CompactMetric
            label="Pricing rows"
            value={formatCompactNumber(summary.entries)}
            hint="Verified and modeled pricing records captured."
          />
          <CompactMetric
            label="Rows per market"
            value={formatAverage(summary.averageRows)}
            hint={summary.lastUpdated ? `Latest refresh ${formatDateTime(summary.lastUpdated)}` : "Waiting for first market"}
          />
        </div>
      </section>

      <section className="flex flex-wrap items-center gap-2">
        {industries.map((industry) => {
          const active = industryFilter === industry;
          const label = industry === "all" ? "All markets" : industry;

          return (
            <button
              key={industry}
              type="button"
              onClick={() => setIndustryFilter(industry)}
              className={`rounded-full border px-3 py-1.5 text-sm font-medium transition ${
                active
                  ? "border-accent-200 bg-white text-accent-800 shadow-sm"
                  : "border-transparent bg-white/60 text-ink-600 hover:border-ink-200 hover:bg-white"
              }`}
            >
              {label}
            </button>
          );
        })}
      </section>

      {analysesState.isLoading && !analysesState.data ? (
        <LoadingState label="Loading pricing analyses..." />
      ) : filteredAnalyses.length > 0 ? (
        <>
          <section className="grid gap-4 xl:grid-cols-[minmax(0,1.15fr)_minmax(0,0.95fr)]">
            <AnalysisBarChart analyses={filteredAnalyses} />
            <CompetitorMixPanel analyses={filteredAnalyses} />
          </section>

          <section className="grid gap-4 xl:grid-cols-2">
            {filteredAnalyses.map((analysis) => (
              <AnalysisCard key={analysis.id} analysis={analysis} />
            ))}
          </section>
        </>
      ) : (
        <EmptyState
          title="No pricing analyses yet"
          description="Create an analysis to benchmark a market and compare public pricing across competitors."
        />
      )}

      <PricingAnalysisFormModal
        isOpen={isModalOpen}
        onClose={() => setIsModalOpen(false)}
        onSubmit={handleSubmit}
      />
    </AppShell>
  );
}
