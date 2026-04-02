from __future__ import annotations

import os
from dataclasses import dataclass
from functools import lru_cache

from dotenv import load_dotenv


load_dotenv()


def _get_bool(name: str, default: bool) -> bool:
    value = os.getenv(name)
    if value is None:
        return default

    return value.strip().lower() in {"1", "true", "yes", "on"}


def _get_int(name: str, default: int) -> int:
    value = os.getenv(name)
    if value is None:
        return default

    try:
        return int(value)
    except ValueError:
        return default


@dataclass(frozen=True)
class Settings:
    app_env: str = "development"
    host: str = "127.0.0.1"
    port: int = 8000
    openai_api_key: str | None = None
    llm_api_key: str | None = None
    llm_model: str = "gpt-4o-mini"
    enable_mock_fallback: bool = True
    enable_real_llm: bool = False
    request_timeout_seconds: int = 30
    max_input_chars: int = 20000
    max_chunk_chars: int = 4000

    @property
    def effective_api_key(self) -> str | None:
        return self.llm_api_key or self.openai_api_key


@lru_cache(maxsize=1)
def get_settings() -> Settings:
    return Settings(
        app_env=os.getenv("APP_ENV", "development"),
        host=os.getenv("HOST", "127.0.0.1"),
        port=_get_int("PORT", 8000),
        openai_api_key=os.getenv("OPENAI_API_KEY"),
        llm_api_key=os.getenv("LLM_API_KEY"),
        llm_model=os.getenv("LLM_MODEL", "gpt-4o-mini"),
        enable_mock_fallback=_get_bool("ENABLE_MOCK_FALLBACK", True),
        enable_real_llm=_get_bool("ENABLE_REAL_LLM", False),
        request_timeout_seconds=_get_int("REQUEST_TIMEOUT_SECONDS", 30),
        max_input_chars=_get_int("MAX_INPUT_CHARS", 20000),
        max_chunk_chars=_get_int("MAX_CHUNK_CHARS", 4000),
    )
