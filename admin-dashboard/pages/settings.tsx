import { useMemo, useState } from "react";

import { PromptLibraryTemplateFormModal } from "@/components/forms/PromptLibraryTemplateFormModal";
import { AppShell } from "@/components/layout/AppShell";
import { Button } from "@/components/ui/Button";
import { EmptyState } from "@/components/ui/EmptyState";
import { IconButton } from "@/components/ui/IconButton";
import { LoadingState } from "@/components/ui/LoadingState";
import { Notice } from "@/components/ui/Notice";
import { StatCard } from "@/components/ui/StatCard";
import { useAsyncData } from "@/hooks/useAsyncData";
import { getApiErrorMessage } from "@/services/api";
import { formatDateTime } from "@/services/formatters";
import {
  createPromptLibraryTemplate,
  deletePromptLibraryTemplate,
  getPromptLibraryTemplate,
  getPromptLibraryTemplates,
  updatePromptLibraryTemplate
} from "@/services/promptLibraryService";
import type {
  CreateOrUpdatePromptLibraryTemplateRequest,
  PromptLibraryTemplateDetail
} from "@/types/api";

function EditIcon() {
  return (
    <svg viewBox="0 0 20 20" fill="none" className="h-4 w-4">
      <path d="M4.5 15.5h2.2l7-7-2.2-2.2-7 7v2.2Z" stroke="currentColor" strokeWidth="1.8" strokeLinejoin="round" />
      <path d="m10.9 6.2 2.2 2.2" stroke="currentColor" strokeWidth="1.8" strokeLinecap="round" />
      <path d="M4.5 15.5H15.5" stroke="currentColor" strokeWidth="1.8" strokeLinecap="round" />
    </svg>
  );
}

function TrashIcon() {
  return (
    <svg viewBox="0 0 20 20" fill="none" className="h-4 w-4">
      <path d="M5.5 6.5h9" stroke="currentColor" strokeWidth="1.8" strokeLinecap="round" />
      <path d="M7 6.5V5a1 1 0 0 1 1-1h4a1 1 0 0 1 1 1v1.5" stroke="currentColor" strokeWidth="1.8" strokeLinecap="round" />
      <path d="M7.5 8.5v5M10 8.5v5M12.5 8.5v5" stroke="currentColor" strokeWidth="1.8" strokeLinecap="round" />
      <path d="M6.5 6.5l.5 8a1 1 0 0 0 1 .9h4a1 1 0 0 0 1-.9l.5-8" stroke="currentColor" strokeWidth="1.8" strokeLinejoin="round" />
    </svg>
  );
}

type NoticeState = { kind: "success" | "error"; message: string } | null;

export default function SettingsPage() {
  const [notice, setNotice] = useState<NoticeState>(null);
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [editingTemplate, setEditingTemplate] = useState<PromptLibraryTemplateDetail | null>(null);

  const templatesState = useAsyncData(async () => getPromptLibraryTemplates(), []);

  const summary = useMemo(() => {
    const templates = templatesState.data ?? [];
    return {
      total: templates.length,
      system: templates.filter((template) => template.isSystem).length,
      custom: templates.filter((template) => !template.isSystem).length
    };
  }, [templatesState.data]);

  async function reloadWithNotice(message: string) {
    setNotice({ kind: "success", message });
    await templatesState.reload();
  }

  async function handleCreate(values: CreateOrUpdatePromptLibraryTemplateRequest) {
    try {
      if (editingTemplate) {
        await updatePromptLibraryTemplate(editingTemplate.id, values);
        await reloadWithNotice("Prompt template updated.");
      } else {
        await createPromptLibraryTemplate(values);
        await reloadWithNotice("Prompt template created.");
      }

      setEditingTemplate(null);
      setIsModalOpen(false);
    } catch (caughtError) {
      throw new Error(getApiErrorMessage(caughtError, "Unable to save prompt template."));
    }
  }

  async function handleEdit(templateId: string) {
    try {
      const template = await getPromptLibraryTemplate(templateId);
      setEditingTemplate(template);
      setIsModalOpen(true);
    } catch (caughtError) {
      setNotice({ kind: "error", message: getApiErrorMessage(caughtError, "Unable to load prompt template.") });
    }
  }

  async function handleDelete(templateId: string, templateName: string) {
    if (!window.confirm(`Delete prompt template "${templateName}"?`)) {
      return;
    }

    try {
      await deletePromptLibraryTemplate(templateId);
      await reloadWithNotice("Prompt template deleted.");
    } catch (caughtError) {
      setNotice({ kind: "error", message: getApiErrorMessage(caughtError, "Unable to delete prompt template.") });
    }
  }

  return (
    <AppShell
      title="Settings"
      description="Configure prompt strategy, workspace defaults, and operational guidance for the Tyros intelligence platform."
      actionSlot={
        <Button
          variant="secondary"
          onClick={() => {
            setEditingTemplate(null);
            setIsModalOpen(true);
          }}
        >
          New template
        </Button>
      }
    >
      {notice ? <Notice kind={notice.kind} message={notice.message} /> : null}
      {templatesState.error ? <Notice kind="error" message={templatesState.error} /> : null}

      <section className="grid gap-4 xl:grid-cols-3">
        <StatCard label="Prompt Templates" value={summary.total} hint="Research workflows available to the workspace" />
        <StatCard label="System Templates" value={summary.system} hint="Guardrailed defaults maintained by the platform" />
        <StatCard label="Custom Templates" value={summary.custom} hint="Team-owned prompt variants for special markets" />
      </section>

      <section className="grid gap-4 xl:grid-cols-[minmax(0,1.45fr)_minmax(0,0.9fr)]">
        <article className="panel px-6 py-6">
          <div className="text-[11px] font-semibold uppercase tracking-[0.18em] text-ink-500">Prompt operations</div>
          <h3 className="mt-3 text-xl font-semibold text-ink-900">Research prompt library</h3>
          <p className="mt-2 max-w-2xl text-sm leading-6 text-ink-700">
            Keep benchmark collection consistent by maintaining the exact prompt templates your team uses for pricing intelligence, category expansion, and competitor verification.
          </p>
        </article>

        <article className="panel px-6 py-6">
          <div className="text-[11px] font-semibold uppercase tracking-[0.18em] text-ink-500">Operational guidance</div>
          <div className="mt-3 space-y-3 text-sm leading-6 text-ink-700">
            <p>Use system templates as the baseline when you want predictable JSON output across markets.</p>
            <p>Create custom templates only when a category needs unique extraction rules or output constraints.</p>
            <p>Review prompt changes before using them in live pricing analyses or client-facing exports.</p>
          </div>
        </article>
      </section>

      {templatesState.isLoading && !templatesState.data ? (
        <LoadingState label="Loading prompt templates..." />
      ) : (templatesState.data ?? []).length > 0 ? (
        <section className="grid gap-4 xl:grid-cols-2">
          {(templatesState.data ?? []).map((template) => (
            <article key={template.id} className="panel px-6 py-6">
              <div className="flex items-start justify-between gap-4">
                <div>
                  <div className="inline-flex rounded-full border border-ink-200 bg-ink-50 px-3 py-1 text-[11px] font-semibold uppercase tracking-[0.18em] text-ink-600">
                    {template.category}
                  </div>
                  <h3 className="mt-4 text-2xl font-semibold tracking-tight text-ink-900">{template.name}</h3>
                  <p className="mt-2 text-sm text-ink-600">{template.description ?? "No description."}</p>
                </div>
                <span className={`rounded-full px-3 py-1 text-xs font-semibold ${template.isSystem ? "bg-accent-50 text-accent-700" : "bg-ink-100 text-ink-700"}`}>
                  {template.isSystem ? "System" : "Custom"}
                </span>
              </div>

              <div className="mt-6 rounded-2xl border border-ink-100 bg-ink-50/70 px-4 py-4">
                <div className="text-[11px] font-semibold uppercase tracking-[0.18em] text-ink-500">Key</div>
                <div className="mt-2 font-mono text-sm text-ink-900">{template.key}</div>
              </div>

              <div className="mt-6 flex items-center justify-between border-t border-ink-100 pt-4">
                <div className="text-sm text-ink-500">Updated {formatDateTime(template.updatedAtUtc)}</div>
                <div className="flex items-center gap-2">
                  <IconButton icon={<EditIcon />} label="Edit template" onClick={() => void handleEdit(template.id)} />
                  <IconButton
                    icon={<TrashIcon />}
                    label="Delete template"
                    variant="danger"
                    onClick={() => void handleDelete(template.id, template.name)}
                  />
                </div>
              </div>
            </article>
          ))}
        </section>
      ) : (
        <EmptyState
          title="No prompt templates yet"
          description="Create a prompt strategy to power future pricing intelligence workflows."
        />
      )}

      <section className="grid gap-4 xl:grid-cols-2">
        <article className="panel px-6 py-6">
          <div className="text-[11px] font-semibold uppercase tracking-[0.18em] text-ink-500">Export defaults</div>
          <div className="mt-3 space-y-2 text-sm text-ink-700">
            <p>Excel exports are optimized for competitor-first review and service-level drilldown.</p>
            <p>JSON exports remain the canonical machine-readable format for ingestion and downstream automation.</p>
          </div>
        </article>

        <article className="panel px-6 py-6">
          <div className="text-[11px] font-semibold uppercase tracking-[0.18em] text-ink-500">Support</div>
          <div className="mt-3 space-y-2 text-sm text-ink-700">
            <p>Need a new market added or a prompt reviewed? Use the Help page for platform guidance and rollout notes.</p>
          </div>
        </article>
      </section>

      <PromptLibraryTemplateFormModal
        isOpen={isModalOpen}
        initialTemplate={editingTemplate}
        onClose={() => {
          setIsModalOpen(false);
          setEditingTemplate(null);
        }}
        onSubmit={handleCreate}
      />
    </AppShell>
  );
}
