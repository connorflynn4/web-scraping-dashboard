import { useEffect, useMemo, useRef } from "react";

import { formatCoordinates } from "@/services/formatters";
import type { ResultListItem } from "@/types/api";

const mapStyleUrl = "https://demotiles.maplibre.org/style.json";

export interface ResultsMapProps {
  results: ResultListItem[];
  selectedResultId?: string | null;
  onSelect: (resultId: string) => void;
}

export function ResultsMap({ results, selectedResultId, onSelect }: ResultsMapProps) {
  const mapContainerRef = useRef<HTMLDivElement | null>(null);
  const mapRef = useRef<import("maplibre-gl").Map | null>(null);
  const markersRef = useRef<import("maplibre-gl").Marker[]>([]);
  const hasFitBoundsRef = useRef(false);

  const mappableResults = useMemo(
    () =>
      results.filter(
        (result) => result.latitude != null && result.longitude != null
      ) as Array<ResultListItem & { latitude: number; longitude: number }>,
    [results]
  );

  useEffect(() => {
    let active = true;

    async function createMap() {
      if (!mapContainerRef.current || mapRef.current) {
        return;
      }

      const maplibre = await import("maplibre-gl");
      if (!active || !mapContainerRef.current) {
        return;
      }

      const map = new maplibre.Map({
        container: mapContainerRef.current,
        style: mapStyleUrl,
        center: [-98.5795, 39.8283],
        zoom: 3
      });

      map.addControl(new maplibre.NavigationControl(), "top-right");
      mapRef.current = map;
    }

    void createMap();

    return () => {
      active = false;
      markersRef.current.forEach((marker) => marker.remove());
      markersRef.current = [];
      mapRef.current?.remove();
      mapRef.current = null;
      hasFitBoundsRef.current = false;
    };
  }, []);

  useEffect(() => {
    async function syncMarkers() {
      if (!mapRef.current) {
        return;
      }

      const maplibre = await import("maplibre-gl");
      markersRef.current.forEach((marker) => marker.remove());
      markersRef.current = [];

      for (const result of mappableResults) {
        const markerElement = document.createElement("button");
        markerElement.type = "button";
        markerElement.className =
          result.id === selectedResultId ? "map-marker map-marker-selected" : "map-marker";
        markerElement.setAttribute("aria-label", result.locationName ?? "Result marker");

        const popupElement = document.createElement("div");
        popupElement.className = "min-w-48";
        popupElement.innerHTML = `
          <div style="font-weight:700;color:#111827;margin-bottom:6px;">
            ${result.locationName ?? "Unknown location"}
          </div>
          <div style="font-size:12px;color:#4b5563;line-height:1.5;">
            ${[result.street, result.city, result.region, result.country].filter(Boolean).join(", ") || "Address unavailable"}
          </div>
          <div style="font-size:12px;color:#4b5563;line-height:1.5;margin-top:6px;">
            ${formatCoordinates(result.latitude, result.longitude)}
          </div>
        `;

        markerElement.addEventListener("click", () => onSelect(result.id));

        const marker = new maplibre.Marker({ element: markerElement })
          .setLngLat([result.longitude, result.latitude])
          .setPopup(new maplibre.Popup({ offset: 14 }).setDOMContent(popupElement))
          .addTo(mapRef.current);

        markersRef.current.push(marker);
      }

      if (mappableResults.length === 0) {
        hasFitBoundsRef.current = false;
        return;
      }

      const selectedResult = mappableResults.find((result) => result.id === selectedResultId);
      if (selectedResult) {
        mapRef.current.flyTo({
          center: [selectedResult.longitude, selectedResult.latitude],
          zoom: Math.max(mapRef.current.getZoom(), 11),
          essential: true
        });
        return;
      }

      if (!hasFitBoundsRef.current) {
        const bounds = new maplibre.LngLatBounds();
        mappableResults.forEach((result) => bounds.extend([result.longitude, result.latitude]));
        mapRef.current.fitBounds(bounds, { padding: 64, maxZoom: 10, duration: 500 });
        hasFitBoundsRef.current = true;
      }
    }

    void syncMarkers();
  }, [mappableResults, onSelect, selectedResultId]);

  return (
    <div className="panel overflow-hidden">
      <div className="border-b border-ink-100 px-5 py-4">
        <h3 className="text-lg font-bold text-ink-900">Result map</h3>
        <p className="mt-1 text-sm text-ink-700">
          Select a row to focus a marker. Results without coordinates stay in the table only.
        </p>
      </div>

      <div className="relative h-[420px] bg-ink-50">
        <div ref={mapContainerRef} className="h-full w-full" />
        {mappableResults.length === 0 ? (
          <div className="pointer-events-none absolute inset-x-6 bottom-6 rounded-2xl border border-ink-200 bg-white/95 px-4 py-3 text-sm text-ink-700 shadow-panel">
            No coordinates available yet. Results without latitude and longitude still appear in the
            table.
          </div>
        ) : null}
      </div>
    </div>
  );
}
