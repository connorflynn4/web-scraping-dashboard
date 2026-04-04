import { api } from "@/services/api";
import type { ResultListItem } from "@/types/api";

export async function getResults(filters?: {
  sourceId?: string;
  companyId?: string;
}): Promise<ResultListItem[]> {
  const response = await api.get<ResultListItem[]>("/api/admin/results", {
    params: {
      ...(filters?.sourceId ? { sourceId: filters.sourceId } : {}),
      ...(filters?.companyId ? { companyId: filters.companyId } : {})
    }
  });
  return response.data;
}
