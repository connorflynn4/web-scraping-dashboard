import { useEffect, useState } from "react";

import { Button } from "@/components/ui/Button";
import { Modal } from "@/components/ui/Modal";
import { Notice } from "@/components/ui/Notice";
import type { CompanyDetail, CreateOrUpdateCompanyRequest } from "@/types/api";

const defaultValues: CreateOrUpdateCompanyRequest = {
  name: "",
  industry: "",
  slug: "",
  website: "",
  adapterKey: "generic",
  isActive: true
};

function toFormValues(company?: CompanyDetail | null): CreateOrUpdateCompanyRequest {
  if (!company) {
    return defaultValues;
  }

  return {
    name: company.name,
    industry: company.industry,
    slug: company.slug,
    website: company.website,
    adapterKey: company.adapterKey,
    isActive: company.isActive
  };
}

function slugify(value: string): string {
  return value
    .trim()
    .toLowerCase()
    .replace(/[^a-z0-9\s-]/g, "")
    .replace(/\s+/g, "-")
    .replace(/-+/g, "-");
}

export interface CompanyFormModalProps {
  isOpen: boolean;
  initialCompany?: CompanyDetail | null;
  onClose: () => void;
  onSubmit: (values: CreateOrUpdateCompanyRequest) => Promise<void>;
}

export function CompanyFormModal({
  isOpen,
  initialCompany,
  onClose,
  onSubmit
}: CompanyFormModalProps) {
  const [formValues, setFormValues] = useState<CreateOrUpdateCompanyRequest>(defaultValues);
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (isOpen) {
      setFormValues(toFormValues(initialCompany));
      setError(null);
      setIsSubmitting(false);
    }
  }, [initialCompany, isOpen]);

  async function handleSubmit(event: React.FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setIsSubmitting(true);
    setError(null);

    try {
      await onSubmit({
        ...formValues,
        name: formValues.name.trim(),
        slug: slugify(formValues.slug || formValues.name),
        website: formValues.website.trim(),
        adapterKey: formValues.adapterKey.trim().toLowerCase()
      });
    } catch (caughtError) {
      setError(caughtError instanceof Error ? caughtError.message : "Unable to save company.");
    } finally {
      setIsSubmitting(false);
    }
  }

  return (
    <Modal
      isOpen={isOpen}
      title={initialCompany ? "Edit company" : "Create company"}
      description="Each company gets its own collection setup, so your team can manage live catalogs without touching the underlying collection logic."
      onClose={onClose}
    >
      <form className="space-y-5" onSubmit={handleSubmit}>
        {error ? <Notice kind="error" message={error} /> : null}

        <div className="grid gap-5 md:grid-cols-2">
          <label>
            <span className="field-label">Company name</span>
            <input
              className="field-input"
              value={formValues.name}
              onChange={(event) =>
                setFormValues((current) => ({
                  ...current,
                  name: event.target.value,
                  slug: initialCompany ? current.slug : slugify(event.target.value)
                }))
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
              placeholder="Pharmacy, Fast Casual, Grocery"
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
              placeholder="chipotle"
              required
            />
          </label>

          <label>
            <span className="field-label">Website</span>
            <input
              className="field-input"
              value={formValues.website}
              onChange={(event) =>
                setFormValues((current) => ({ ...current, website: event.target.value }))
              }
              placeholder="https://www.chipotle.com"
              required
            />
          </label>

          <label>
            <span className="field-label">Adapter key</span>
            <input
              className="field-input"
              value={formValues.adapterKey}
              onChange={(event) =>
                setFormValues((current) => ({
                  ...current,
                  adapterKey: event.target.value.toLowerCase()
                }))
              }
              placeholder="generic, chipotle, sweetgreen"
              required
            />
          </label>
        </div>

        <label className="flex items-center gap-3">
          <input
            type="checkbox"
            checked={formValues.isActive}
            onChange={(event) =>
              setFormValues((current) => ({ ...current, isActive: event.target.checked }))
            }
          />
          <span className="text-sm font-semibold text-ink-700">Company is active</span>
        </label>

        <div className="flex items-center justify-end gap-3 border-t border-ink-100 pt-4">
          <Button type="button" variant="ghost" onClick={onClose}>
            Cancel
          </Button>
          <Button type="submit" variant="secondary" disabled={isSubmitting}>
            {isSubmitting ? "Saving..." : initialCompany ? "Save changes" : "Create company"}
          </Button>
        </div>
      </form>
    </Modal>
  );
}
