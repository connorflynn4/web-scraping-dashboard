# Admin Dashboard

This is the internal admin UI for the scraper platform. It sits on top of the existing .NET admin API and uses a small Next.js rewrite so frontend requests can stay same-origin in local development.

## Stack

- Next.js
- TypeScript
- Tailwind CSS
- Axios
- MapLibre GL

## Run locally

From [admin-dashboard](C:\Users\conno\Documents\web_scraping_dashboard\admin-dashboard):

```powershell
cmd /c npm install --cache .npm-cache
cmd /c npm run dev
```

The dashboard runs on [http://localhost:3000](http://localhost:3000) by default.

## Backend dependency

Start the existing backend stack first:

- API on [http://localhost:5164](http://localhost:5164)
- Worker
- Python extractor if you want to exercise `ai` or `hybrid` sources

The frontend proxies `/backend-api/*` to `http://localhost:5164/*` by default.

If your API runs somewhere else, set `API_BASE_URL` before starting Next:

```powershell
$env:API_BASE_URL="http://localhost:5164"
cmd /c npm run dev
```

## Suggested verification flow

1. Start the backend API and worker.
2. Start the dashboard.
3. Open [http://localhost:3000](http://localhost:3000).
4. Create a source on the Sources page.
5. Trigger a job on the Jobs page.
6. Confirm the job reaches `Succeeded` or `Failed`.
7. Open Results to inspect the table and map.
