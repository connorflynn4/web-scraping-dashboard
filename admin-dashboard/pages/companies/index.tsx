import Link from "next/link";
import { useState } from "react";

import { CompanyFormModal } from "@/components/forms/CompanyFormModal";
import { AppShell } from "@/components/layout/AppShell";
import { Button } from "@/components/ui/Button";
import { EmptyState } from "@/components/ui/EmptyState";
import { LoadingState } from "@/components/ui/LoadingState";
import { Notice } from "@/components/ui/Notice";
import { useAsyncData } from "@/hooks/useAsyncData";
import { getApiErrorMessage } from "@/services/api";
import { createCompany, getCompanies, updateCompany } from "@/services/companyService";
import { formatDateTime } from "@/services/formatters";
import type { CompanyDetail, CreateOrUpdateCompanyRequest } from "@/types/api";

type NoticeState = { kind: "success" | "error"; message: string } | null;

export default function CompaniesPage() {
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [editingCompany, setEditingCompany] = useState<CompanyDetail | null>(null);
  const [notice, setNotice] = useState<NoticeState>(null);

  const companiesState = useAsyncData(async () => getCompanies(), []);

  function openCreateModal() {
    setEditingCompany(null);
    setIsModalOpen(true);
  }

  async function handleSubmit(values: CreateOrUpdateCompanyRequest) {
    try {
      if (editingCompany) {
        await updateCompany(editingCompany.id, values);
        setNotice({ kind: "success", message: "Company updated." });
      } else {
        await createCompany(values);
        setNotice({ kind: "success", message: "Company created." });
      }

      setIsModalOpen(false);
      setEditingCompany(null);
      await companiesState.reload();
    } catch (caughtError) {
      throw new Error(getApiErrorMessage(caughtError, "Unable to save company."));
    }
  }


  return (
    <AppShell
      title="Companies"
      description="Manage the businesses you monitor, review active location counts, and open any account for a full catalog view."
      actionSlot={
        <Button variant="secondary" onClick={openCreateModal}>
          Add company
        </Button>
      }
    >
      {notice ? <Notice kind={notice.kind} message={notice.message} /> : null}
      {companiesState.error ? <Notice kind="error" message={companiesState.error} /> : null}

      {companiesState.isLoading && !companiesState.data ? (
        <LoadingState label="Loading companies..." />
      ) : (companiesState.data ?? []).length > 0 ? (
        <section className="table-shell">
          <div className="overflow-x-auto">
            <table className="table-base">
              <thead>
                <tr>
                  <th>Company</th>
                  <th>Industry</th>
                  <th>Locations</th>
                  <th>Last Sync</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-ink-100">
                {(companiesState.data ?? []).map((company) => (
                  <tr key={company.id}>
                    <td className="min-w-[20rem]">
                      <div className="font-semibold text-ink-900">
                        <Link href={`/companies/${company.id}`} className="hover:text-accent-700">
                          {company.name}
                        </Link>
                      </div>
                      <div className="mt-1 text-xs text-ink-500">
                        {company.isActive ? "Active" : "Inactive"}
                      </div>
                    </td>
                    <td>{company.industry}</td>
                    <td>
                      <span className="font-semibold text-ink-900">{company.locationCount}</span>
                    </td>
                    <td>{formatDateTime(company.lastSyncedAtUtc) || "Never"}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </section>
      ) : (
        <EmptyState
          title="No companies yet"
          description="Add your first company to start tracking locations, pricing signals, and sync activity."
        />
      )}

      <CompanyFormModal
        isOpen={isModalOpen}
        initialCompany={editingCompany}
        onClose={() => {
          setIsModalOpen(false);
          setEditingCompany(null);
        }}
        onSubmit={handleSubmit}
      />
    </AppShell>
  );
}
