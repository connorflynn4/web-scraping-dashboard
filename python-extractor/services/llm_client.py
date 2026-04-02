from __future__ import annotations

import json
from typing import Any

import httpx

from config import Settings
from schemas import ProviderLocationCollection


class LlmUnavailableError(Exception):
    pass


class LlmResponseError(Exception):
    pass


class LlmClient:
    def __init__(self, settings: Settings) -> None:
        self._settings = settings

    async def extract_locations(self, messages: list[dict[str, str]]) -> ProviderLocationCollection:
        if not self._settings.enable_real_llm:
            raise LlmUnavailableError("Real LLM extraction is disabled.")

        if not self._settings.effective_api_key:
            raise LlmUnavailableError("No LLM API key is configured.")

        payload: dict[str, Any] = {
            "model": self._settings.llm_model,
            "messages": messages,
            "response_format": {"type": "json_object"},
            "temperature": 0,
        }

        timeout = httpx.Timeout(self._settings.request_timeout_seconds)

        async with httpx.AsyncClient(timeout=timeout) as client:
            response = await client.post(
                "https://api.openai.com/v1/chat/completions",
                headers={
                    "Authorization": f"Bearer {self._settings.effective_api_key}",
                    "Content-Type": "application/json",
                },
                json=payload,
            )

        if response.status_code >= 400:
            raise LlmResponseError(f"LLM provider returned HTTP {response.status_code}.")

        data = response.json()

        try:
            content = data["choices"][0]["message"]["content"]
        except (KeyError, IndexError, TypeError) as exc:
            raise LlmResponseError("LLM provider response did not contain message content.") from exc

        try:
            parsed = json.loads(content)
        except json.JSONDecodeError as exc:
            repaired = _extract_json_object(content)
            if repaired is None:
                raise LlmResponseError("LLM provider returned malformed JSON content.") from exc
            parsed = repaired

        return ProviderLocationCollection.model_validate(parsed)


def _extract_json_object(raw: str) -> dict[str, Any] | None:
    start = raw.find("{")
    end = raw.rfind("}")
    if start == -1 or end == -1 or end <= start:
        return None

    candidate = raw[start:end + 1]
    try:
        return json.loads(candidate)
    except json.JSONDecodeError:
        return None
