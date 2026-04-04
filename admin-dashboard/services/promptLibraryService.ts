import { api } from "@/services/api";
import type {
  CreateOrUpdatePromptLibraryTemplateRequest,
  PromptLibraryTemplateDetail,
  PromptLibraryTemplateListItem
} from "@/types/api";

export async function getPromptLibraryTemplates(): Promise<PromptLibraryTemplateListItem[]> {
  const response = await api.get<PromptLibraryTemplateListItem[]>("/api/admin/prompt-library/templates");
  return response.data;
}

export async function getPromptLibraryTemplate(id: string): Promise<PromptLibraryTemplateDetail> {
  const response = await api.get<PromptLibraryTemplateDetail>(`/api/admin/prompt-library/templates/${id}`);
  return response.data;
}

export async function createPromptLibraryTemplate(
  payload: CreateOrUpdatePromptLibraryTemplateRequest
): Promise<PromptLibraryTemplateDetail> {
  const response = await api.post<PromptLibraryTemplateDetail>("/api/admin/prompt-library/templates", payload);
  return response.data;
}

export async function updatePromptLibraryTemplate(
  id: string,
  payload: CreateOrUpdatePromptLibraryTemplateRequest
): Promise<PromptLibraryTemplateDetail> {
  const response = await api.put<PromptLibraryTemplateDetail>(`/api/admin/prompt-library/templates/${id}`, payload);
  return response.data;
}

export async function deletePromptLibraryTemplate(id: string): Promise<void> {
  await api.delete(`/api/admin/prompt-library/templates/${id}`);
}
