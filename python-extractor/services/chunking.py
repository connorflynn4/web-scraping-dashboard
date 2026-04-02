from __future__ import annotations


def truncate_text(text: str, max_chars: int) -> str:
    if max_chars <= 0 or len(text) <= max_chars:
        return text

    return text[:max_chars]


def chunk_text(text: str, max_chunk_chars: int) -> list[str]:
    if not text.strip():
        return []

    if max_chunk_chars <= 0 or len(text) <= max_chunk_chars:
        return [text]

    paragraphs = [part.strip() for part in text.split("\n\n") if part.strip()]
    chunks: list[str] = []
    current: list[str] = []
    current_length = 0

    for paragraph in paragraphs:
        paragraph_length = len(paragraph)

        if paragraph_length >= max_chunk_chars:
            if current:
                chunks.append("\n\n".join(current))
                current = []
                current_length = 0

            for index in range(0, paragraph_length, max_chunk_chars):
                chunks.append(paragraph[index:index + max_chunk_chars])

            continue

        separator = 2 if current else 0
        if current_length + separator + paragraph_length > max_chunk_chars:
            chunks.append("\n\n".join(current))
            current = [paragraph]
            current_length = paragraph_length
            continue

        current.append(paragraph)
        current_length += separator + paragraph_length

    if current:
        chunks.append("\n\n".join(current))

    return chunks or [text[:max_chunk_chars]]
