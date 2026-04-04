import type { JobStatus, PricingBillingModel } from "@/types/api";

const dateTimeFormatter = new Intl.DateTimeFormat(undefined, {
  dateStyle: "medium",
  timeStyle: "short"
});

export function formatDateTime(value?: string | null): string {
  if (!value) {
    return "-";
  }

  return dateTimeFormatter.format(new Date(value));
}

export function formatCoordinates(latitude?: number | null, longitude?: number | null): string {
  if (latitude == null || longitude == null) {
    return "No coordinates";
  }

  return `${latitude.toFixed(4)}, ${longitude.toFixed(4)}`;
}

export function formatMoney(value?: number | null, currency = "CAD"): string {
  if (value == null) {
    return "-";
  }

  return new Intl.NumberFormat(undefined, {
    style: "currency",
    currency,
    maximumFractionDigits: 0
  }).format(value);
}

export function formatBillingModel(value: PricingBillingModel): string {
  switch (value) {
    case "project":
      return "Project";
    case "monthly":
      return "Monthly";
    case "hourly":
      return "Hourly";
    case "addon":
      return "Add-on";
    case "perUnit":
      return "Per unit";
  }
}

export function formatUrlHost(value?: string | null): string {
  if (!value) {
    return "-";
  }

  try {
    return new URL(value).hostname.replace(/^www\./, "");
  } catch {
    return value;
  }
}

export function toSentenceCase(value: string): string {
  return value.replace(/([A-Z])/g, " $1").replace(/^./, (char) => char.toUpperCase()).trim();
}

export function statusTone(status: JobStatus): "neutral" | "warning" | "success" | "danger" {
  switch (status) {
    case "pending":
      return "warning";
    case "running":
      return "neutral";
    case "succeeded":
      return "success";
    case "failed":
      return "danger";
  }
}
