import type { AuthUser, RoleCode, SessionDto } from "@/types/chemlens";
import { apiRequest } from "@/lib/api-client";

export const AUTH_STORAGE_KEY = "chemlens_auth";
export const SESSION_STORAGE_KEY = "chemlens_session";
export const AUTH_CONTEXT_COOKIE = "chemlens_auth_context";

export function syncAuthContextCookie(user: AuthUser | null): void {
  if (typeof document === "undefined") return;
  if (!user) {
    document.cookie = `${AUTH_CONTEXT_COOKIE}=; Path=/; Max-Age=0; SameSite=Lax`;
    return;
  }
  const bytes = new TextEncoder().encode(JSON.stringify({
    role: user.role,
    permissions: user.permissions,
  }));
  let binary = "";
  bytes.forEach((byte) => { binary += String.fromCharCode(byte); });
  document.cookie =
    `${AUTH_CONTEXT_COOKIE}=${btoa(binary)}; Path=/; Max-Age=86400; SameSite=Lax`;
}

export function hasPermission(
  user: AuthUser | null,
  permission: string,
): boolean {
  return Boolean(user?.permissions.includes(permission));
}

export function canAccessRole(
  role: RoleCode,
  allowedRoles: readonly RoleCode[],
): boolean {
  return allowedRoles.includes(role);
}

export function loadStoredAuth(): AuthUser | null {
  if (typeof window === "undefined") return null;
  try {
    return JSON.parse(window.localStorage.getItem(AUTH_STORAGE_KEY) ?? "null") as AuthUser | null;
  } catch {
    return null;
  }
}

export function saveStoredAuth(user: AuthUser | null): void {
  if (typeof window === "undefined") return;
  if (user) {
    window.localStorage.setItem(AUTH_STORAGE_KEY, JSON.stringify(user));
    syncAuthContextCookie(user);
  } else {
    window.localStorage.removeItem(AUTH_STORAGE_KEY);
    syncAuthContextCookie(null);
  }
}

export function loadStoredSession(): SessionDto | null {
  if (typeof window === "undefined") return null;
  try {
    return JSON.parse(window.localStorage.getItem(SESSION_STORAGE_KEY) ?? "null") as SessionDto | null;
  } catch {
    return null;
  }
}

export function saveStoredSession(session: SessionDto | null): void {
  if (typeof window === "undefined") return;
  if (session) {
    window.localStorage.setItem(SESSION_STORAGE_KEY, JSON.stringify(session));
  } else {
    window.localStorage.removeItem(SESSION_STORAGE_KEY);
  }
}

export async function startGuestSession(
  grade = Number(process.env.NEXT_PUBLIC_DEFAULT_GRADE ?? "11"),
) {
  const existing = loadStoredSession();
  if (existing?.isGuest) return existing;

  const response = await apiRequest<SessionDto>("/api/sessions", {
    method: "POST",
    body: { grade },
  });
  if (response.success && response.data) {
    saveStoredSession(response.data);
    return response.data;
  }
  return null;
}
