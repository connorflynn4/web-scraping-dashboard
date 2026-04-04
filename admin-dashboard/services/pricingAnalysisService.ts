import { api } from "@/services/api";
import type {
  CreateOrUpdatePricingAnalysisRequest,
  CreateOrUpdatePricingCompetitorRequest,
  CreateOrUpdatePricingEntryRequest,
  PricingAnalysisDetail,
  PricingAnalysisListItem,
  PricingCompetitor,
  PricingEntry,
  PricingExportCompetitor
} from "@/types/api";

export async function getPricingAnalyses(): Promise<PricingAnalysisListItem[]> {
  const response = await api.get<PricingAnalysisListItem[]>("/api/admin/pricing-analyses");
  return response.data;
}

export async function getPricingAnalysis(id: string): Promise<PricingAnalysisDetail> {
  const response = await api.get<PricingAnalysisDetail>(`/api/admin/pricing-analyses/${id}`);
  return response.data;
}

export async function createPricingAnalysis(
  payload: CreateOrUpdatePricingAnalysisRequest
): Promise<PricingAnalysisDetail> {
  const response = await api.post<PricingAnalysisDetail>("/api/admin/pricing-analyses", payload);
  return response.data;
}

export async function updatePricingAnalysis(
  id: string,
  payload: CreateOrUpdatePricingAnalysisRequest
): Promise<PricingAnalysisDetail> {
  const response = await api.put<PricingAnalysisDetail>(`/api/admin/pricing-analyses/${id}`, payload);
  return response.data;
}

export async function deletePricingAnalysis(id: string): Promise<void> {
  await api.delete(`/api/admin/pricing-analyses/${id}`);
}

export async function createPricingCompetitor(
  analysisId: string,
  payload: CreateOrUpdatePricingCompetitorRequest
): Promise<PricingCompetitor> {
  const response = await api.post<PricingCompetitor>(
    `/api/admin/pricing-analyses/${analysisId}/competitors`,
    payload
  );
  return response.data;
}

export async function updatePricingCompetitor(
  competitorId: string,
  payload: CreateOrUpdatePricingCompetitorRequest
): Promise<PricingCompetitor> {
  const response = await api.put<PricingCompetitor>(
    `/api/admin/pricing-competitors/${competitorId}`,
    payload
  );
  return response.data;
}

export async function deletePricingCompetitor(competitorId: string): Promise<void> {
  await api.delete(`/api/admin/pricing-competitors/${competitorId}`);
}

export async function createPricingEntry(
  competitorId: string,
  payload: CreateOrUpdatePricingEntryRequest
): Promise<PricingEntry> {
  const response = await api.post<PricingEntry>(
    `/api/admin/pricing-competitors/${competitorId}/entries`,
    payload
  );
  return response.data;
}

export async function updatePricingEntry(
  entryId: string,
  payload: CreateOrUpdatePricingEntryRequest
): Promise<PricingEntry> {
  const response = await api.put<PricingEntry>(`/api/admin/pricing-entries/${entryId}`, payload);
  return response.data;
}

export async function deletePricingEntry(entryId: string): Promise<void> {
  await api.delete(`/api/admin/pricing-entries/${entryId}`);
}

export async function exportPricingAnalysis(id: string): Promise<PricingExportCompetitor[]> {
  const response = await api.get<PricingExportCompetitor[]>(`/api/admin/pricing-analyses/${id}/export`);
  return response.data;
}

export async function exportPricingAnalysisExcel(id: string): Promise<Blob> {
  const response = await api.get(`/api/admin/pricing-analyses/${id}/export/excel`, {
    responseType: "blob"
  });

  return response.data as Blob;
}
