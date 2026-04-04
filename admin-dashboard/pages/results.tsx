import { useState } from "react";

import { AppShell } from "@/components/layout/AppShell";
import { ResultsMap } from "@/components/results/ResultsMap";
import { EmptyState } from "@/components/ui/EmptyState";
import { LoadingState } from "@/components/ui/LoadingState";
import { Notice } from "@/components/ui/Notice";
import { useAsyncData } from "@/hooks/useAsyncData";
import { getCompanies } from "@/services/companyService";
import { formatCoordinates, formatDateTime } from "@/services/formatters";
import { getResults } from "@/services/resultService";

export default function ResultsPage() {
  const [selectedCompanyId, setSelectedCompanyId] = useState<string>("");
  const [selectedResultId, setSelectedResultId] = useState<string | null>(null);

  const companiesState = useAsyncData(async () => getCompanies(), []);
  const resultsState = useAsyncData(
    async () =>
      getResults({
        companyId: selectedCompanyId || undefined
      }),
    [selectedCompanyId]
  );

  const mappableCount =
    resultsState.data?.filter((result) => result.latitude != null && result.longitude != null)
      .length ?? 0;

  return (
    <AppShell
      title="Locations"
      description="Explore normalized location records in table and map views, then filter by company to focus on the markets that matter."
    >
      {resultsState.error ? <Notice kind="error" message={resultsState.error} /> : null}

      <section className="panel flex flex-col gap-4 px-5 py-5 lg:flex-row lg:items-end lg:justify-between">
        <div>
          <h3 className="text-lg font-bold text-ink-900">Filter results</h3>
          <p className="mt-1 text-sm text-ink-700">
            Narrow the result set by company, then select any row to focus the map.
          </p>
        </div>

        <label className="w-full max-w-sm">
          <span className="field-label">Company</span>
          <select
            className="field-input"
            value={selectedCompanyId}
            onChange={(event) => {
              setSelectedCompanyId(event.target.value);
              setSelectedResultId(null);
            }}
          >
            <option value="">All companies</option>
            {(companiesState.data ?? []).map((company) => (
              <option key={company.id} value={company.id}>
                {company.name}
              </option>
            ))}
          </select>
        </label>
      </section>

      {resultsState.isLoading && !resultsState.data ? (
        <LoadingState label="Loading results..." />
      ) : resultsState.data && resultsState.data.length > 0 ? (
        <div className="grid gap-6 xl:grid-cols-[1.1fr_0.9fr]">
          <section className="table-shell">
            <div className="flex items-center justify-between border-b border-ink-200 px-5 py-4">
              <div>
                <h3 className="text-lg font-bold text-ink-900">Result table</h3>
                <p className="mt-1 text-sm text-ink-700">
                  {resultsState.data.length} rows | {mappableCount} with coordinates
                </p>
              </div>
            </div>

            <div className="max-h-[520px] overflow-auto">
              <table className="table-base">
                <thead>
                  <tr>
                    <th>Location</th>
                    <th>Address</th>
                    <th>Coordinates</th>
                    <th>Created</th>
                  </tr>
                </thead>
                <tbody className="divide-y divide-ink-100">
                  {resultsState.data.map((result) => {
                    const isSelected = selectedResultId === result.id;

                    return (
                      <tr
                        key={result.id}
                        className={`table-row-interactive ${isSelected ? "bg-accent-50" : ""}`}
                        onClick={() => setSelectedResultId(result.id)}
                      >
                        <td>
                          <div className="font-semibold text-ink-900">
                            {result.locationName ?? "Unnamed location"}
                          </div>
                          {result.companyName ? (
                            <div className="mt-1 text-xs font-medium text-ink-600">{result.companyName}</div>
                          ) : null}
                          <div className="mt-1 text-xs text-ink-500">{result.id}</div>
                        </td>
                        <td>
                          {[result.street, result.city, result.region, result.postalCode, result.country]
                            .filter(Boolean)
                            .join(", ") || "No address data"}
                        </td>
                        <td>{formatCoordinates(result.latitude, result.longitude)}</td>
                        <td>{formatDateTime(result.createdAtUtc)}</td>
                      </tr>
                    );
                  })}
                </tbody>
              </table>
            </div>
          </section>

          <ResultsMap
            results={resultsState.data}
            selectedResultId={selectedResultId}
            onSelect={setSelectedResultId}
          />
        </div>
      ) : (
        <EmptyState
          title="No results yet"
          description="Run a sync to populate normalized location records and map-ready coordinates."
        />
      )}
    </AppShell>
  );
}
