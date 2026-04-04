import type { ButtonHTMLAttributes, PropsWithChildren } from "react";

type IconButtonVariant = "ghost" | "secondary" | "danger";

const variantClasses: Record<IconButtonVariant, string> = {
  ghost: "border border-ink-200 bg-white text-ink-600 hover:border-ink-300 hover:bg-ink-50 hover:text-ink-900",
  secondary: "border border-accent-200 bg-accent-50 text-accent-700 hover:border-accent-300 hover:bg-accent-100",
  danger: "border border-red-200 bg-red-50 text-danger hover:border-red-300 hover:bg-red-100"
};

export interface IconButtonProps
  extends PropsWithChildren,
    ButtonHTMLAttributes<HTMLButtonElement> {
  icon: React.ReactNode;
  variant?: IconButtonVariant;
  label: string;
}

export function IconButton({
  children,
  className = "",
  icon,
  label,
  variant = "ghost",
  ...props
}: IconButtonProps) {
  const hasChildren = children != null;

  return (
    <button
      aria-label={label}
      title={label}
      className={`inline-flex items-center justify-center gap-1.5 rounded-full font-semibold transition ${
        hasChildren ? "px-3 py-1.5 text-[11px]" : "h-8 w-8 p-0"
      } ${variantClasses[variant]} ${className}`.trim()}
      {...props}
    >
      <span className="flex h-4 w-4 items-center justify-center">{icon}</span>
      {children ? <span>{children}</span> : null}
    </button>
  );
}
