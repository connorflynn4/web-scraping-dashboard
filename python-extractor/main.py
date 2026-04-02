from __future__ import annotations

from datetime import datetime, timezone

from fastapi import FastAPI, HTTPException, Request
from fastapi.exceptions import RequestValidationError
from fastapi.responses import JSONResponse

from config import get_settings
from schemas import ErrorResponse, HealthResponse, LocationExtractionRequest, LocationExtractionResponse
from services.extractor import LocationExtractionService


settings = get_settings()
app = FastAPI(title="Python Extractor", version="0.1.0")
extractor_service = LocationExtractionService(settings)


@app.exception_handler(RequestValidationError)
async def validation_exception_handler(_: Request, exc: RequestValidationError) -> JSONResponse:
    payload = ErrorResponse(
        title="Invalid request payload.",
        status=400,
        detail="The request body did not match the expected schema.",
        diagnostics={"errors": exc.errors()},
    )
    return JSONResponse(status_code=400, content=payload.model_dump())


@app.exception_handler(Exception)
async def unhandled_exception_handler(_: Request, exc: Exception) -> JSONResponse:
    payload = ErrorResponse(
        title="Unexpected extraction error.",
        status=500,
        detail="The extraction service encountered an unexpected error.",
        diagnostics={"error_type": type(exc).__name__},
    )
    return JSONResponse(status_code=500, content=payload.model_dump())


@app.get("/health", response_model=HealthResponse)
async def health() -> HealthResponse:
    return HealthResponse(
        status="Healthy",
        service="python-extractor",
        utcTime=datetime.now(timezone.utc).isoformat(),
    )


@app.post("/extract/locations", response_model=LocationExtractionResponse)
async def extract_locations(request: LocationExtractionRequest) -> LocationExtractionResponse:
    try:
        return await extractor_service.extract_locations(request)
    except ValueError as exc:
        raise HTTPException(status_code=400, detail=str(exc)) from exc
