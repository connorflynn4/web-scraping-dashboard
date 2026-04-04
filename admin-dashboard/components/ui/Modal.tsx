import type { PropsWithChildren } from "react";

export interface ModalProps extends PropsWithChildren {
  isOpen: boolean;
  title: string;
  description?: string;
  onClose: () => void;
}

export function Modal({ isOpen, title, description, onClose, children }: ModalProps) {
  if (!isOpen) {
    return null;
  }

  return (
    <div className="fixed inset-0 z-50 flex items-start justify-center overflow-y-auto bg-ink-900/55 px-4 py-12 backdrop-blur-sm">
      <div className="panel w-full max-w-3xl overflow-hidden">
        <div className="flex items-start justify-between border-b border-ink-100 px-6 py-5">
          <div>
            <h3 className="text-xl font-bold text-ink-900">{title}</h3>
            {description ? <p className="mt-2 text-sm text-ink-700">{description}</p> : null}
          </div>
          <button
            type="button"
            className="rounded-lg px-2 py-1 text-lg text-ink-500 transition hover:bg-ink-50 hover:text-ink-900"
            onClick={onClose}
            aria-label="Close"
          >
            ×
          </button>
        </div>

        <div className="px-6 py-6">{children}</div>
      </div>
    </div>
  );
}
