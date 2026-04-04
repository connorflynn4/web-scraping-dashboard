export interface StatCardProps {
  label: string;
  value: string | number;
  hint?: string;
}

export function StatCard({ label, value, hint }: StatCardProps) {
  return (
    <div className="panel px-5 py-5">
      <p className="text-sm font-semibold uppercase tracking-[0.18em] text-ink-700">{label}</p>
      <p className="mt-4 text-3xl font-bold text-ink-900">{value}</p>
      {hint ? <p className="mt-2 text-sm text-ink-700">{hint}</p> : null}
    </div>
  );
}
