from __future__ import annotations

from schemas import LocationExtractionRequest


def build_location_extraction_messages(
    request: LocationExtractionRequest,
    cleaned_text: str,
    candidate_blocks: list[str],
    chunks: list[str],
) -> list[dict[str, str]]:
    examples: list[str] = []
    if request.example_input:
        examples.append(f"Example input:\n{request.example_input}")
    if request.example_output:
        examples.append(f"Example output:\n{request.example_output}")

    candidate_section = "\n".join(f"- {block}" for block in candidate_blocks[:10]) or "- none"
    chunk_section = "\n\n---\n\n".join(chunks[:3]) if chunks else cleaned_text

    system_message = (
        "You extract structured business location data from noisy webpage content. "
        "Return strict JSON only. Never invent missing fields. Use null when a value is unknown. "
        "Extract every distinct store or location explicitly present in the content."
    )

    user_message = f"""
Source URL:
{request.source_url}

Schema definition:
{request.schema_definition}

Instructions:
{request.prompt_instructions or "Extract store or location entries only from the provided content."}

Rules:
- Return a JSON object with a single property named "locations".
- "locations" must be an array.
- Each array item must contain exactly these keys:
  name, street, city, region, postal_code, country, phone, hours, latitude, longitude, external_id, raw_fragment
- Never fabricate address, phone, hours, coordinates, or IDs.
- Use null when unknown.
- If multiple locations exist, return all of them.
- If no locations exist, return an empty array.

Candidate text blocks:
{candidate_section}

Cleaned content:
{chunk_section}

{chr(10).join(examples)}
""".strip()

    return [
        {"role": "system", "content": system_message},
        {"role": "user", "content": user_message},
    ]
