from __future__ import annotations

import re
from dataclasses import dataclass
from urllib.parse import urlparse

import httpx

from schemas import CompanyLocationDto, CompanySyncDiagnostics, CompanySyncRequest, CompanySyncResponse
from services.html_cleaner import clean_html


PHONE_PATTERN = re.compile(r"(?:\+?\d[\d\-\s().]{7,}\d)")
ADDRESS_PATTERN = re.compile(r"\b\d{1,6}\s+[A-Za-z0-9.'#\-\s]{5,}")
POSTAL_PATTERN = re.compile(r"\b[A-Z]\d[A-Z]\s?\d[A-Z]\d|\b\d{5}(?:-\d{4})?\b", re.IGNORECASE)


@dataclass(frozen=True)
class AdapterResult:
    locations: list[CompanyLocationDto]
    used_fallback: bool
    sync_mode: str
    diagnostics: CompanySyncDiagnostics


class BaseCompanyAdapter:
    adapter_key = "generic"
    uses_browser = False

    def __init__(self, settings) -> None:
        self._settings = settings

    async def run(self, request: CompanySyncRequest) -> AdapterResult:
        warnings: list[str] = []
        html = await self._fetch_html(request, warnings)

        if html:
            cleaned = clean_html(html, self._settings.max_input_chars)
            parsed_locations = self._parse_candidate_blocks(request, cleaned.candidate_blocks)

            if parsed_locations:
                return AdapterResult(
                    locations=parsed_locations,
                    used_fallback=False,
                    sync_mode="adapter-http",
                    diagnostics=CompanySyncDiagnostics(
                        provider_used=f"adapter:{self.adapter_key}",
                        used_browser=self.uses_browser,
                        candidate_count=len(parsed_locations),
                        warning_messages=warnings,
                    ),
                )

            warnings.append("Fetched company page but no address-like location blocks were detected.")

        fallback_locations = self._build_fallback_locations(request)
        warnings.append("Using seeded adapter fallback locations for this company.")

        return AdapterResult(
            locations=fallback_locations,
            used_fallback=True,
            sync_mode="adapter-seeded-fallback",
            diagnostics=CompanySyncDiagnostics(
                provider_used=f"adapter:{self.adapter_key}",
                used_browser=self.uses_browser,
                candidate_count=len(fallback_locations),
                warning_messages=warnings,
            ),
        )

    async def _fetch_html(self, request: CompanySyncRequest, warnings: list[str]) -> str | None:
        targets = [request.source_url]

        if request.website not in targets:
            targets.append(request.website)

        timeout = httpx.Timeout(self._settings.request_timeout_seconds)

        async with httpx.AsyncClient(timeout=timeout, follow_redirects=True) as client:
            for target in targets:
                try:
                    response = await client.get(target)
                    response.raise_for_status()
                    return response.text
                except Exception as exc:  # noqa: BLE001
                    warnings.append(f"Failed to fetch {target}: {type(exc).__name__}")

        return None

    def _parse_candidate_blocks(
        self,
        request: CompanySyncRequest,
        candidate_blocks: list[str],
    ) -> list[CompanyLocationDto]:
        locations: list[CompanyLocationDto] = []

        for index, block in enumerate(candidate_blocks[:12], start=1):
            if len(block) < 25:
                continue

            address_match = ADDRESS_PATTERN.search(block)
            if address_match is None:
                continue

            phone_match = PHONE_PATTERN.search(block)
            postal_match = POSTAL_PATTERN.search(block)
            address_text = address_match.group(0).strip(" ,")
            remainder = block[address_match.end():].strip(" ,")
            segments = [segment.strip() for segment in remainder.split(",") if segment.strip()]

            city = segments[0] if segments else None
            region = segments[1] if len(segments) > 1 else None
            country = segments[2] if len(segments) > 2 else "United States"

            locations.append(
                CompanyLocationDto(
                    external_id=f"{request.slug}:{self.adapter_key}:{index}",
                    location_name=f"{request.company_name} Location {index}",
                    street=address_text,
                    city=city,
                    region=region,
                    postal_code=postal_match.group(0).upper() if postal_match else None,
                    country=country,
                    phone=phone_match.group(0).strip() if phone_match else None,
                    hours=None,
                    latitude=None,
                    longitude=None,
                    raw_fragment=block[:500],
                )
            )

        return locations

    def _build_fallback_locations(self, request: CompanySyncRequest) -> list[CompanyLocationDto]:
        host = urlparse(request.website).hostname or request.slug
        host_label = host.replace("www.", "").split(".")[0].replace("-", " ").title()
        seed_cities = self._seed_cities()

        return [
            CompanyLocationDto(
                external_id=f"{request.slug}:{self.adapter_key}:{index + 1}",
                location_name=f"{request.company_name} {city} Location",
                street=f"{100 + (index * 17)} {host_label} Ave",
                city=city,
                region=region,
                postal_code=postal_code,
                country=country,
                phone=f"+1 555 01{index + 10:02d}",
                hours="Mon-Sun 10:00-21:00",
                latitude=latitude,
                longitude=longitude,
                raw_fragment=f"Seeded fallback location for {request.company_name} in {city}.",
            )
            for index, (city, region, postal_code, country, latitude, longitude) in enumerate(seed_cities)
        ]

    def _seed_cities(self) -> list[tuple[str, str, str, str, float, float]]:
        return [
            ("Seattle", "WA", "98101", "United States", 47.6097, -122.3331),
            ("Portland", "OR", "97204", "United States", 45.5152, -122.6784),
            ("Vancouver", "BC", "V6B 1A1", "Canada", 49.2827, -123.1207),
        ]


class ChipotleAdapter(BaseCompanyAdapter):
    adapter_key = "chipotle"

    def _seed_cities(self) -> list[tuple[str, str, str, str, float, float]]:
        return [
            ("Denver", "CO", "80202", "United States", 39.7499, -104.9954),
            ("Chicago", "IL", "60601", "United States", 41.8837, -87.6233),
            ("Phoenix", "AZ", "85004", "United States", 33.4517, -112.0712),
            ("Los Angeles", "CA", "90012", "United States", 34.0537, -118.2428),
        ]


class SweetgreenAdapter(BaseCompanyAdapter):
    adapter_key = "sweetgreen"

    def _seed_cities(self) -> list[tuple[str, str, str, str, float, float]]:
        return [
            ("San Francisco", "CA", "94103", "United States", 37.7764, -122.4172),
            ("New York", "NY", "10012", "United States", 40.7259, -73.9980),
            ("Boston", "MA", "02110", "United States", 42.3566, -71.0552),
        ]


class CompanySyncService:
    def __init__(self, settings) -> None:
        self._registry = {
            adapter.adapter_key: adapter
            for adapter in (
                BaseCompanyAdapter(settings),
                ChipotleAdapter(settings),
                SweetgreenAdapter(settings),
            )
        }

    async def sync_locations(self, request: CompanySyncRequest) -> CompanySyncResponse:
        adapter_key = request.adapter_key.strip().lower()
        adapter = self._registry.get(adapter_key)

        if adapter is None:
            raise ValueError(
                f"Adapter '{request.adapter_key}' is not registered. Use one of: {', '.join(sorted(self._registry))}."
            )

        result = await adapter.run(request)

        return CompanySyncResponse(
            source_url=request.source_url,
            adapter_key=adapter.adapter_key,
            location_count=len(result.locations),
            locations=result.locations,
            used_fallback=result.used_fallback,
            sync_mode=result.sync_mode,
            diagnostics=result.diagnostics,
        )
