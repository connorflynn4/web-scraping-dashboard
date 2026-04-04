import axios from "axios";

export const api = axios.create({
  baseURL: "/backend-api",
  timeout: 15000,
  headers: {
    "Content-Type": "application/json"
  }
});

export function getApiErrorMessage(error: unknown, fallback: string): string {
  if (axios.isAxiosError(error)) {
    const detail = error.response?.data;

    if (typeof detail === "string" && detail.trim()) {
      return detail;
    }

    if (detail && typeof detail === "object") {
      const detailMessage =
        "detail" in detail && typeof detail.detail === "string" ? detail.detail : null;
      const titleMessage =
        "title" in detail && typeof detail.title === "string" ? detail.title : null;

      if (detailMessage) {
        return detailMessage;
      }

      if (titleMessage) {
        return titleMessage;
      }

      if ("errors" in detail && typeof detail.errors === "object" && detail.errors) {
        const firstErrorGroup = Object.values(detail.errors as Record<string, string[]>)[0];
        if (Array.isArray(firstErrorGroup) && firstErrorGroup.length > 0) {
          return firstErrorGroup[0];
        }
      }
    }

    if (error.message) {
      return error.message;
    }
  }

  if (error instanceof Error && error.message) {
    return error.message;
  }

  return fallback;
}
