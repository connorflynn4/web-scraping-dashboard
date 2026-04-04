import Head from "next/head";
import Link from "next/link";
import { useRouter } from "next/router";
import type { PropsWithChildren, ReactNode } from "react";

const productName = "Signal Atlas";
const productTagline = "Competitive location intelligence";

const navigationItems = [
  { href: "/dashboard", label: "Overview" },
  { href: "/pricing-analyses", label: "Pricing Intelligence" },
  { href: "/prompt-library", label: "Research Prompts" },
  { href: "/companies", label: "Companies" },
  { href: "/sources", label: "Connectors" },
  { href: "/jobs", label: "Runs" },
  { href: "/results", label: "Locations" }
];

function isActivePath(currentPath: string, href: string): boolean {
  return currentPath === href || currentPath.startsWith(`${href}/`);
}

export interface AppShellProps extends PropsWithChildren {
  title: string;
  description?: string;
  actionSlot?: ReactNode;
}

export function AppShell({ title, description, actionSlot, children }: AppShellProps) {
  const router = useRouter();

  return (
    <>
      <Head>
        <title>{`${title} | ${productName}`}</title>
      </Head>

      <div className="min-h-screen bg-dashboard-glow">
        <div className="mx-auto flex min-h-screen max-w-7xl gap-6 px-4 py-6 sm:px-6 lg:px-8">
          <aside className="panel hidden w-72 shrink-0 flex-col overflow-hidden lg:flex">
            <div className="border-b border-ink-100 px-6 py-6">
              <p className="text-xs font-semibold uppercase tracking-[0.3em] text-accent-700">
                {productTagline}
              </p>
              <h1 className="mt-3 text-2xl font-bold text-ink-900">{productName}</h1>
              <p className="mt-2 text-sm leading-6 text-ink-700">
                Track competitor pricing, company locations, and live data collection from one client-ready control center.
              </p>
            </div>

            <nav className="flex-1 space-y-2 px-4 py-5">
              {navigationItems.map((item) => {
                const active = isActivePath(router.pathname, item.href);
                return (
                  <Link
                    key={item.href}
                    href={item.href}
                    className={`flex items-center justify-between rounded-xl px-4 py-3 text-sm font-semibold transition ${
                      active
                        ? "bg-ink-900 text-white shadow-panel"
                        : "text-ink-700 hover:bg-ink-50 hover:text-ink-900"
                    }`}
                  >
                    <span>{item.label}</span>
                    <span
                      className={`h-2.5 w-2.5 rounded-full ${
                        active ? "bg-accent-100" : "bg-ink-200"
                      }`}
                    />
                  </Link>
                );
              })}
            </nav>
          </aside>

          <div className="flex min-w-0 flex-1 flex-col gap-6">
            <nav className="panel flex items-center gap-2 overflow-x-auto px-3 py-3 lg:hidden">
              {navigationItems.map((item) => {
                const active = isActivePath(router.pathname, item.href);
                return (
                  <Link
                    key={item.href}
                    href={item.href}
                    className={`whitespace-nowrap rounded-lg px-3 py-2 text-sm font-semibold transition ${
                      active ? "bg-ink-900 text-white" : "text-ink-700 hover:bg-ink-50"
                    }`}
                  >
                    {item.label}
                  </Link>
                );
              })}
            </nav>

            <header className="panel flex flex-col gap-4 px-5 py-5 sm:px-6 lg:flex-row lg:items-center lg:justify-between">
              <div>
                <p className="text-sm font-semibold uppercase tracking-[0.2em] text-accent-700">
                  {productName}
                </p>
                <h2 className="mt-2 text-3xl font-bold text-ink-900">{title}</h2>
                {description ? (
                  <p className="mt-2 max-w-3xl text-sm leading-6 text-ink-700">{description}</p>
                ) : null}
              </div>

              {actionSlot ? <div className="shrink-0">{actionSlot}</div> : null}
            </header>

            <main className="space-y-6">{children}</main>
          </div>
        </div>
      </div>
    </>
  );
}
