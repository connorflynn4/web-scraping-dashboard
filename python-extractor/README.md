# Python Extractor

This service receives page HTML plus extraction instructions, cleans the content, runs either a real LLM call or a safe local fallback, validates the response, and returns strict location objects to the .NET worker.

## Local setup

```powershell
cd python-extractor
python -m venv .venv
.\.venv\Scripts\Activate.ps1
pip install -r requirements.txt
Copy-Item .env.example .env
uvicorn main:app --reload
```

The service starts on `http://127.0.0.1:8000` by default.

## Docker

This service is also started by the root-level Compose stack:

```powershell
docker compose up --build
```

Inside Docker it listens on `0.0.0.0:8000`, and the backend reaches it through:

```text
http://python-extractor:8000
```

## Environment variables

- `ENABLE_REAL_LLM=false` keeps the service in safe fallback mode.
- `ENABLE_MOCK_FALLBACK=true` allows the service to keep working if no API key is configured or the provider fails.
- `OPENAI_API_KEY` or `LLM_API_KEY` can be set to enable real provider calls.
- `LLM_MODEL` controls the model name sent to the provider.

## Endpoints

### Health

```powershell
Invoke-RestMethod http://127.0.0.1:8000/health
```

### Extract locations

```powershell
$body = @{
  source_url = "http://localhost:5164/health"
  html = "<html><body><h1>Demo Store</h1><p>Call us at +1 555 0100</p></body></html>"
  schema_definition = '{"type":"object","name":"Location"}'
  example_input = $null
  example_output = $null
  prompt_instructions = "Extract location records."
} | ConvertTo-Json -Depth 5

Invoke-RestMethod http://127.0.0.1:8000/extract/locations `
  -Method Post `
  -ContentType "application/json" `
  -Body $body
```

## Backend integration

The .NET worker sends fetched HTML to `POST /extract/locations` whenever a source uses `Ai` or `Hybrid` extraction. If the provider is unavailable, the Python service can still return validated fallback records so the worker pipeline remains demonstrable locally.
