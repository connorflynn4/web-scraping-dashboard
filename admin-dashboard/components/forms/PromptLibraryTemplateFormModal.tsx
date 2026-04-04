import { useEffect, useState } from "react";

import { Button } from "@/components/ui/Button";
import { Modal } from "@/components/ui/Modal";
import { Notice } from "@/components/ui/Notice";
import type {
  CreateOrUpdatePromptLibraryTemplateRequest,
  PromptLibraryTemplateDetail
} from "@/types/api";

const defaultValues: CreateOrUpdatePromptLibraryTemplateRequest = {
  key: "",
  name: "",
  category: "Pricing Analysis",
  description: "",
  templateBody: "",
  variablesJson: "[]"
};

function slugify(value: string): string {
  return value
    .trim()
    .toLowerCase()
    .replace(/[^a-z0-9\s-]/g, "")
    .replace(/\s+/g, "-")
    .replace(/-+/g, "-");
}

function toFormValues(
  initialTemplate?: PromptLibraryTemplateDetail | null
): CreateOrUpdatePromptLibraryTemplateRequest {
  if (!initialTemplate) {
    return defaultValues;
  }

  return {
    key: initialTemplate.key,
    name: initialTemplate.name,
    category: initialTemplate.category,
    description: initialTemplate.description ?? "",
    templateBody: initialTemplate.templateBody,
    variablesJson: initialTemplate.variablesJson
  };
}

export interface PromptLibraryTemplateFormModalProps {
  isOpen: boolean;
  initialTemplate?: PromptLibraryTemplateDetail | null;
  onClose: () => void;
  onSubmit: (values: CreateOrUpdatePromptLibraryTemplateRequest) => Promise<void>;
}

export function PromptLibraryTemplateFormModal({
  isOpen,
  initialTemplate,
  onClose,
  onSubmit
}: PromptLibraryTemplateFormModalProps) {
  const [formValues, setFormValues] = useState<CreateOrUpdatePromptLibraryTemplateRequest>(defaultValues);
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (isOpen) {
      setFormValues(toFormValues(initialTemplate));
      setError(null);
      setIsSubmitting(false);
    }
  }, [initialTemplate, isOpen]);

  async function handleSubmit(event: React.FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setIsSubmitting(true);
    setError(null);

    try {
      await onSubmit({
        ...formValues,
        key: slugify(formValues.key || formValues.name),
        name: formValues.name.trim(),
        category: formValues.category.trim(),
        description: formValues.description?.trim() || null,
        templateBody: formValues.templateBody.trim(),
        variablesJson: formValues.variablesJson.trim()
      });
    } catch (caughtError) {
      setError(caughtError instanceof Error ? caughtError.message : "Unable to save prompt template.");
    } finally {
      setIsSubmitting(false);
    }
  }

  return (
    <Modal
      isOpen={isOpen}
      title={initialTemplate ? "Edit prompt template" : "Create prompt template"}
      description="Store reusable research prompts that can be selected when setting up a pricing analysis."
      onClose={onClose}
    >
      <form className="space-y-5" onSubmit={handleSubmit}>
        {error ? <Notice kind="error" message={error} /> : null}

        <div className="grid gap-5 md:grid-cols-2">
          <label>
            <span className="field-label">Template name</span>
            <input
              className="field-input"
              value={formValues.name}
              onChange={(event) =>
                setFormValues((current) => ({
                  ...current,
                  name: event.target.value,
                  key: initialTemplate ? current.key : slugify(event.target.value)
                }))
              }
              required
            />
          </label>

          <label>
            <span className="field-label">Key</span>
            <input
              className="field-input"
              value={formValues.key}
              onChange={(event) =>
                setFormValues((current) => ({ ...current, key: slugify(event.target.value) }))
              }
              required
            />
          </label>

          <label>
            <span className="field-label">Category</span>
            <input
              className="field-input"
              value={formValues.category}
              onChange={(event) =>
                setFormValues((current) => ({ ...current, category: event.target.value }))
              }
              required
            />
          </label>
        </div>

        <label>
          <span className="field-label">Description</span>
          <textarea
            className="field-input min-h-[90px]"
            value={formValues.description ?? ""}
            onChange={(event) =>
              setFormValues((current) => ({ ...current, description: event.target.value }))
            }
          />
        </label>

        <label>
          <span className="field-label">Variables JSON</span>
          <textarea
            className="field-input min-h-[110px] font-mono text-xs"
            value={formValues.variablesJson}
            onChange={(event) =>
              setFormValues((current) => ({ ...current, variablesJson: event.target.value }))
            }
            required
          />
        </label>

        <label>
          <span className="field-label">Template body</span>
          <textarea
            className="field-input min-h-[340px] font-mono text-xs leading-6"
            value={formValues.templateBody}
            onChange={(event) =>
              setFormValues((current) => ({ ...current, templateBody: event.target.value }))
            }
            required
          />
        </label>

        <div className="flex items-center justify-end gap-3 border-t border-ink-100 pt-4">
          <Button type="button" variant="ghost" onClick={onClose}>
            Cancel
          </Button>
          <Button type="submit" variant="secondary" disabled={isSubmitting}>
            {isSubmitting ? "Saving..." : initialTemplate ? "Save changes" : "Create template"}
          </Button>
        </div>
      </form>
    </Modal>
  );
}
