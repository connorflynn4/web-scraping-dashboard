import { useEffect, useState } from "react";

import { Button } from "@/components/ui/Button";
import { Modal } from "@/components/ui/Modal";
import { Notice } from "@/components/ui/Notice";
import type { SourceListItem } from "@/types/api";

export interface JobCreateModalProps {
  isOpen: boolean;
  sources: SourceListItem[];
  onClose: () => void;
  onSubmit: (sourceId: string) => Promise<void>;
}

export function JobCreateModal({ isOpen, sources, onClose, onSubmit }: JobCreateModalProps) {
  const activeSources = sources.filter((source) => source.isActive);
  const [selectedSourceId, setSelectedSourceId] = useState<string>("");
  const [error, setError] = useState<string | null>(null);
  const [isSubmitting, setIsSubmitting] = useState(false);

  useEffect(() => {
    if (isOpen) {
      setSelectedSourceId(activeSources[0]?.id ?? "");
      setError(null);
      setIsSubmitting(false);
    }
  }, [activeSources, isOpen]);

  async function handleSubmit(event: React.FormEvent<HTMLFormElement>) {
    event.preventDefault();

    if (!selectedSourceId) {
      setError("Choose an active source before triggering a job.");
      return;
    }

    setIsSubmitting(true);
    setError(null);

    try {
      await onSubmit(selectedSourceId);
    } catch (caughtError) {
      setError(caughtError instanceof Error ? caughtError.message : "Unable to create job.");
    } finally {
      setIsSubmitting(false);
    }
  }

  return (
    <Modal
      isOpen={isOpen}
      title="Trigger new job"
      description="Choose an active source to enqueue a new scrape job."
      onClose={onClose}
    >
      <form className="space-y-5" onSubmit={handleSubmit}>
        {error ? <Notice kind="error" message={error} /> : null}

        <label>
          <span className="field-label">Active source</span>
          <select
            className="field-input"
            value={selectedSourceId}
            onChange={(event) => setSelectedSourceId(event.target.value)}
            disabled={activeSources.length === 0}
          >
            {activeSources.length === 0 ? (
              <option value="">No active sources available</option>
            ) : null}
            {activeSources.map((source) => (
              <option key={source.id} value={source.id}>
                {source.name} | {source.extractionMode ?? "No profile"}
              </option>
            ))}
          </select>
        </label>

        <div className="flex items-center justify-end gap-3 border-t border-ink-100 pt-4">
          <Button type="button" variant="ghost" onClick={onClose}>
            Cancel
          </Button>
          <Button
            type="submit"
            variant="secondary"
            disabled={isSubmitting || activeSources.length === 0}
          >
            {isSubmitting ? "Creating..." : "Create job"}
          </Button>
        </div>
      </form>
    </Modal>
  );
}
