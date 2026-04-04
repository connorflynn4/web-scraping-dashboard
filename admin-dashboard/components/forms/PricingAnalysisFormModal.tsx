import { useEffect, useMemo, useState } from "react";
import Link from "next/link";

import { Button } from "@/components/ui/Button";
import { LoadingState } from "@/components/ui/LoadingState";
import { Modal } from "@/components/ui/Modal";
import { Notice } from "@/components/ui/Notice";
import { useAsyncData } from "@/hooks/useAsyncData";
import {
  getPromptLibraryTemplate,
  getPromptLibraryTemplates
} from "@/services/promptLibraryService";
import type {
  CreateOrUpdatePricingAnalysisRequest,
  PricingAnalysisDetail,
  PromptLibraryTemplateDetail
} from "@/types/api";

const defaultValues: CreateOrUpdatePricingAnalysisRequest = {
  name: "",
  slug: "",
  industry: "",
  location: "",
  description: "",
  promptTemplateKey: null,
  promptVariablesJson: null
};

function slugify(value: string): string {
  return value
    .trim()
    .toLowerCase()
    .replace(/[^a-z0-9\s-]/g, "")
    .replace(/\s+/g, "-")
    .replace(/-+/g, "-");
}

function parseCompanyCount(promptVariablesJson?: string | null): string {
  if (!promptVariablesJson) {
    return "10";
  }

  try {
    const parsed = JSON.parse(promptVariablesJson) as { N?: number | string };
    if (parsed.N != null) {
      return String(parsed.N);
    }
  } catch {
    return "10";
  }

  return "10";
}

function renderPrompt(
  template: PromptLibraryTemplateDetail | null,
  values: CreateOrUpdatePricingAnalysisRequest,
  companyCount: string
) {
  if (!template) {
    return "";
  }

  return template.templateBody
    .replaceAll("{industry}", values.industry || "{industry}")
    .replaceAll("{location}", values.location || "{location}")
    .replaceAll("{N}", companyCount || "{N}");
}

function toFormValues(initialAnalysis?: PricingAnalysisDetail | null): CreateOrUpdatePricingAnalysisRequest {
  if (!initialAnalysis) {
    return defaultValues;
  }

  return {
    name: initialAnalysis.name,
    slug: initialAnalysis.slug,
    industry: initialAnalysis.industry,
    location: initialAnalysis.location,
    description: initialAnalysis.description ?? "",
    promptTemplateKey: initialAnalysis.promptTemplateKey ?? null,
    promptVariablesJson: initialAnalysis.promptVariablesJson ?? null
  };
}

export interface PricingAnalysisFormModalProps {
  isOpen: boolean;
  initialAnalysis?: PricingAnalysisDetail | null;
  onClose: () => void;
  onSubmit: (values: CreateOrUpdatePricingAnalysisRequest) => Promise<void>;
}

export function PricingAnalysisFormModal({
  isOpen,
  initialAnalysis,
  onClose,
  onSubmit
}: PricingAnalysisFormModalProps) {
  const [formValues, setFormValues] = useState<CreateOrUpdatePricingAnalysisRequest>(defaultValues);
  const [selectedTemplateId, setSelectedTemplateId] = useState("");
  const [companyCount, setCompanyCount] = useState("10");
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const templateListState = useAsyncData(async () => getPromptLibraryTemplates(), []);
  const templateDetailState = useAsyncData(
    async () => (selectedTemplateId ? getPromptLibraryTemplate(selectedTemplateId) : null),
    [selectedTemplateId]
  );

  useEffect(() => {
    if (isOpen) {
      const nextValues = toFormValues(initialAnalysis);
      setFormValues(nextValues);
      setCompanyCount(parseCompanyCount(initialAnalysis?.promptVariablesJson));
      setSelectedTemplateId("");
      setError(null);
      setIsSubmitting(false);
    }
  }, [initialAnalysis, isOpen]);

  useEffect(() => {
    if (!isOpen || !templateListState.data) {
      return;
    }

    if (formValues.promptTemplateKey) {
      const matchingTemplate = templateListState.data.find(
        (template) => template.key === formValues.promptTemplateKey
      );

      if (matchingTemplate) {
        setSelectedTemplateId(matchingTemplate.id);
        return;
      }
    }

    if (!initialAnalysis) {
      const defaultTemplate = templateListState.data.find(
        (template) => template.key === "pricing-market-competitor-research"
      ) ?? templateListState.data[0];

      if (defaultTemplate) {
        setSelectedTemplateId(defaultTemplate.id);
      }
    }
  }, [formValues.promptTemplateKey, initialAnalysis, isOpen, templateListState.data]);

  const renderedPrompt = useMemo(
    () => renderPrompt(templateDetailState.data, formValues, companyCount),
    [companyCount, formValues, templateDetailState.data]
  );

  async function handleSubmit(event: React.FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setIsSubmitting(true);
    setError(null);

    try {
      const nextPromptTemplateKey = templateDetailState.data?.key ?? null;
      const nextPromptVariablesJson = nextPromptTemplateKey
        ? JSON.stringify({
            industry: formValues.industry.trim(),
            location: formValues.location.trim(),
            N: Number(companyCount)
          })
        : null;

      await onSubmit({
        ...formValues,
        name: formValues.name.trim(),
        slug: slugify(formValues.slug || formValues.name),
        industry: formValues.industry.trim(),
        location: formValues.location.trim(),
        description: formValues.description?.trim() || null,
        promptTemplateKey: nextPromptTemplateKey,
        promptVariablesJson: nextPromptVariablesJson
      });
    } catch (caughtError) {
      setError(caughtError instanceof Error ? caughtError.message : "Unable to save analysis.");
    } finally {
      setIsSubmitting(false);
    }
  }

  return (
    <Modal
      isOpen={isOpen}
      title={initialAnalysis ? "Edit pricing analysis" : "Create pricing analysis"}
      description="Define a market, choose a reusable prompt strategy, and store the variables that will drive a future pricing analysis job."
      onClose={onClose}
    >
      <form className="space-y-5" onSubmit={handleSubmit}>
        {error ? <Notice kind="error" message={error} /> : null}
        {templateListState.error ? <Notice kind="error" message={templateListState.error} /> : null}

        <div className="grid gap-5 md:grid-cols-2">
          <label>
            <span className="field-label">Analysis name</span>
            <input
              className="field-input"
              value={formValues.name}
              onChange={(event) =>
                setFormValues((current) => ({
                  ...current,
                  name: event.target.value,
                  slug: initialAnalysis ? current.slug : slugify(event.target.value)
                }))
              }
              required
            />
          </label>

          <label>
            <span className="field-label">Slug</span>
            <input
              className="field-input"
              value={formValues.slug}
              onChange={(event) =>
                setFormValues((current) => ({ ...current, slug: slugify(event.target.value) }))
              }
              required
            />
          </label>

          <label>
            <span className="field-label">Industry</span>
            <input
              className="field-input"
              value={formValues.industry}
              onChange={(event) =>
                setFormValues((current) => ({ ...current, industry: event.target.value }))
              }
              placeholder="Website & design agencies"
              required
            />
          </label>

          <label>
            <span className="field-label">Location</span>
            <input
              className="field-input"
              value={formValues.location}
              onChange={(event) =>
                setFormValues((current) => ({ ...current, location: event.target.value }))
              }
              placeholder="Vancouver, BC"
              required
            />
          </label>
        </div>

        <label>
          <span className="field-label">Description</span>
          <textarea
            className="field-input min-h-[100px]"
            value={formValues.description ?? ""}
            onChange={(event) =>
              setFormValues((current) => ({ ...current, description: event.target.value }))
            }
          />
        </label>

        <section className="rounded-2xl border border-ink-200 bg-ink-50/60 px-4 py-4">
          <div className="flex items-center justify-between gap-3">
            <div>
              <h3 className="text-sm font-semibold uppercase tracking-[0.18em] text-ink-500">Prompt strategy</h3>
              <p className="mt-2 text-sm text-ink-600">
                Choose a reusable prompt from the library, then set the market variables that should be injected into it.
              </p>
            </div>
            <Link href="/prompt-library" className="text-sm font-semibold text-accent-700 hover:text-accent-800">
              Open library
            </Link>
          </div>

          {templateListState.isLoading && !templateListState.data ? (
            <div className="mt-4">
              <LoadingState label="Loading prompt templates..." />
            </div>
          ) : (
            <div className="mt-4 grid gap-5 md:grid-cols-[minmax(0,1fr)_180px]">
              <label>
                <span className="field-label">Prompt template</span>
                <select
                  className="field-input"
                  value={selectedTemplateId}
                  onChange={(event) => setSelectedTemplateId(event.target.value)}
                >
                  <option value="">No template selected</option>
                  {(templateListState.data ?? []).map((template) => (
                    <option key={template.id} value={template.id}>
                      {template.name}
                    </option>
                  ))}
                </select>
              </label>

              <label>
                <span className="field-label">Companies to analyze</span>
                <input
                  type="number"
                  min="1"
                  className="field-input"
                  value={companyCount}
                  onChange={(event) => setCompanyCount(event.target.value)}
                />
              </label>
            </div>
          )}

          {templateDetailState.data ? (
            <>
              <div className="mt-4 rounded-2xl border border-ink-100 bg-white px-4 py-4">
                <div className="text-sm font-semibold text-ink-900">{templateDetailState.data.name}</div>
                {templateDetailState.data.description ? (
                  <p className="mt-2 text-sm text-ink-600">{templateDetailState.data.description}</p>
                ) : null}
              </div>

              <label className="mt-4 block">
                <span className="field-label">Resolved prompt preview</span>
                <textarea
                  className="field-input min-h-[320px] font-mono text-xs leading-6"
                  value={renderedPrompt}
                  readOnly
                />
              </label>
            </>
          ) : null}
        </section>

        <div className="flex items-center justify-end gap-3 border-t border-ink-100 pt-4">
          <Button type="button" variant="ghost" onClick={onClose}>
            Cancel
          </Button>
          <Button type="submit" variant="secondary" disabled={isSubmitting}>
            {isSubmitting ? "Saving..." : initialAnalysis ? "Save changes" : "Create analysis"}
          </Button>
        </div>
      </form>
    </Modal>
  );
}
