export interface NoticeProps {
  kind: "success" | "error";
  message: string;
}

const styles = {
  success: "border-emerald-200 bg-emerald-50 text-emerald-800",
  error: "border-rose-200 bg-rose-50 text-rose-800"
};

export function Notice({ kind, message }: NoticeProps) {
  return (
    <div className={`rounded-xl border px-4 py-3 text-sm font-medium ${styles[kind]}`}>{message}</div>
  );
}
