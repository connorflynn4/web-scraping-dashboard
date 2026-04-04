import { useEffect, useState } from "react";

import { Button } from "@/components/ui/Button";
import { Modal } from "@/components/ui/Modal";
import { Notice } from "@/components/ui/Notice";
import type { CreateOrUpdatePricingCompetitorRequest, PricingCompetitor } from "@/types/api";

const defaultValues: CreateOrUpdatePricingCompetitorRequest = {
  name: "",
  location: "",
  sourceUrl: "",
  notes: "",
  sortOrder: 0
};

function toFormValues(initialCompetitor?: PricingCompetitor | null): CreateOrUpdatePricingCompetitorRequest {
  if (!initialCompetitor) {
    return defaultValues;
  }

  return {
    name: initialCompetitor.name,
    location: initialCompetitor.location,
    sourceUrl: initialCompetitor.sourceUrl,
    notes: initialCompetitor.notes ?? "",
    sortOrder: initialCompetitor.sortOrder
  };
}

export interface PricingCompetitorFormModalProps {
  isOpen: boolean;
  initialCompetitor?: PricingCompetitor | null;
  nextSortOrder: number;
  onClose: () => void;
  onSubmit: (values: CreateOrUpdatePricingCompetitorRequest) => Promise<void>;
}

export function PricingCompetitorFormModal({
  isOpen,
  initialCompetitor,
  nextSortOrder,
  onClose,
  onSubmit
}: PricingCompetitorFormModalProps) {
  const [formValues, setFormValues] = useState<CreateOrUpdatePricingCompetitorRequest>(defaultValues);
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (isOpen) {
      setFormValues(
        initialCompetitor
          ? toFormValues(initialCompetitor)
          : { ...defaultValues, sortOrder: nextSortOrder }
      );
      setError(null);
      setIsSubmitting(false);
    }
  }, [initialCompetitor, isOpen, nextSortOrder]);

  async function handleSubmit(event: React.FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setIsSubmitting(true);
    setError(null);

    try {
      await onSubmit({
        ...formValues,
        name: formValues.name.trim(),
        location: formValues.location.trim(),
        sourceUrl: formValues.sourceUrl.trim(),
        notes: formValues.notes?.trim() || null
      });
    } catch (caughtError) {
      setError(caughtError instanceof Error ? caughtError.message : "Unable to save competitor.");
    } finally {
      setIsSubmitting(false);
    }
  }

  return (
    <Modal
      isOpen={isOpen}
      title={initialCompetitor ? "Edit competitor" : "Add competitor"}
      description="Capture the competitor, market location, and public pricing source."
      onClose={onClose}
    >
      <form className="space-y-5" onSubmit={handleSubmit}>
        {error ? <Notice kind="error" message={error} /> : null}

        <div className="grid gap-5 md:grid-cols-2">
          <label>
            <span className="field-label">Competitor name</span>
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
            <span className="field-label">Location</span>
            <input
              className="field-input"
              value={formValues.location}
              onChange={(event) =>
                setFormValues((current) => ({ ...current, location: event.target.value }))
              }
              required
            />
          </label>

          <label className="md:col-span-2">
            <span className="field-label">Source URL</span>
            <input
              className="field-input"
              value={formValues.sourceUrl}
              onChange={(event) =>
                setFormValues((current) => ({ ...current, sourceUrl: event.target.value }))
              }
              required
            />
          </label>

          <label>
            <span className="field-label">Sort order</span>
            <input
              type="number"
              className="field-input"
              value={formValues.sortOrder}
              onChange={(event) =>
                setFormValues((current) => ({
                  ...current,
                  sortOrder: Number(event.target.value)
                }))
              }
            />
          </label>
        </div>

        <label>
          <span className="field-label">Notes</span>
          <textarea
            className="field-input min-h-[88px]"
            value={formValues.notes ?? ""}
            onChange={(event) =>
              setFormValues((current) => ({ ...current, notes: event.target.value }))
            }
          />
        </label>

        <div className="flex items-center justify-end gap-3 border-t border-ink-100 pt-4">
          <Button type="button" variant="ghost" onClick={onClose}>
            Cancel
          </Button>
          <Button type="submit" variant="secondary" disabled={isSubmitting}>
            {isSubmitting ? "Saving..." : initialCompetitor ? "Save changes" : "Add competitor"}
          </Button>
        </div>
      </form>
    </Modal>
  );
}
