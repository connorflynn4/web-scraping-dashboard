export interface EmptyStateProps {
  title: string;
  description: string;
}

export function EmptyState({ title, description }: EmptyStateProps) {
  return (
    <div className="panel-muted flex min-h-48 flex-col items-center justify-center px-6 py-10 text-center">
      <h3 className="text-lg font-bold text-ink-900">{title}</h3>
      <p className="mt-3 max-w-xl text-sm leading-6 text-ink-700">{description}</p>
    </div>
  );
}
