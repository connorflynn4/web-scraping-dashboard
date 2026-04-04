export function LoadingState({ label = "Loading..." }: { label?: string }) {
  return (
    <div className="panel flex min-h-48 items-center justify-center px-6 py-10 text-sm font-medium text-ink-700">
      {label}
    </div>
  );
}
