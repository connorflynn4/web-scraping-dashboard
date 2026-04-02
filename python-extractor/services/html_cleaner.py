from __future__ import annotations

import re
from dataclasses import dataclass
from typing import Iterable

from bs4 import BeautifulSoup, Comment

from services.chunking import truncate_text


REMOVED_TAGS = ("script", "style", "noscript", "svg", "canvas")
BLOCK_TAGS = ("article", "div", "li", "main", "p", "section", "td")


@dataclass(frozen=True)
class CleanedHtmlContent:
    cleaned_text: str
    candidate_blocks: list[str]
    html_length: int


def clean_html(html: str, max_input_chars: int) -> CleanedHtmlContent:
    soup = BeautifulSoup(html, "lxml")

    for tag_name in REMOVED_TAGS:
        for tag in soup.find_all(tag_name):
            tag.decompose()

    for comment in soup.find_all(string=lambda text: isinstance(text, Comment)):
        comment.extract()

    candidate_blocks = _extract_candidate_blocks(soup)
    visible_text = _extract_visible_text(soup)
    normalized_text = _normalize_whitespace(visible_text)
    truncated_text = truncate_text(normalized_text, max_input_chars)

    return CleanedHtmlContent(
        cleaned_text=truncated_text,
        candidate_blocks=[truncate_text(block, 500) for block in candidate_blocks[:25]],
        html_length=len(html),
    )


def _extract_candidate_blocks(soup: BeautifulSoup) -> list[str]:
    blocks: list[str] = []

    for node in soup.find_all(BLOCK_TAGS):
        text = _normalize_whitespace(node.get_text(" ", strip=True))
        if len(text) < 20:
            continue
        if text in blocks:
            continue

        blocks.append(text)

    return blocks


def _extract_visible_text(soup: BeautifulSoup) -> str:
    fragments = list(_iter_visible_fragments(soup))
    return "\n\n".join(fragment for fragment in fragments if fragment)


def _iter_visible_fragments(soup: BeautifulSoup) -> Iterable[str]:
    body = soup.body or soup

    for node in body.find_all(BLOCK_TAGS):
        text = _normalize_whitespace(node.get_text(" ", strip=True))
        if text:
            yield text

    if not body.find_all(BLOCK_TAGS):
        fallback_text = _normalize_whitespace(body.get_text(" ", strip=True))
        if fallback_text:
            yield fallback_text


def _normalize_whitespace(value: str) -> str:
    collapsed = re.sub(r"\s+", " ", value).strip()
    collapsed = collapsed.replace(" | ", "\n")
    collapsed = collapsed.replace(" • ", "\n")
    return collapsed
