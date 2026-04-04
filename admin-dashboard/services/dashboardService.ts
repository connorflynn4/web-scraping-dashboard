import { api } from "@/services/api";
import type { DashboardSummary } from "@/types/api";

export async function getDashboardSummary(): Promise<DashboardSummary> {
  const response = await api.get<DashboardSummary>("/api/admin/dashboard/summary");
  return response.data;
}
