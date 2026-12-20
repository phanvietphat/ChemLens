"use client";

import {
  createContext,
  useCallback,
  useContext,
  useEffect,
  useMemo,
  useState,
  type ReactNode,
} from "react";
import { useRouter } from "next/navigation";
import type {
  AuthUser,
  AuthProfile,
  LanguageCode,
  RoleCode,
  SessionDto,
} from "@/types/chemlens";
import {
  loadStoredAuth,
  loadStoredSession,
  saveStoredAuth,
  startGuestSession,
  syncAuthContextCookie,
} from "@/lib/auth";
import { apiRequest } from "@/lib/api-client";

interface AppContextValue {
  language: LanguageCode;
  setLanguage: (language: LanguageCode) => void;
  authReady: boolean;
  user: AuthUser | null;
  session: SessionDto | null;
  role: RoleCode;
  setUser: (user: AuthUser | null) => void;
  logout: () => void;
  entrySlug: string | null;
  openEntry: (slug: string) => void;
  closeEntry: () => void;
}

const AppContext = createContext<AppContextValue | null>(null);

export function AppProvider({ children }: { children: ReactNode }) {
  const router = useRouter();
  const [language, setLanguageState] = useState<LanguageCode>("bilingual");
  const [user, setUserState] = useState<AuthUser | null>(null);
  const [session, setSession] = useState<SessionDto | null>(null);
  const [entrySlug, setEntrySlug] = useState<string | null>(null);
  const [authReady, setAuthReady] = useState(false);
  const accessToken = user?.accessToken;

  useEffect(() => {
    queueMicrotask(() => {
      setLanguageState(
        (window.localStorage.getItem("chemlens_language") as LanguageCode) ??
          "bilingual",
      );
      const storedUser = loadStoredAuth();
      setUserState(storedUser);
      syncAuthContextCookie(storedUser);
      setSession(loadStoredSession());
      setAuthReady(true);
    });
    void startGuestSession().then((guestSession) => {
      if (guestSession) setSession(guestSession);
    });
  }, []);

  useEffect(() => {
    if (!authReady || !accessToken) return;
    let cancelled = false;
    void apiRequest<AuthProfile>("/api/auth/me", { token: accessToken }).then((response) => {
      if (cancelled || !response.success || !response.data) return;
      setUserState((current) => {
        if (!current) return current;
        const synced = {
          ...current,
          role: response.data!.role,
          permissions: response.data!.permissions,
        };
        saveStoredAuth(synced);
        return synced;
      });
    });
    return () => { cancelled = true; };
  }, [authReady, accessToken]);

  useEffect(() => {
    const unauthorized = () => {
      setUserState(null);
      saveStoredAuth(null);
      if (!window.location.pathname.startsWith("/login") && !window.location.pathname.startsWith("/auth")) {
        router.push(`/login?next=${encodeURIComponent(window.location.pathname + window.location.search)}`);
      }
    };
    const forbidden = () => {
      if (!accessToken) return;
      void apiRequest<AuthProfile>("/api/auth/me", { token: accessToken }).then((response) => {
        if (!response.success || !response.data) return;
        setUserState((current) => {
          if (!current) return current;
          const synced = {
            ...current,
            role: response.data!.role,
            permissions: response.data!.permissions,
          };
          saveStoredAuth(synced);
          return synced;
        });
      });
    };
    window.addEventListener("chemlens:unauthorized", unauthorized);
    window.addEventListener("chemlens:forbidden", forbidden);
    return () => {
      window.removeEventListener("chemlens:unauthorized", unauthorized);
      window.removeEventListener("chemlens:forbidden", forbidden);
    };
  }, [accessToken, router]);

  const setLanguage = useCallback((nextLanguage: LanguageCode) => {
    setLanguageState(nextLanguage);
    window.localStorage.setItem("chemlens_language", nextLanguage);
  }, []);

  const setUser = useCallback((nextUser: AuthUser | null) => {
    setUserState(nextUser);
    saveStoredAuth(nextUser);
  }, []);

  const logout = useCallback(() => {
    setUserState(null);
    saveStoredAuth(null);
    syncAuthContextCookie(null);
    setSession(loadStoredSession());
  }, []);

  const openEntry = useCallback((slug: string) => setEntrySlug(slug), []);
  const closeEntry = useCallback(() => setEntrySlug(null), []);

  const value = useMemo<AppContextValue>(
    () => ({
      language,
      setLanguage,
      authReady,
      user,
      session,
      role: user?.role ?? "Guest",
      setUser,
      logout,
      entrySlug,
      openEntry,
      closeEntry,
    }),
    [language, setLanguage, authReady, user, session, setUser, logout, entrySlug, openEntry, closeEntry],
  );

  return <AppContext.Provider value={value}>{children}</AppContext.Provider>;
}

export function useApp(): AppContextValue {
  const context = useContext(AppContext);
  if (!context) {
    throw new Error("useApp must be used within AppProvider");
  }
  return context;
}
