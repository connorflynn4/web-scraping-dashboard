import Link from "next/link";
import { useMemo, useState } from "react";

import { PricingAnalysisFormModal } from "@/components/forms/PricingAnalysisFormModal";
import { AppShell } from "@/components/layout/AppShell";
import { Button } from "@/components/ui/Button";
import { EmptyState } from "@/components/ui/EmptyState";
import { LoadingState } from "@/components/ui/LoadingState";
import { Notice } from "@/components/ui/Notice";
import { StatCard } from "@/components/ui/StatCard";
import { useAsyncData } from "@/hooks/useAsyncData";
import { getApiErrorMessage } from "@/services/api";
import { createPricingAnalysis, getPricingAnalyses } from "@/services/pricingAnalysisService";
import { formatDateTime } from "@/services/formatters";
import type { CreateOrUpdatePricingAnalysisRequest } from "@/types/api";

type NoticeState = { kind: "success" | "error"; message: string } | null;

export default function PricingAnalysesPage() {
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [notice, setNotice] = useState<NoticeState>(null);

  const analysesState = useAsyncData(async () => getPricingAnalyses(), []);

  const summary = useMemo(() => {
    const analyses = analysesState.data ?? [];
    return {
      analyses: analyses.length,
      competitors: analyses.reduce((total, analysis) => total + analysis.competitorCount, 0),
      entries: analyses.reduce((total, analysis) => total + analysis.entryCount, 0)
    };
  }, [analysesState.data]);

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
      description="Build market benchmarks, compare competitor offers, and export structured pricing data for strategy, sales, and client reporting."
      actionSlot={
        <Button variant="secondary" onClick={() => setIsModalOpen(true)}>
          New analysis
        </Button>
      }
    >
      {notice ? <Notice kind={notice.kind} message={notice.message} /> : null}
      {analysesState.error ? <Notice kind="error" message={analysesState.error} /> : null}

      <section className="grid gap-4 xl:grid-cols-3">
        <StatCard label="Analyses" value={summary.analyses} hint="Named markets available to benchmark" />
        <StatCard
          label="Competitors tracked"
          value={summary.competitors}
          hint="Public companies included across all analyses"
        />
        <StatCard
          label="Pricing rows"
          value={summary.entries}
          hint="Packages, retainers, add-ons, and hourly rates captured"
        />
      </section>

      {analysesState.isLoading && !analysesState.data ? (
        <LoadingState label="Loading pricing analyses..." />
      ) : (analysesState.data ?? []).length > 0 ? (
        <section className="grid gap-4 xl:grid-cols-2">
          {(analysesState.data ?? []).map((analysis) => (
            <Link
              key={analysis.id}
              href={`/pricing-analyses/${analysis.id}`}
              className="panel group px-6 py-6 transition hover:-translate-y-0.5 hover:border-accent-200 hover:shadow-[0_18px_40px_-26px_rgba(15,23,42,0.45)]"
            >
              <div className="flex items-start justify-between gap-4">
                <div>
                  <div className="inline-flex rounded-full bg-accent-50 px-3 py-1 text-xs font-semibold uppercase tracking-[0.18em] text-accent-700">
                    {analysis.location}
                  </div>
                  <h3 className="mt-4 text-2xl font-semibold tracking-tight text-ink-900 group-hover:text-accent-700">
                    {analysis.name}
                  </h3>
                  <p className="mt-2 text-sm text-ink-600">{analysis.industry}</p>
                </div>
                <span className="rounded-full border border-ink-200 bg-white px-3 py-1 text-xs font-semibold text-ink-600">
                  {analysis.competitorCount} competitors
                </span>
              </div>

              <div className="mt-6 grid gap-3 sm:grid-cols-3">
                <div className="rounded-2xl border border-ink-100 bg-ink-50/70 px-4 py-4">
                  <div className="text-xs font-semibold uppercase tracking-[0.16em] text-ink-500">Pricing rows</div>
                  <div className="mt-2 text-2xl font-semibold text-ink-900">{analysis.entryCount}</div>
                </div>
                <div className="rounded-2xl border border-ink-100 bg-ink-50/70 px-4 py-4">
                  <div className="text-xs font-semibold uppercase tracking-[0.16em] text-ink-500">Updated</div>
                  <div className="mt-2 text-sm font-semibold text-ink-900">
                    {formatDateTime(analysis.updatedAtUtc)}
                  </div>
                </div>
                <div className="rounded-2xl border border-ink-100 bg-ink-50/70 px-4 py-4">
                  <div className="text-xs font-semibold uppercase tracking-[0.16em] text-ink-500">Slug</div>
                  <div className="mt-2 truncate text-sm font-semibold text-ink-900">{analysis.slug}</div>
                </div>
              </div>

              <div className="mt-6 flex items-center justify-between border-t border-ink-100 pt-4">
                <span className="text-sm font-medium text-ink-600">
                  Open benchmark and export data
                </span>
                <span className="text-sm font-semibold text-accent-700">View analysis</span>
              </div>
            </Link>
          ))}
        </section>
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
