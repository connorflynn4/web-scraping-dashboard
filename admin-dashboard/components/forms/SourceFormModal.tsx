import { useEffect, useState } from "react";

import { Button } from "@/components/ui/Button";
import { Modal } from "@/components/ui/Modal";
import { Notice } from "@/components/ui/Notice";
import type {
  CreateOrUpdateSourceRequest,
  ExtractionMode,
  SchemaType,
  SourceDetail,
  SourceType
} from "@/types/api";

const defaultValues: CreateOrUpdateSourceRequest = {
  name: "",
  baseUrl: "",
  sourceType: "staticHtml",
  isActive: true,
  extractionMode: "deterministic",
  schemaType: "location",
  schemaDefinitionJson: '{"type":"object","name":"Location","properties":{"name":{"type":"string"}}}',
  exampleInput: "",
  exampleOutput: "",
  promptInstructions: ""
};

const sourceTypeOptions: SourceType[] = ["staticHtml", "jsRendered", "apiDriven"];
const extractionModeOptions: ExtractionMode[] = ["deterministic", "ai", "hybrid"];
const schemaTypeOptions: SchemaType[] = ["location"];

function toFormValues(source?: SourceDetail | null): CreateOrUpdateSourceRequest {
  if (!source) {
    return defaultValues;
  }

  return {
    name: source.name,
    baseUrl: source.baseUrl,
    sourceType: source.sourceType,
    isActive: source.isActive,
    extractionMode: source.extractionProfile?.mode ?? "deterministic",
    schemaType: source.extractionProfile?.schemaType ?? "location",
    schemaDefinitionJson:
      source.extractionProfile?.schemaDefinitionJson ?? defaultValues.schemaDefinitionJson,
    exampleInput: source.extractionProfile?.exampleInput ?? "",
    exampleOutput: source.extractionProfile?.exampleOutput ?? "",
    promptInstructions: source.extractionProfile?.promptInstructions ?? ""
  };
}

export interface SourceFormModalProps {
  isOpen: boolean;
  initialSource?: SourceDetail | null;
  onClose: () => void;
  onSubmit: (values: CreateOrUpdateSourceRequest) => Promise<void>;
}

export function SourceFormModal({
  isOpen,
  initialSource,
  onClose,
  onSubmit
}: SourceFormModalProps) {
  const [formValues, setFormValues] = useState<CreateOrUpdateSourceRequest>(defaultValues);
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (isOpen) {
      setFormValues(toFormValues(initialSource));
      setError(null);
      setIsSubmitting(false);
    }
  }, [initialSource, isOpen]);

  async function handleSubmit(event: React.FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setIsSubmitting(true);
    setError(null);

    try {
      await onSubmit({
        ...formValues,
        exampleInput: formValues.exampleInput?.trim() || null,
        exampleOutput: formValues.exampleOutput?.trim() || null,
        promptInstructions: formValues.promptInstructions?.trim() || null
      });
    } catch (caughtError) {
      setError(caughtError instanceof Error ? caughtError.message : "Unable to save source.");
    } finally {
      setIsSubmitting(false);
    }
  }

  return (
    <Modal
      isOpen={isOpen}
      title={initialSource ? "Edit source" : "Create source"}
      description="Configure the source and extraction profile together so jobs are ready to run right away."
      onClose={onClose}
    >
      <form className="space-y-5" onSubmit={handleSubmit}>
        {error ? <Notice kind="error" message={error} /> : null}

        <div className="grid gap-5 md:grid-cols-2">
          <label>
            <span className="field-label">Name</span>
            <input
              className="field-input"
              value={formValues.name}
              onChange={(event) =>
                setFormValues((current) => ({ ...current, name: event.target.value }))
              }
              required
            />
          </label>

          <label>
            <span className="field-label">Base URL</span>
            <input
              className="field-input"
              value={formValues.baseUrl}
              onChange={(event) =>
                setFormValues((current) => ({ ...current, baseUrl: event.target.value }))
              }
              placeholder="https://example.com/stores"
              required
            />
          </label>

          <label>
            <span className="field-label">Source type</span>
            <select
              className="field-input"
              value={formValues.sourceType}
              onChange={(event) =>
                setFormValues((current) => ({
                  ...current,
                  sourceType: event.target.value as SourceType
                }))
              }
            >
              {sourceTypeOptions.map((option) => (
                <option key={option} value={option}>
                  {option}
                </option>
              ))}
            </select>
          </label>

          <label>
            <span className="field-label">Extraction mode</span>
            <select
              className="field-input"
              value={formValues.extractionMode}
              onChange={(event) =>
                setFormValues((current) => ({
                  ...current,
                  extractionMode: event.target.value as ExtractionMode
                }))
              }
            >
              {extractionModeOptions.map((option) => (
                <option key={option} value={option}>
                  {option}
                </option>
              ))}
            </select>
          </label>

          <label>
            <span className="field-label">Schema type</span>
            <select
              className="field-input"
              value={formValues.schemaType}
              onChange={(event) =>
                setFormValues((current) => ({
                  ...current,
                  schemaType: event.target.value as SchemaType
                }))
              }
            >
              {schemaTypeOptions.map((option) => (
                <option key={option} value={option}>
                  {option}
                </option>
              ))}
            </select>
          </label>

          <label className="flex items-center gap-3 pt-8">
            <input
              type="checkbox"
              checked={formValues.isActive}
              onChange={(event) =>
                setFormValues((current) => ({ ...current, isActive: event.target.checked }))
              }
            />
            <span className="text-sm font-semibold text-ink-700">Source is active</span>
          </label>
        </div>

        <label>
          <span className="field-label">Schema definition JSON</span>
          <textarea
            className="field-input min-h-32 font-mono text-xs"
            value={formValues.schemaDefinitionJson}
            onChange={(event) =>
              setFormValues((current) => ({
                ...current,
                schemaDefinitionJson: event.target.value
              }))
            }
            required
          />
        </label>

        <div className="grid gap-5 lg:grid-cols-2">
          <label>
            <span className="field-label">Example input</span>
            <textarea
              className="field-input min-h-32"
              value={formValues.exampleInput ?? ""}
              onChange={(event) =>
                setFormValues((current) => ({
                  ...current,
                  exampleInput: event.target.value
                }))
              }
            />
          </label>

          <label>
            <span className="field-label">Example output</span>
            <textarea
              className="field-input min-h-32"
              value={formValues.exampleOutput ?? ""}
              onChange={(event) =>
                setFormValues((current) => ({
                  ...current,
                  exampleOutput: event.target.value
                }))
              }
            />
          </label>
        </div>

        <label>
          <span className="field-label">Prompt instructions</span>
          <textarea
            className="field-input min-h-28"
            value={formValues.promptInstructions ?? ""}
            onChange={(event) =>
              setFormValues((current) => ({
                ...current,
                promptInstructions: event.target.value
              }))
            }
          />
        </label>

        <div className="flex items-center justify-end gap-3 border-t border-ink-100 pt-4">
          <Button type="button" variant="ghost" onClick={onClose}>
            Cancel
          </Button>
          <Button type="submit" variant="secondary" disabled={isSubmitting}>
            {isSubmitting ? "Saving..." : initialSource ? "Save changes" : "Create source"}
          </Button>
        </div>
      </form>
    </Modal>
  );
}
