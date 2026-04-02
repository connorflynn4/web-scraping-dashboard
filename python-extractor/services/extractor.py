from __future__ import annotations

from schemas import (
    ExtractionDiagnostics,
    LocationDto,
    LocationExtractionRequest,
    LocationExtractionResponse,
    ProviderLocationCollection,
)
from services.chunking import chunk_text
from services.fallback_extractor import extract_fallback_locations
from services.html_cleaner import clean_html
from services.llm_client import LlmClient, LlmResponseError, LlmUnavailableError
from services.prompt_builder import build_location_extraction_messages


class LocationExtractionService:
    def __init__(self, settings) -> None:
        self._settings = settings
        self._llm_client = LlmClient(settings)

    async def extract_locations(self, request: LocationExtractionRequest) -> LocationExtractionResponse:
        cleaned = clean_html(request.html, self._settings.max_input_chars)
        chunks = chunk_text(cleaned.cleaned_text, self._settings.max_chunk_chars)
        warnings: list[str] = []
        used_fallback = False
        provider_used = "fallback"
        extraction_mode = "fallback"

        locations: list[LocationDto]

        if self._settings.enable_real_llm:
            messages = build_location_extraction_messages(
                request,
                cleaned.cleaned_text,
                cleaned.candidate_blocks,
                chunks,
            )

            try:
                provider_result = await self._llm_client.extract_locations(messages)
                locations = self._validate_provider_locations(provider_result)
                provider_used = "openai-chat-completions"
                extraction_mode = "llm"
            except (LlmUnavailableError, LlmResponseError, ValueError) as exc:
                if not self._settings.enable_mock_fallback:
                    raise ValueError("The extraction provider failed and mock fallback is disabled.") from exc

                warnings.append(str(exc))
                locations = extract_fallback_locations(
                    request.source_url,
                    cleaned.cleaned_text,
                    cleaned.candidate_blocks,
                )
                used_fallback = True
        else:
            warnings.append("Real LLM extraction is disabled; using fallback extraction.")
            locations = extract_fallback_locations(
                request.source_url,
                cleaned.cleaned_text,
                cleaned.candidate_blocks,
            )
            used_fallback = True

        diagnostics = ExtractionDiagnostics(
            cleaned_text_length=len(cleaned.cleaned_text),
            html_length=cleaned.html_length,
            chunk_count=max(1, len(chunks)),
            provider_used=provider_used,
            warning_messages=warnings,
        )

        return LocationExtractionResponse(
            source_url=request.source_url,
            location_count=len(locations),
            locations=locations,
            used_fallback=used_fallback,
            extraction_mode=extraction_mode,
            diagnostics=diagnostics,
        )

    @staticmethod
    def _validate_provider_locations(result: ProviderLocationCollection) -> list[LocationDto]:
        return [LocationDto.model_validate(location.model_dump()) for location in result.locations]
