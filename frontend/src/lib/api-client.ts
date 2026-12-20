import type { ApiResponse } from "@/types/chemlens";

const apiBaseUrl =
  process.env.NEXT_PUBLIC_API_BASE_URL?.replace(/\/$/, "") ?? "";

type RequestOptions = Omit<RequestInit, "body" | "headers"> & {
  body?: unknown;
  headers?: Record<string, string>;
  token?: string;
};

export async function apiRequest<T>(
  path: string,
  options: RequestOptions = {},
): Promise<ApiResponse<T>> {
  const { body, headers = {}, token, ...requestOptions } = options;
  const requestHeaders: Record<string, string> = {
    Accept: "application/json",
    ...headers,
  };

  if (body !== undefined) {
    if (!(body instanceof FormData)) {
      requestHeaders["Content-Type"] = "application/json";
    }
  }
  if (token) {
    requestHeaders.Authorization = `Bearer ${token}`;
  }

  if (!apiBaseUrl) {
    return {
      success: false,
      data: null,
      message: "API base URL is not configured.",
    };
  }

  try {
    const response = await fetch(`${apiBaseUrl}${path}`, {
      ...requestOptions,
      headers: requestHeaders,
      body: body !== undefined
        ? body instanceof FormData ? body : JSON.stringify(body)
        : undefined,
    });

    const payload = (await response.json()) as ApiResponse<T>;
    if (!response.ok) {
      if (typeof window !== "undefined" && (response.status === 401 || response.status === 403)) {
        window.dispatchEvent(new CustomEvent(
          response.status === 401 ? "chemlens:unauthorized" : "chemlens:forbidden",
          { detail: { status: response.status, path } },
        ));
      }
      if (typeof window !== "undefined" && response.status === 404) {
        window.dispatchEvent(new CustomEvent("chemlens:not-found", {
          detail: { status: response.status, path },
        }));
      }
      return {
        ...payload,
        success: false,
        message: payload.message ?? `Request failed (${response.status}).`,
      };
    }
    return payload;
  } catch {
    return {
      success: false,
      data: null,
      message: "Unable to reach the ChemLens API.",
    };
  }
}

export function getApiBaseUrl(): string {
  return apiBaseUrl;
}
