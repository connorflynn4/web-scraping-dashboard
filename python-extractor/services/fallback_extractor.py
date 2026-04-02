from __future__ import annotations

import re
from urllib.parse import urlparse

from schemas import LocationDto


PHONE_PATTERN = re.compile(r"(?:\+?\d[\d\-\s().]{7,}\d)")


def extract_fallback_locations(
    source_url: str,
    cleaned_text: str,
    candidate_blocks: list[str],
) -> list[LocationDto]:
    phone_match = PHONE_PATTERN.search(cleaned_text)
    raw_fragment = candidate_blocks[0] if candidate_blocks else cleaned_text[:300] or None
    host = urlparse(source_url).hostname or "source"
    host_name = host.replace("www.", "").split(".")[0].replace("-", " ").title()

    return [
        LocationDto(
            name=f"{host_name} Main Location",
            street=None,
            city=None,
            region=None,
            postal_code=None,
            country=None,
            phone=phone_match.group(0).strip() if phone_match else None,
            hours=None,
            latitude=None,
            longitude=None,
            external_id=f"{host}:fallback:1",
            raw_fragment=raw_fragment,
        )
    ]
