import { useEffect, useState } from "react";

import { Button } from "@/components/ui/Button";
import { Modal } from "@/components/ui/Modal";
import { Notice } from "@/components/ui/Notice";
import type {
  CreateOrUpdatePricingEntryRequest,
  PricingBillingModel,
  PricingEntry
} from "@/types/api";

const billingOptions: PricingBillingModel[] = ["project", "perUnit", "addon", "monthly", "hourly"];

const defaultValues: CreateOrUpdatePricingEntryRequest = {
  service: "",
  price: 0,
  currency: "CAD",
  billingModel: "project",
  isStartingPrice: false,
  note: ""
};

function toFormValues(initialEntry?: PricingEntry | null): CreateOrUpdatePricingEntryRequest {
  if (!initialEntry) {
    return defaultValues;
  }

  return {
    service: initialEntry.service,
    price: initialEntry.price ?? 0,
    currency: initialEntry.currency,
    billingModel: initialEntry.billingModel,
    isStartingPrice: initialEntry.isStartingPrice,
    note: initialEntry.note ?? ""
  };
}

export interface PricingEntryFormModalProps {
  isOpen: boolean;
  initialEntry?: PricingEntry | null;
  onClose: () => void;
  onSubmit: (values: CreateOrUpdatePricingEntryRequest) => Promise<void>;
}

export function PricingEntryFormModal({
  isOpen,
  initialEntry,
  onClose,
  onSubmit
}: PricingEntryFormModalProps) {
  const [formValues, setFormValues] = useState<CreateOrUpdatePricingEntryRequest>(defaultValues);
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (isOpen) {
      setFormValues(toFormValues(initialEntry));
      setError(null);
      setIsSubmitting(false);
    }
  }, [initialEntry, isOpen]);

  async function handleSubmit(event: React.FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setIsSubmitting(true);
    setError(null);

    try {
      await onSubmit({
        ...formValues,
        service: formValues.service.trim(),
        currency: formValues.currency.trim().toUpperCase(),
        note: formValues.note?.trim() || null
      });
    } catch (caughtError) {
      setError(caughtError instanceof Error ? caughtError.message : "Unable to save pricing row.");
    } finally {
      setIsSubmitting(false);
    }
  }

  return (
    <Modal
      isOpen={isOpen}
      title={initialEntry ? "Edit pricing row" : "Add pricing row"}
      description="Store the service label, numeric price, billing type, and any note such as starting price."
      onClose={onClose}
    >
      <form className="space-y-5" onSubmit={handleSubmit}>
        {error ? <Notice kind="error" message={error} /> : null}

        <div className="grid gap-5 md:grid-cols-2">
          <label className="md:col-span-2">
            <span className="field-label">Service</span>
            <input
              className="field-input"
              value={formValues.service}
              onChange={(event) =>
                setFormValues((current) => ({ ...current, service: event.target.value }))
              }
              required
            />
          </label>

          <label>
            <span className="field-label">Price</span>
            <input
              type="number"
              min="0"
              step="0.01"
              className="field-input"
              value={formValues.price ?? ""}
              onChange={(event) =>
                setFormValues((current) => ({
                  ...current,
                  price: event.target.value === "" ? null : Number(event.target.value)
                }))
              }
              required
            />
          </label>

          <label>
            <span className="field-label">Currency</span>
            <input
              className="field-input"
              value={formValues.currency}
              onChange={(event) =>
                setFormValues((current) => ({ ...current, currency: event.target.value }))
              }
              required
            />
          </label>

          <label>
            <span className="field-label">Billing model</span>
            <select
              className="field-input"
              value={formValues.billingModel}
              onChange={(event) =>
                setFormValues((current) => ({
                  ...current,
                  billingModel: event.target.value as PricingBillingModel
                }))
              }
            >
              {billingOptions.map((option) => (
                <option key={option} value={option}>
                  {option}
                </option>
              ))}
            </select>
          </label>
        </div>

        <label className="flex items-center gap-3">
          <input
            type="checkbox"
            checked={formValues.isStartingPrice}
            onChange={(event) =>
              setFormValues((current) => ({
                ...current,
                isStartingPrice: event.target.checked
              }))
            }
          />
          <span className="text-sm font-semibold text-ink-700">Mark as starting price</span>
        </label>

        <label>
          <span className="field-label">Note</span>
          <textarea
            className="field-input min-h-[88px]"
            value={formValues.note ?? ""}
            onChange={(event) =>
              setFormValues((current) => ({ ...current, note: event.target.value }))
            }
          />
        </label>

        <div className="flex items-center justify-end gap-3 border-t border-ink-100 pt-4">
          <Button type="button" variant="ghost" onClick={onClose}>
            Cancel
          </Button>
          <Button type="submit" variant="secondary" disabled={isSubmitting}>
            {isSubmitting ? "Saving..." : initialEntry ? "Save changes" : "Add pricing row"}
          </Button>
        </div>
      </form>
    </Modal>
  );
}
