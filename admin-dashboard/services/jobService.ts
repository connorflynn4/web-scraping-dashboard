import { api } from "@/services/api";
import type { CreateJobRequest, JobDetail, JobListItem, RetryJobResponse } from "@/types/api";

export async function getJobs(): Promise<JobListItem[]> {
  const response = await api.get<JobListItem[]>("/api/admin/jobs");
  return response.data;
}

export async function createJob(payload: CreateJobRequest): Promise<JobDetail> {
  const response = await api.post<JobDetail>("/api/admin/jobs", payload);
  return response.data;
}

export async function retryJob(id: string): Promise<RetryJobResponse> {
  const response = await api.post<RetryJobResponse>(`/api/admin/jobs/${id}/retry`);
  return response.data;
}
