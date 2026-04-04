import { AppShell } from "@/components/layout/AppShell";

export default function HelpPage() {
  return (
    <AppShell
      title="Help"
      description="Platform guidance for pricing intelligence, prompt governance, and operational workflows."
    >
      <section className="grid gap-4 xl:grid-cols-3">
        <article className="panel px-6 py-6 xl:col-span-2">
          <div className="text-[11px] font-semibold uppercase tracking-[0.18em] text-ink-500">Best practices</div>
          <h3 className="mt-3 text-xl font-semibold text-ink-900">Keep pricing research production-safe</h3>
          <div className="mt-4 space-y-3 text-sm leading-6 text-ink-700">
            <p>Use first-party source pages whenever possible and keep one canonical source URL per competitor record.</p>
            <p>Keep inferred pricing out of visible pricing rows. If a market needs estimation, store it as inferred range data only.</p>
            <p>Review new prompt variants in Settings before using them across client-facing analyses or exports.</p>
          </div>
        </article>

        <article className="panel px-6 py-6">
          <div className="text-[11px] font-semibold uppercase tracking-[0.18em] text-ink-500">Need support?</div>
          <div className="mt-4 space-y-3 text-sm leading-6 text-ink-700">
            <p>Use Settings to manage prompt templates and workspace defaults.</p>
            <p>Use Pricing Intelligence to review competitor-first benchmarks and export records for delivery.</p>
            <p>Use Runs to validate ingestion and troubleshoot collection jobs before reporting externally.</p>
          </div>
        </article>
      </section>
    </AppShell>
  );
}
