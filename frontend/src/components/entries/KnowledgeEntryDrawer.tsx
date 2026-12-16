"use client";

import { useEffect, useState } from "react";
import { X } from "lucide-react";
import { useApp } from "@/components/providers/AppProvider";
import { apiRequest } from "@/lib/api-client";
import type { KnowledgeEntryDto } from "@/types/chemlens";

export function KnowledgeEntryDrawer() {
  const { entrySlug, closeEntry, language, user } = useApp();
  const [entry, setEntry] = useState<KnowledgeEntryDto | null>(null);
  const [loading, setLoading] = useState(false);

  useEffect(() => {
    if (!entrySlug) {
      queueMicrotask(() => setEntry(null));
      return;
    }
    queueMicrotask(() => setLoading(true));
    void apiRequest<KnowledgeEntryDto>(`/api/entries/${encodeURIComponent(entrySlug)}`, {
      token: user?.accessToken,
    }).then((response) => {
      setEntry(response.success ? response.data ?? null : null);
      setLoading(false);
    });
  }, [entrySlug, user?.accessToken]);

  if (!entrySlug) return null;

  return (
    <div className="fixed inset-0 z-50 flex justify-end bg-slate-950/35" role="dialog" aria-modal="true">
      <button type="button" aria-label="Close knowledge drawer" className="absolute inset-0" onClick={closeEntry} />
      <aside className="relative h-full w-full max-w-md overflow-y-auto bg-white p-6 shadow-2xl">
        <button type="button" onClick={closeEntry} className="absolute right-4 top-4 grid size-9 place-items-center rounded-full border border-slate-200">
          <X className="size-4" />
        </button>
        {loading && <p className="mt-12 text-slate-500">Đang tải / Loading...</p>}
        {!loading && !entry && <p className="mt-12 text-slate-500">Không tìm thấy mục kiến thức / Entry not found.</p>}
        {entry && (
          <div className="mt-8">
            <p className="text-xs font-bold uppercase tracking-[0.18em] text-sky-700">{entry.entryType.replaceAll("_", " ")}</p>
            <h2 className="mt-2 text-3xl font-bold">
              {language === "en" ? entry.titleEn : language === "vi" ? entry.titleVi : `${entry.titleVi} / ${entry.titleEn}`}
            </h2>
            {entry.formula && (
              <button type="button" className="mt-3 rounded-lg bg-slate-950 px-3 py-2 font-mono text-lg text-white" onClick={() => navigator.clipboard?.writeText(entry.formula ?? "")}>
                {entry.formula}
              </button>
            )}
            {(entry.summaryVi || entry.summaryEn) && (
              <div className="mt-5 rounded-xl bg-sky-50 p-4 text-sm leading-6 text-slate-700">
                {language !== "en" && entry.summaryVi && <p>{entry.summaryVi}</p>}
                {language !== "vi" && entry.summaryEn && <p className={language === "bilingual" ? "mt-2 text-slate-500" : ""}>{entry.summaryEn}</p>}
              </div>
            )}
            {entry.extraData && (
              <dl className="mt-5 grid grid-cols-2 gap-2">
                {Object.entries(entry.extraData).map(([key, value]) => value !== null && value !== undefined && (
                  <div key={key} className="rounded-lg border border-slate-200 p-3">
                    <dt className="text-[11px] font-bold uppercase text-slate-400">{key.replace(/([A-Z])/g, " $1")}</dt>
                    <dd className="mt-1 text-sm font-semibold text-slate-700">{String(value)}</dd>
                  </div>
                ))}
              </dl>
            )}
          </div>
        )}
      </aside>
    </div>
  );
}
