import { api } from "@/services/api";
import type {
  CompanyDetail,
  CompanyListItem,
  CompanyLocationListItem,
  CompanySyncQueuedResponse,
  CreateOrUpdateCompanyRequest,
  ToggleCompanyResponse
} from "@/types/api";

export async function getCompanies(): Promise<CompanyListItem[]> {
  const response = await api.get<CompanyListItem[]>("/api/admin/companies");
  return response.data;
}

export async function getCompany(id: string): Promise<CompanyDetail> {
  const response = await api.get<CompanyDetail>(`/api/admin/companies/${id}`);
  return response.data;
}

export async function getCompanyLocations(id: string): Promise<CompanyLocationListItem[]> {
  const response = await api.get<CompanyLocationListItem[]>(`/api/admin/companies/${id}/locations`);
  return response.data;
}

export async function createCompany(payload: CreateOrUpdateCompanyRequest): Promise<CompanyDetail> {
  const response = await api.post<CompanyDetail>("/api/admin/companies", payload);
  return response.data;
}

export async function updateCompany(
  id: string,
  payload: CreateOrUpdateCompanyRequest
): Promise<CompanyDetail> {
  const response = await api.put<CompanyDetail>(`/api/admin/companies/${id}`, payload);
  return response.data;
}

export async function toggleCompany(id: string): Promise<ToggleCompanyResponse> {
  const response = await api.patch<ToggleCompanyResponse>(`/api/admin/companies/${id}/toggle`);
  return response.data;
}

export async function syncCompany(id: string): Promise<CompanySyncQueuedResponse> {
  const response = await api.post<CompanySyncQueuedResponse>(`/api/admin/companies/${id}/sync`);
  return response.data;
}
