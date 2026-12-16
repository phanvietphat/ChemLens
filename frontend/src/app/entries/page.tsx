 "use client";

import { useEffect, useState } from "react";
import { Search } from "lucide-react";
import { apiRequest } from "@/lib/api-client";
import { useApp } from "@/components/providers/AppProvider";
import type { KnowledgeEntryDto } from "@/types/chemlens";

export default function EntriesPage() {
  const { language, openEntry, user } = useApp();
  const [search, setSearch] = useState("");
  const [entries, setEntries] = useState<KnowledgeEntryDto[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    const timeout = window.setTimeout(() => {
      void apiRequest<KnowledgeEntryDto[]>(
        `/api/entries${search.trim() ? `?search=${encodeURIComponent(search.trim())}` : ""}`,
        { token: user?.accessToken },
      ).then((response) => {
        setEntries(response.data ?? []);
        setLoading(false);
      });
    }, 250);
    return () => window.clearTimeout(timeout);
  }, [search, user?.accessToken]);

  return (
    <section className="mx-auto max-w-7xl px-4 py-10 lg:px-6">
      <p className="text-sm font-bold uppercase tracking-[0.18em] text-sky-700">Thuật ngữ / Terminology</p>
      <h1 className="mt-2 text-3xl font-bold">Từ điển hóa học / Knowledge dictionary</h1>
      <label className="mt-5 flex max-w-xl items-center gap-2 rounded-xl border border-slate-200 bg-white px-3">
        <Search className="size-4 text-slate-400" />
        <input
          value={search}
          onChange={(event) => setSearch(event.target.value)}
          placeholder={language === "en" ? "Search element or term" : "Tìm nguyên tố hoặc thuật ngữ"}
          className="w-full py-3 outline-none"
        />
      </label>
      {loading ? <p className="mt-6 text-slate-500">Đang tải / Loading...</p> : (
        <div className="mt-6 grid gap-3 sm:grid-cols-2 lg:grid-cols-3">
          {entries.map((entry) => (
            <button key={entry.id} type="button" onClick={() => openEntry(entry.slug)} className="rounded-xl border border-slate-200 bg-white p-4 text-left hover:border-sky-300">
              <span className="text-xs font-bold uppercase text-sky-700">{entry.entryType.replaceAll("_", " ")}</span>
              <h2 className="mt-2 text-lg font-bold">{language === "en" ? entry.titleEn : language === "vi" ? entry.titleVi : `${entry.titleVi} / ${entry.titleEn}`}</h2>
              {entry.formula && <span className="mt-2 inline-block rounded bg-slate-100 px-2 py-1 font-mono text-sm">{entry.formula}</span>}
            </button>
          ))}
        </div>
      )}
      {!loading && entries.length === 0 && <p className="mt-6 text-slate-500">Không tìm thấy mục nào / No entries found.</p>}
    </section>
  );
}
