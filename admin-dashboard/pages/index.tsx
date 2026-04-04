import Head from "next/head";
import Link from "next/link";

const productName = "Signal Atlas";
const productCapsules = [
  "Pricing intelligence",
  "Location catalogs",
  "Run orchestration",
  "Connector registry",
  "Client-ready reporting"
];

const featureCards = [
  {
    eyebrow: "Capture",
    title: "Live market collection",
    description:
      "Collect public pricing, company locations, and competitor signals through one reliable pipeline across HTML, APIs, and browser-rendered flows."
  },
  {
    eyebrow: "Normalize",
    title: "Structured commercial data",
    description:
      "Every run lands as a clean, queryable dataset with current snapshots, historical traceability, and export-ready records."
  },
  {
    eyebrow: "Operate",
    title: "Client-ready workflows",
    description:
      "Companies, benchmarks, locations, and run history live in one polished workspace so teams can move from collection to insight without friction."
  }
];

const processSteps = [
  {
    step: "01",
    title: "Define the market",
    body: "Create companies, pricing analyses, and collection prompts with the exact market scope your team wants to monitor."
  },
  {
    step: "02",
    title: "Run live collection",
    body: "Queue a run from the platform. The worker picks it up, executes the right collection logic, and stores normalized outputs."
  },
  {
    step: "03",
    title: "Review and export",
    body: "Inspect locations, compare pricing, and export structured data your team can use in strategy decks, sales planning, and reporting."
  }
];

export default function LandingPage() {
  return (
    <>
      <Head>
        <title>{`${productName} | Pricing and Location Intelligence`}</title>
        <meta
          name="description"
          content="Signal Atlas is a modern intelligence platform for pricing analysis, location data collection, and competitor monitoring."
        />
      </Head>

      <div className="min-h-screen bg-[#f8f8f5] text-ink-900">
        <div className="mx-auto max-w-7xl px-4 py-6 sm:px-6 lg:px-8">
          <header className="rounded-full border border-black/5 bg-white/90 px-5 py-4 shadow-[0_18px_50px_-28px_rgba(15,23,42,0.35)] backdrop-blur">
            <div className="flex items-center justify-between gap-4">
              <Link href="/" className="flex items-center gap-3">
                <div className="flex h-10 w-10 items-center justify-center rounded-2xl bg-ink-900 text-sm font-bold text-white">
                  SA
                </div>
                <div>
                  <div className="text-lg font-bold tracking-tight">{productName}</div>
                  <div className="text-xs uppercase tracking-[0.2em] text-ink-500">
                    Pricing and location intelligence
                  </div>
                </div>
              </Link>

              <nav className="hidden items-center gap-8 text-sm font-semibold text-ink-700 lg:flex">
                <a href="#product" className="hover:text-ink-900">Product</a>
                <a href="#workflow" className="hover:text-ink-900">Workflow</a>
                <a href="#faq" className="hover:text-ink-900">FAQ</a>
                <Link href="/dashboard" className="rounded-full bg-ink-900 px-5 py-3 text-white transition hover:bg-ink-800">
                  Enter platform
                </Link>
              </nav>
            </div>
          </header>

          <main className="pb-12 pt-10">
            <section className="relative overflow-hidden rounded-[2rem] bg-white px-8 py-12 shadow-[0_24px_70px_-38px_rgba(15,23,42,0.35)] sm:px-12 sm:py-16">
              <div className="absolute inset-x-0 top-0 h-[420px] bg-[radial-gradient(circle_at_top_left,_rgba(253,224,71,0.9),_transparent_28%),radial-gradient(circle_at_top_right,_rgba(196,181,253,0.75),_transparent_32%),radial-gradient(circle_at_center,_rgba(125,211,252,0.7),_transparent_38%)] opacity-85" />
              <div className="absolute inset-0 bg-[linear-gradient(180deg,rgba(255,255,255,0.15),rgba(255,255,255,0.92)_54%,rgba(255,255,255,1))]" />

              <div className="relative z-10 mx-auto max-w-4xl text-center">
                <span className="inline-flex rounded-full border border-ink-200 bg-white/80 px-4 py-2 text-sm font-semibold text-ink-700 shadow-sm">
                  Live pricing and location intelligence for modern teams
                </span>
                <h1 className="mx-auto mt-8 max-w-4xl text-5xl font-bold tracking-[-0.05em] text-[#120f12] sm:text-6xl lg:text-7xl">
                  Turn messy web signals into pricing insight and location intelligence.
                </h1>
                <p className="mx-auto mt-6 max-w-2xl text-lg leading-8 text-ink-700">
                  Signal Atlas helps teams capture live competitor pricing, monitor company location catalogs, and manage collection workflows from one elegant control center.
                </p>

                <div className="mt-10 flex flex-col items-center justify-center gap-4 sm:flex-row">
                  <Link
                    href="/dashboard"
                    className="rounded-full bg-ink-900 px-7 py-4 text-sm font-semibold text-white shadow-[0_18px_32px_-20px_rgba(17,24,39,0.8)] transition hover:bg-black"
                  >
                    Enter platform
                  </Link>
                  <a
                    href="#product"
                    className="rounded-full border border-ink-200 bg-white/90 px-7 py-4 text-sm font-semibold text-ink-700 transition hover:border-ink-300 hover:bg-white"
                  >
                    Explore the product
                  </a>
                </div>
              </div>

              <div className="relative z-10 mt-14 rounded-[2rem] border border-white/70 bg-white/85 p-5 shadow-[0_24px_60px_-36px_rgba(15,23,42,0.45)] backdrop-blur">
                <div className="grid gap-5 lg:grid-cols-[1.2fr_0.8fr]">
                  <div className="rounded-[1.6rem] border border-ink-100 bg-[linear-gradient(135deg,#e8ff76_0%,#b8efef_34%,#d6d6ff_68%,#f7d3ff_100%)] p-6">
                    <div className="grid gap-4 md:grid-cols-[1fr_0.95fr]">
                      <div className="rounded-[1.3rem] bg-white/80 p-5 shadow-sm backdrop-blur">
                        <div className="flex items-center justify-between">
                          <div>
                            <div className="text-xs font-semibold uppercase tracking-[0.18em] text-ink-500">
                              Run monitor
                            </div>
                            <div className="mt-3 text-2xl font-bold text-ink-900">42 active connectors</div>
                          </div>
                          <div className="rounded-full bg-emerald-100 px-3 py-1 text-xs font-semibold text-emerald-700">
                            98.2% healthy
                          </div>
                        </div>
                        <div className="mt-8 grid grid-cols-4 gap-3">
                          {[74, 118, 96, 142].map((height, index) => (
                            <div key={height} className="rounded-2xl bg-white/70 px-3 py-3">
                              <div
                                className={`w-full rounded-full ${
                                  index === 3 ? "bg-ink-900" : "bg-accent-100"
                                }`}
                                style={{ height }}
                              />
                              <div className="mt-3 text-center text-xs font-semibold text-ink-500">
                                {["Q1", "Q2", "Q3", "Q4"][index]}
                              </div>
                            </div>
                          ))}
                        </div>
                      </div>

                      <div className="space-y-4">
                        <div className="rounded-[1.3rem] bg-white/82 p-5 shadow-sm">
                          <div className="text-xs font-semibold uppercase tracking-[0.18em] text-ink-500">
                            Live account
                          </div>
                          <div className="mt-4 text-lg font-bold text-ink-900">London Drugs</div>
                          <div className="mt-2 text-sm text-ink-600">
                            274 active locations synced into the current catalog snapshot.
                          </div>
                        </div>
                        <div className="rounded-[1.3rem] bg-ink-900 p-5 text-white shadow-sm">
                          <div className="text-xs font-semibold uppercase tracking-[0.18em] text-white/60">
                            Data quality
                          </div>
                          <div className="mt-4 text-3xl font-bold">6 duplicates skipped</div>
                          <div className="mt-2 text-sm text-white/75">
                            Snapshot upserts keep the live company view clean while retaining audit-friendly collection history.
                          </div>
                        </div>
                      </div>
                    </div>
                  </div>

                  <div className="flex flex-col gap-4">
                    {featureCards.map((card) => (
                      <div
                        key={card.title}
                        className="rounded-[1.6rem] border border-ink-100 bg-white p-6 shadow-[0_18px_50px_-34px_rgba(15,23,42,0.35)]"
                      >
                        <div className="text-xs font-semibold uppercase tracking-[0.18em] text-accent-700">
                          {card.eyebrow}
                        </div>
                        <h3 className="mt-4 text-2xl font-bold tracking-tight text-ink-900">{card.title}</h3>
                        <p className="mt-3 text-sm leading-7 text-ink-700">{card.description}</p>
                      </div>
                    ))}
                  </div>
                </div>
              </div>
            </section>

            <section className="mt-10 grid gap-4 rounded-[2rem] bg-white px-8 py-8 shadow-[0_24px_60px_-38px_rgba(15,23,42,0.3)] md:grid-cols-5">
              {productCapsules.map((item) => (
                <div
                  key={item}
                  className="flex items-center justify-center rounded-2xl border border-ink-100 bg-ink-50/80 px-4 py-5 text-center text-sm font-semibold uppercase tracking-[0.16em] text-ink-500"
                >
                  {item}
                </div>
              ))}
            </section>

            <section id="product" className="mt-12 grid gap-6 lg:grid-cols-[0.9fr_1.1fr]">
              <div className="rounded-[2rem] bg-[#111111] px-8 py-10 text-white shadow-[0_28px_70px_-40px_rgba(0,0,0,0.7)]">
                <div className="text-xs font-semibold uppercase tracking-[0.22em] text-white/50">Why teams switch</div>
                <h2 className="mt-4 text-4xl font-bold tracking-[-0.04em]">
                  Built for real commercial intelligence, not demo scraping.
                </h2>
                <p className="mt-5 max-w-xl text-sm leading-7 text-white/75">
                  The platform separates orchestration, worker execution, and site-specific collection logic so teams can move fast without turning operations into a brittle folder of scripts.
                </p>
              </div>

              <div className="grid gap-6 md:grid-cols-2">
                {[
                  ["Worker-backed runs", "Database-backed runs give you retries, terminal states, stale recovery, and a visible execution trail."],
                  ["Canonical company catalogs", "Company detail pages show the current active snapshot while raw collection history remains available for QA."],
                  ["Python adapters for collectors", "Add website-specific collection logic where it belongs, then trigger it from the platform with a single sync action."],
                  ["Map and table review", "Teams can validate coordinates, addresses, and market coverage without leaving the product surface."]
                ].map(([title, body]) => (
                  <div
                    key={title}
                    className="rounded-[1.75rem] border border-ink-200 bg-white px-6 py-6 shadow-[0_18px_50px_-34px_rgba(15,23,42,0.35)]"
                  >
                    <h3 className="text-xl font-bold tracking-tight text-ink-900">{title}</h3>
                    <p className="mt-3 text-sm leading-7 text-ink-700">{body}</p>
                  </div>
                ))}
              </div>
            </section>

            <section id="workflow" className="mt-12 rounded-[2rem] bg-white px-8 py-10 shadow-[0_24px_60px_-38px_rgba(15,23,42,0.35)]">
              <div className="max-w-2xl">
                <div className="text-xs font-semibold uppercase tracking-[0.22em] text-accent-700">Workflow</div>
                <h2 className="mt-4 text-4xl font-bold tracking-[-0.04em] text-ink-900">
                  From market definition to decision-ready data in three clean steps.
                </h2>
              </div>

              <div className="mt-10 grid gap-6 lg:grid-cols-3">
                {processSteps.map((item) => (
                  <div
                    key={item.step}
                    className="rounded-[1.6rem] border border-ink-200 bg-ink-50/70 px-6 py-6"
                  >
                    <div className="text-sm font-bold text-accent-700">{item.step}</div>
                    <h3 className="mt-4 text-2xl font-bold tracking-tight text-ink-900">{item.title}</h3>
                    <p className="mt-3 text-sm leading-7 text-ink-700">{item.body}</p>
                  </div>
                ))}
              </div>
            </section>

            <section id="faq" className="mt-12 rounded-[2rem] bg-[linear-gradient(135deg,#121212_0%,#233f55_100%)] px-8 py-10 text-white shadow-[0_28px_70px_-40px_rgba(0,0,0,0.75)]">
              <div className="grid gap-8 lg:grid-cols-[1fr_0.9fr] lg:items-end">
                <div>
                  <div className="text-xs font-semibold uppercase tracking-[0.22em] text-white/55">Ready to launch</div>
                  <h2 className="mt-4 text-4xl font-bold tracking-[-0.04em]">
                    Launch a client-ready intelligence platform your team can use every day.
                  </h2>
                  <p className="mt-4 max-w-2xl text-sm leading-7 text-white/75">
                    Modern product design up front. Worker-backed reliability in the middle. Site-specific collection logic where it belongs. That's the stack.
                  </p>
                </div>

                <div className="flex flex-col gap-3 sm:flex-row lg:justify-end">
                  <Link
                    href="/dashboard"
                    className="rounded-full bg-white px-6 py-4 text-center text-sm font-semibold text-ink-900 transition hover:bg-ink-100"
                  >
                    Enter the platform
                  </Link>
                  <a
                    href="mailto:hello@signalatlas.com"
                    className="rounded-full border border-white/20 px-6 py-4 text-center text-sm font-semibold text-white transition hover:bg-white/10"
                  >
                    Book a walkthrough
                  </a>
                </div>
              </div>
            </section>
          </main>
        </div>
      </div>
    </>
  );
}
