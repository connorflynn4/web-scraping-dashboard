import { statusTone, toSentenceCase } from "@/services/formatters";
import type { JobStatus } from "@/types/api";

const badgeClasses = {
  neutral: "bg-sky-100 text-sky-800",
  warning: "bg-amber-100 text-amber-800",
  success: "bg-emerald-100 text-emerald-800",
  danger: "bg-rose-100 text-rose-800"
};

export interface StatusBadgeProps {
  status: JobStatus;
}

export function StatusBadge({ status }: StatusBadgeProps) {
  const tone = statusTone(status);

  return (
    <span
      className={`inline-flex rounded-full px-2.5 py-1 text-xs font-semibold capitalize ${badgeClasses[tone]}`}
    >
      {toSentenceCase(status)}
    </span>
  );
}
