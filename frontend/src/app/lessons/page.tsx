"use client";

import Link from "next/link";
import { useEffect, useState } from "react";
import { apiRequest } from "@/lib/api-client";
import { useApp } from "@/components/providers/AppProvider";
import type { TopicDto } from "@/types/chemlens";

export default function LessonsPage() {
  const { language, user } = useApp();
  const [topics, setTopics] = useState<TopicDto[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    void apiRequest<TopicDto[]>(
      `/api/topics?grade=${process.env.NEXT_PUBLIC_DEFAULT_GRADE ?? "11"}`,
      { token: user?.accessToken },
    ).then((response) => {
      setTopics(response.data ?? []);
      setLoading(false);
    });
  }, [user?.accessToken]);

  return (
    <section className="mx-auto max-w-7xl px-4 py-10 lg:px-6">
      <p className="text-sm font-bold uppercase tracking-[0.18em] text-emerald-700">Hóa học / Chemistry</p>
      <h1 className="mt-2 text-3xl font-bold">{language === "en" ? "Lessons" : language === "vi" ? "Bài học" : "Bài học / Lessons"}</h1>
      {loading ? (
        <p className="mt-6 text-slate-500">Đang tải / Loading...</p>
      ) : (
        <div className="mt-6 grid gap-4 md:grid-cols-2 lg:grid-cols-3">
          {topics.map((topic) => (
            <Link key={topic.id} href={`/lessons/topic/${topic.id}`} className="rounded-2xl border border-slate-200 bg-white p-5 shadow-sm transition hover:-translate-y-0.5 hover:shadow-md">
              <p className="text-xs font-bold text-emerald-700">Lớp / Grade {topic.grade}</p>
              <h2 className="mt-2 text-xl font-bold">{language === "en" ? topic.titleEn : language === "vi" ? topic.titleVi : `${topic.titleVi} / ${topic.titleEn}`}</h2>
              {(topic.summaryVi || topic.summaryEn) && (
                <p className="mt-3 text-sm leading-6 text-slate-600">
                  {language === "en" ? topic.summaryEn : language === "vi" ? topic.summaryVi : `${topic.summaryVi ?? ""}${topic.summaryVi && topic.summaryEn ? " / " : ""}${topic.summaryEn ?? ""}`}
                </p>
              )}
            </Link>
          ))}
        </div>
      )}
      {!loading && topics.length === 0 && <p className="mt-6 text-slate-500">Chưa có chủ đề / No topics available.</p>}
    </section>
  );
}
