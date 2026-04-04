import { api } from "@/services/api";
import type {
  CreateOrUpdateSourceRequest,
  SourceDetail,
  SourceListItem,
  ToggleSourceResponse
} from "@/types/api";

export async function getSources(): Promise<SourceListItem[]> {
  const response = await api.get<SourceListItem[]>("/api/admin/sources");
  return response.data;
}

export async function getSource(id: string): Promise<SourceDetail> {
  const response = await api.get<SourceDetail>(`/api/admin/sources/${id}`);
  return response.data;
}

export async function createSource(payload: CreateOrUpdateSourceRequest): Promise<SourceDetail> {
  const response = await api.post<SourceDetail>("/api/admin/sources", payload);
  return response.data;
}

export async function updateSource(
  id: string,
  payload: CreateOrUpdateSourceRequest
): Promise<SourceDetail> {
  const response = await api.put<SourceDetail>(`/api/admin/sources/${id}`, payload);
  return response.data;
}

export async function toggleSource(id: string): Promise<ToggleSourceResponse> {
  const response = await api.patch<ToggleSourceResponse>(`/api/admin/sources/${id}/toggle`);
  return response.data;
}
