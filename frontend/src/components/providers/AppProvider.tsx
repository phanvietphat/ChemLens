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
import type {
  AuthUser,
  LanguageCode,
  RoleCode,
  SessionDto,
} from "@/types/chemlens";
import {
  loadStoredAuth,
  loadStoredSession,
  saveStoredAuth,
  startGuestSession,
} from "@/lib/auth";

interface AppContextValue {
  language: LanguageCode;
  setLanguage: (language: LanguageCode) => void;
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
  const [language, setLanguageState] = useState<LanguageCode>("bilingual");
  const [user, setUserState] = useState<AuthUser | null>(null);
  const [session, setSession] = useState<SessionDto | null>(null);
  const [entrySlug, setEntrySlug] = useState<string | null>(null);

  useEffect(() => {
    queueMicrotask(() => {
      setLanguageState(
        (window.localStorage.getItem("chemlens_language") as LanguageCode) ??
          "bilingual",
      );
      setUserState(loadStoredAuth());
      setSession(loadStoredSession());
    });
    void startGuestSession().then((guestSession) => {
      if (guestSession) setSession(guestSession);
    });
  }, []);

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
    setSession(loadStoredSession());
  }, []);

  const openEntry = useCallback((slug: string) => setEntrySlug(slug), []);
  const closeEntry = useCallback(() => setEntrySlug(null), []);

  const value = useMemo<AppContextValue>(
    () => ({
      language,
      setLanguage,
      user,
      session,
      role: user?.role ?? "Guest",
      setUser,
      logout,
      entrySlug,
      openEntry,
      closeEntry,
    }),
    [language, setLanguage, user, session, setUser, logout, entrySlug, openEntry, closeEntry],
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
