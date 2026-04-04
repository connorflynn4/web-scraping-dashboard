import Head from "next/head";
import Image from "next/image";
import Link from "next/link";
import { useRouter } from "next/router";
import { useMemo } from "react";
import type { PropsWithChildren, ReactNode } from "react";

const productName = "Tyros";

function OverviewIcon() {
  return (
    <svg viewBox="0 0 20 20" fill="none" className="h-4 w-4">
      <path d="M4.5 10.5 10 5l5.5 5.5" stroke="currentColor" strokeWidth="1.7" strokeLinecap="round" strokeLinejoin="round" />
      <path d="M6.5 9.5v5h7v-5" stroke="currentColor" strokeWidth="1.7" strokeLinecap="round" strokeLinejoin="round" />
    </svg>
  );
}

function PricingIcon() {
  return (
    <svg viewBox="0 0 20 20" fill="none" className="h-4 w-4">
      <path d="M5 13.5V8.5M10 13.5V5.5M15 13.5v-3" stroke="currentColor" strokeWidth="1.7" strokeLinecap="round" />
      <path d="M4 14.5h12" stroke="currentColor" strokeWidth="1.7" strokeLinecap="round" />
    </svg>
  );
}

function CompanyIcon() {
  return (
    <svg viewBox="0 0 20 20" fill="none" className="h-4 w-4">
      <path d="M4.5 15.5v-8l5.5-3 5.5 3v8" stroke="currentColor" strokeWidth="1.7" strokeLinejoin="round" />
      <path d="M8 15.5v-3h4v3" stroke="currentColor" strokeWidth="1.7" strokeLinecap="round" />
    </svg>
  );
}

function LocationIcon() {
  return (
    <svg viewBox="0 0 20 20" fill="none" className="h-4 w-4">
      <path d="M10 16s4-4.6 4-8a4 4 0 1 0-8 0c0 3.4 4 8 4 8Z" stroke="currentColor" strokeWidth="1.7" strokeLinejoin="round" />
      <circle cx="10" cy="8" r="1.4" fill="currentColor" />
    </svg>
  );
}

function ConnectorIcon() {
  return (
    <svg viewBox="0 0 20 20" fill="none" className="h-4 w-4">
      <path d="M6.2 8.2a2.5 2.5 0 0 1 0-3.5l1.5-1.5a2.5 2.5 0 0 1 3.5 3.5l-.9.9" stroke="currentColor" strokeWidth="1.7" strokeLinecap="round" />
      <path d="M13.8 11.8a2.5 2.5 0 0 1 0 3.5l-1.5 1.5a2.5 2.5 0 1 1-3.5-3.5l.9-.9" stroke="currentColor" strokeWidth="1.7" strokeLinecap="round" />
      <path d="m7.8 12.2 4.4-4.4" stroke="currentColor" strokeWidth="1.7" strokeLinecap="round" />
    </svg>
  );
}

function RunIcon() {
  return (
    <svg viewBox="0 0 20 20" fill="none" className="h-4 w-4">
      <path d="M5 4.5v11l9-5.5-9-5.5Z" stroke="currentColor" strokeWidth="1.7" strokeLinejoin="round" />
    </svg>
  );
}

function SettingsIcon() {
  return (
    <svg viewBox="0 0 20 20" fill="none" className="h-4 w-4">
      <path d="M10 6.8a3.2 3.2 0 1 0 0 6.4 3.2 3.2 0 0 0 0-6.4Z" stroke="currentColor" strokeWidth="1.7" />
      <path d="M16 11.1v-2.2l-1.6-.4a4.9 4.9 0 0 0-.4-.9l.9-1.4-1.6-1.6-1.4.9-.9-.4L10 3.5 8.9 3l-.4 1.6a4.9 4.9 0 0 0-.9.4L6.2 4 4.6 5.6l.9 1.4-.4.9L3.5 8.9v2.2l1.6.4.4.9-.9 1.4L6.2 16l1.4-.9.9.4.4 1.6h2.2l.4-1.6.9-.4 1.4.9 1.6-1.6-.9-1.4.4-.9 1.6-.4Z" stroke="currentColor" strokeWidth="1.4" strokeLinejoin="round" />
    </svg>
  );
}

function HelpIcon() {
  return (
    <svg viewBox="0 0 20 20" fill="none" className="h-4 w-4">
      <circle cx="10" cy="10" r="7" stroke="currentColor" strokeWidth="1.7" />
      <path d="M8.8 7.6a1.6 1.6 0 1 1 2.4 1.4c-.8.4-1.2.9-1.2 1.7" stroke="currentColor" strokeWidth="1.7" strokeLinecap="round" />
      <circle cx="10" cy="13.6" r=".8" fill="currentColor" />
    </svg>
  );
}

type NavigationItem = {
  href: string;
  label: string;
  icon: ReactNode;
};

const generalItems: NavigationItem[] = [
  { href: "/dashboard", label: "Overview", icon: <OverviewIcon /> },
  { href: "/pricing-analyses", label: "Pricing Intelligence", icon: <PricingIcon /> },
  { href: "/companies", label: "Companies", icon: <CompanyIcon /> },
  { href: "/results", label: "Locations", icon: <LocationIcon /> }
];

const operationsItems: NavigationItem[] = [
  { href: "/sources", label: "Connectors", icon: <ConnectorIcon /> },
  { href: "/jobs", label: "Runs", icon: <RunIcon /> }
];

const utilityItems: NavigationItem[] = [
  { href: "/settings", label: "Settings", icon: <SettingsIcon /> },
  { href: "/help", label: "Help", icon: <HelpIcon /> }
];

function isActivePath(currentPath: string, href: string): boolean {
  return currentPath === href || currentPath.startsWith(`${href}/`);
}

export interface AppShellProps extends PropsWithChildren {
  title: string;
  description?: string;
  actionSlot?: ReactNode;
}

function SidebarLink({ item, currentPath }: { item: NavigationItem; currentPath: string }) {
  const active = isActivePath(currentPath, item.href);

  return (
    <Link
      href={item.href}
      className={`flex items-center gap-3 rounded-xl px-3 py-2.5 text-[14px] font-medium transition ${
        active
          ? "border border-ink-100 bg-white text-accent-800 shadow-sm"
          : "text-ink-800 hover:bg-white/80 hover:text-ink-900"
      }`}
    >
      <span
        className={`inline-flex h-6 w-6 items-center justify-center rounded-full ${
          active ? "bg-accent-50 text-accent-700" : "text-ink-700"
        }`}
      >
        {item.icon}
      </span>
      <span className="flex-1">{item.label}</span>
    </Link>
  );
}

export function AppShell({ title, description, actionSlot, children }: AppShellProps) {
  const router = useRouter();
  const mobileItems = useMemo(
    () => [...generalItems, ...operationsItems, ...utilityItems],
    []
  );

  return (
    <>
      <Head>
        <title>{`${title} | ${productName}`}</title>
        <link rel="icon" href="/logo.png" />
      </Head>

      <div className="h-screen overflow-hidden bg-dashboard-glow">
        <div className="mx-auto flex h-full max-w-7xl gap-6 px-4 py-6 sm:px-6 lg:px-8">
          <aside className="hidden w-72 shrink-0 lg:block">
            <div className="flex h-full flex-col rounded-[30px] border border-white/90 bg-white p-5 shadow-panel">
              <div className="border-b border-ink-100/90 pb-4">
                <Link href="/dashboard" className="flex items-start justify-start">
                  <Image
                    src="/logo2.png"
                    alt="Tyros"
                    width={420}
                    height={126}
                    className="h-auto w-48 max-w-full object-left"
                    priority
                  />
                </Link>
              </div>

              <div className="min-h-0 flex-1 overflow-y-auto pt-4">
                <div className="space-y-6">
                  <section>
                    <div className="px-3 pb-2 text-[11px] font-medium uppercase tracking-[0.18em] text-ink-400">
                      General
                    </div>
                    <div className="space-y-1">
                      {generalItems.map((item) => (
                        <SidebarLink key={item.href} item={item} currentPath={router.pathname} />
                      ))}
                    </div>
                  </section>

                  <section>
                    <div className="px-3 pb-2 text-[11px] font-medium uppercase tracking-[0.18em] text-ink-400">
                      Operations
                    </div>
                    <div className="space-y-1">
                      {operationsItems.map((item) => (
                        <SidebarLink key={item.href} item={item} currentPath={router.pathname} />
                      ))}
                    </div>
                  </section>
                </div>
              </div>

              <div className="mt-auto border-t border-ink-100/90 pt-4">
                <div className="space-y-1">
                  {utilityItems.map((item) => (
                    <SidebarLink key={item.href} item={item} currentPath={router.pathname} />
                  ))}
                </div>
                <div className="pt-5 text-center text-sm text-ink-400">
                  © 2026 Tyros Inc.
                </div>
              </div>
            </div>
          </aside>

          <div className="flex min-w-0 flex-1 flex-col overflow-hidden">
            <div className="min-h-0 flex-1 overflow-y-auto pr-1">
              <div className="flex flex-col gap-6">
                <nav className="panel flex items-center gap-2 overflow-x-auto px-3 py-3 lg:hidden">
                  {mobileItems.map((item) => {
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
                      Tyros
                    </p>
                    <h2 className="mt-2 text-3xl font-bold text-ink-900">{title}</h2>
                    {description ? (
                      <p className="mt-2 max-w-3xl text-sm leading-6 text-ink-700">{description}</p>
                    ) : null}
                  </div>

                  {actionSlot ? <div className="shrink-0">{actionSlot}</div> : null}
                </header>

                <main className="space-y-6 pb-6">{children}</main>
              </div>
            </div>
          </div>
        </div>
      </div>
    </>
  );
}
