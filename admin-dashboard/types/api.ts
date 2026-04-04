export type SourceType = "staticHtml" | "jsRendered" | "apiDriven";
export type ExtractionMode = "deterministic" | "ai" | "hybrid";
export type SchemaType = "location";
export type JobStatus = "pending" | "running" | "succeeded" | "failed";
export type PricingBillingModel = "project" | "monthly" | "hourly" | "addon" | "perUnit";
export type PricingVisibilityType = "navVisible" | "pageVisible" | "hiddenPage" | "notFound";
export type PricingResearchModel = "fixed" | "startingAt" | "range" | "customQuote";
export type PricingSourceType = "firstParty" | "thirdParty" | "inferredOnly";
export type PricingConfidenceLevel = "high" | "medium" | "low";
export type PricingInferredTier = "low" | "mid" | "high";

export interface RecentJob {
  id: string;
  companyId: string;
  companyName: string;
  status: JobStatus;
  attemptCount: number;
  triggeredBy: string;
  createdAtUtc: string;
  startedAtUtc?: string | null;
  finishedAtUtc?: string | null;
  errorMessage?: string | null;
}

export interface DashboardSummary {
  totalCompanies: number;
  activeCompanies: number;
  totalLocations: number;
  syncJobsToday: number;
  pendingSyncJobs: number;
  runningSyncJobs: number;
  succeededSyncJobs: number;
  failedSyncJobs: number;
  recentSyncJobs: RecentJob[];
}

export interface ExtractionProfile {
  id: string;
  sourceId: string;
  mode: ExtractionMode;
  schemaType: SchemaType;
  schemaDefinitionJson: string;
  exampleInput?: string | null;
  exampleOutput?: string | null;
  promptInstructions?: string | null;
  createdAtUtc: string;
}

export interface SourceListItem {
  id: string;
  name: string;
  baseUrl: string;
  sourceType: SourceType;
  isActive: boolean;
  createdAtUtc: string;
  extractionMode?: ExtractionMode | null;
  latestJobStatus?: JobStatus | null;
}

export interface SourceDetail {
  id: string;
  name: string;
  baseUrl: string;
  sourceType: SourceType;
  isActive: boolean;
  createdAtUtc: string;
  totalJobs: number;
  totalResults: number;
  extractionProfile?: ExtractionProfile | null;
}

export interface CreateOrUpdateSourceRequest {
  name: string;
  baseUrl: string;
  sourceType: SourceType;
  isActive: boolean;
  extractionMode: ExtractionMode;
  schemaType: SchemaType;
  schemaDefinitionJson: string;
  exampleInput?: string | null;
  exampleOutput?: string | null;
  promptInstructions?: string | null;
}

export interface ToggleSourceResponse {
  id: string;
  isActive: boolean;
}

export interface CompanyListItem {
  id: string;
  name: string;
  industry: string;
  slug: string;
  website: string;
  adapterKey: string;
  isActive: boolean;
  createdAtUtc: string;
  lastSyncedAtUtc?: string | null;
  lastSyncJobId?: string | null;
  latestJobStatus?: JobStatus | null;
  locationCount: number;
}

export interface CompanyDetail {
  id: string;
  sourceId: string;
  name: string;
  industry: string;
  slug: string;
  website: string;
  adapterKey: string;
  isActive: boolean;
  createdAtUtc: string;
  lastSyncedAtUtc?: string | null;
  lastSyncJobId?: string | null;
  latestJobStatus?: JobStatus | null;
  locationCount: number;
}

export interface CreateOrUpdateCompanyRequest {
  name: string;
  industry: string;
  slug: string;
  website: string;
  adapterKey: string;
  isActive: boolean;
}

export interface ToggleCompanyResponse {
  id: string;
  isActive: boolean;
}

export interface CompanySyncQueuedResponse {
  companyId: string;
  jobId: string;
  status: JobStatus;
  createdAtUtc: string;
}

export interface CompanyLocationListItem {
  id: string;
  companyId: string;
  externalId?: string | null;
  locationName?: string | null;
  street?: string | null;
  city?: string | null;
  region?: string | null;
  postalCode?: string | null;
  country?: string | null;
  phone?: string | null;
  hoursJson?: string | null;
  latitude?: number | null;
  longitude?: number | null;
  rawJson?: string | null;
  isActive: boolean;
  createdAtUtc: string;
  updatedAtUtc: string;
}

export interface PricingAnalysisListItem {
  id: string;
  name: string;
  slug: string;
  industry: string;
  location: string;
  updatedAtUtc: string;
  competitorCount: number;
  entryCount: number;
}

export interface PricingAnalysisStats {
  competitorCount: number;
  entryCount: number;
  projectPriceCount: number;
  minProjectPrice?: number | null;
  maxProjectPrice?: number | null;
  averageProjectPrice?: number | null;
  statsCurrency?: string | null;
}

export interface PricingEntry {
  id: string;
  pricingCompetitorId: string;
  service: string;
  price?: number | null;
  currency: string;
  billingModel: PricingBillingModel;
  isStartingPrice: boolean;
  sourceUrl?: string | null;
  sourceType: PricingSourceType;
  visibilityType: PricingVisibilityType;
  isInferred: boolean;
  note?: string | null;
}

export interface PricingInferred {
  tier?: PricingInferredTier | null;
  estimatedRange: number[];
}

export interface PricingCompetitor {
  id: string;
  pricingAnalysisId: string;
  name: string;
  website: string;
  location: string;
  sourceUrl: string;
  pricingVisible: boolean;
  visibilityType: PricingVisibilityType;
  pricingModel: PricingResearchModel;
  priceMin?: number | null;
  priceMax?: number | null;
  sourceType: PricingSourceType;
  confidence: PricingConfidenceLevel;
  inferred: PricingInferred;
  notes?: string | null;
  sortOrder: number;
  entries: PricingEntry[];
}

export interface PricingAnalysisDetail {
  id: string;
  name: string;
  slug: string;
  industry: string;
  location: string;
  description?: string | null;
  promptTemplateKey?: string | null;
  promptVariablesJson?: string | null;
  extractionDateUtc?: string | null;
  extractionNotesJson?: string | null;
  createdAtUtc: string;
  updatedAtUtc: string;
  stats: PricingAnalysisStats;
  competitors: PricingCompetitor[];
}

export interface CreateOrUpdatePricingAnalysisRequest {
  name: string;
  slug: string;
  industry: string;
  location: string;
  description?: string | null;
  promptTemplateKey?: string | null;
  extractionDateUtc?: string | null;
  extractionNotesJson?: string | null;
  promptVariablesJson?: string | null;
}

export interface CreateOrUpdatePricingCompetitorRequest {
  name: string;
  location: string;
  website?: string | null;
  sourceUrl: string;
  pricingVisible?: boolean;
  visibilityType?: PricingVisibilityType;
  pricingModel?: PricingResearchModel;
  priceMin?: number | null;
  priceMax?: number | null;
  sourceType?: PricingSourceType;
  confidence?: PricingConfidenceLevel;
  inferredTier?: PricingInferredTier | null;
  inferredEstimatedRangeJson?: string | null;
  notes?: string | null;
  sortOrder: number;
}

export interface CreateOrUpdatePricingEntryRequest {
  service: string;
  price?: number | null;
  currency: string;
  billingModel: PricingBillingModel;
  isStartingPrice: boolean;
  sourceUrl?: string | null;
  sourceType?: PricingSourceType;
  visibilityType?: PricingVisibilityType;
  isInferred?: boolean;
  note?: string | null;
}

export interface PricingExportEntry {
  service: string;
  price?: number | null;
  currency: string;
  source?: string | null;
  sourceType: PricingSourceType;
  visibilityType: PricingVisibilityType;
  isInferred: boolean;
  note?: string | null;
  billing?: string | null;
}

export interface PricingExportCompetitor {
  name: string;
  website: string;
  location: string;
  pricingVisible: boolean;
  visibilityType: PricingVisibilityType;
  pricingModel: PricingResearchModel;
  priceMin?: number | null;
  priceMax?: number | null;
  sourceType: PricingSourceType;
  confidence: PricingConfidenceLevel;
  inferred: PricingInferred;
  pricing: PricingExportEntry[];
  source: string;
}

export interface PromptLibraryTemplateListItem {
  id: string;
  key: string;
  name: string;
  category: string;
  description?: string | null;
  isSystem: boolean;
  updatedAtUtc: string;
}

export interface PromptLibraryTemplateDetail {
  id: string;
  key: string;
  name: string;
  category: string;
  description?: string | null;
  templateBody: string;
  variablesJson: string;
  isSystem: boolean;
  createdAtUtc: string;
  updatedAtUtc: string;
}

export interface CreateOrUpdatePromptLibraryTemplateRequest {
  key: string;
  name: string;
  category: string;
  description?: string | null;
  templateBody: string;
  variablesJson: string;
}

export interface SourceSummary {
  id: string;
  name: string;
  baseUrl: string;
  isActive: boolean;
}

export interface JobListItem {
  id: string;
  sourceId: string;
  sourceName: string;
  status: JobStatus;
  attemptCount: number;
  triggeredBy: string;
  createdAtUtc: string;
  startedAtUtc?: string | null;
  finishedAtUtc?: string | null;
  errorMessage?: string | null;
}

export interface JobDetail {
  id: string;
  sourceId: string;
  source: SourceSummary;
  status: JobStatus;
  attemptCount: number;
  triggeredBy: string;
  createdAtUtc: string;
  startedAtUtc?: string | null;
  finishedAtUtc?: string | null;
  errorMessage?: string | null;
  resultCount: number;
}

export interface CreateJobRequest {
  sourceId: string;
}

export interface RetryJobResponse {
  originalJobId: string;
  retryJobId: string;
  sourceId: string;
  status: JobStatus;
  attemptCount: number;
  triggeredBy: string;
  createdAtUtc: string;
}

export interface ResultListItem {
  id: string;
  jobId: string;
  sourceId: string;
  companyId?: string | null;
  companyName?: string | null;
  externalId?: string | null;
  locationName?: string | null;
  street?: string | null;
  city?: string | null;
  region?: string | null;
  postalCode?: string | null;
  country?: string | null;
  phone?: string | null;
  hoursJson?: string | null;
  latitude?: number | null;
  longitude?: number | null;
  rawJson?: string | null;
  hash: string;
  createdAtUtc: string;
}

export interface SourceResultsResponse {
  sourceId: string;
  sourceName: string;
  totalCount: number;
  results: ResultListItem[];
}
