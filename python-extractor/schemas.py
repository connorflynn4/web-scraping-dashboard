from __future__ import annotations

from typing import Any
from uuid import UUID

from pydantic import BaseModel, ConfigDict, Field, model_validator


class HealthResponse(BaseModel):
    status: str
    service: str
    utcTime: str


class LocationExtractionRequest(BaseModel):
    model_config = ConfigDict(extra="forbid")

    source_url: str = Field(min_length=1, max_length=2000)
    html: str = Field(min_length=1)
    schema_definition: str = Field(min_length=1)
    example_input: str | None = None
    example_output: str | None = None
    prompt_instructions: str | None = None


class LocationDto(BaseModel):
    model_config = ConfigDict(extra="forbid")

    name: str | None = None
    street: str | None = None
    city: str | None = None
    region: str | None = None
    postal_code: str | None = None
    country: str | None = None
    phone: str | None = None
    hours: str | None = None
    latitude: float | None = None
    longitude: float | None = None
    external_id: str | None = None
    raw_fragment: str | None = None


class ExtractionDiagnostics(BaseModel):
    model_config = ConfigDict(extra="forbid")

    cleaned_text_length: int
    html_length: int
    chunk_count: int
    provider_used: str
    warning_messages: list[str] = Field(default_factory=list)


class LocationExtractionResponse(BaseModel):
    model_config = ConfigDict(extra="forbid")

    source_url: str
    location_count: int
    locations: list[LocationDto]
    used_fallback: bool
    extraction_mode: str
    diagnostics: ExtractionDiagnostics

    @model_validator(mode="after")
    def ensure_count_matches_locations(self) -> "LocationExtractionResponse":
        self.location_count = len(self.locations)
        return self


class ProviderLocationCollection(BaseModel):
    model_config = ConfigDict(extra="forbid")

    locations: list[LocationDto]


class ErrorResponse(BaseModel):
    title: str
    status: int
    detail: str
    diagnostics: dict[str, Any] | None = None


class CompanySyncRequest(BaseModel):
    model_config = ConfigDict(extra="forbid")

    company_id: UUID
    company_name: str = Field(min_length=1, max_length=200)
    slug: str = Field(min_length=1, max_length=150)
    website: str = Field(min_length=1, max_length=2000)
    adapter_key: str = Field(min_length=1, max_length=100)
    source_url: str = Field(min_length=1, max_length=2000)


class CompanyLocationDto(BaseModel):
    model_config = ConfigDict(extra="forbid")

    external_id: str | None = None
    location_name: str | None = None
    street: str | None = None
    city: str | None = None
    region: str | None = None
    postal_code: str | None = None
    country: str | None = None
    phone: str | None = None
    hours: str | None = None
    latitude: float | None = None
    longitude: float | None = None
    raw_fragment: str | None = None


class CompanySyncDiagnostics(BaseModel):
    model_config = ConfigDict(extra="forbid")

    provider_used: str
    used_browser: bool
    candidate_count: int
    warning_messages: list[str] = Field(default_factory=list)


class CompanySyncResponse(BaseModel):
    model_config = ConfigDict(extra="forbid")

    source_url: str
    adapter_key: str
    location_count: int
    locations: list[CompanyLocationDto]
    used_fallback: bool
    sync_mode: str
    diagnostics: CompanySyncDiagnostics

    @model_validator(mode="after")
    def ensure_count_matches_locations(self) -> "CompanySyncResponse":
        self.location_count = len(self.locations)
        self.diagnostics.candidate_count = len(self.locations)
        return self
