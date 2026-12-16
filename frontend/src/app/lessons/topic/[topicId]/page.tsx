"use client";

import Link from "next/link";
import { useEffect, useState } from "react";
import { useParams } from "next/navigation";
import { apiRequest } from "@/lib/api-client";
import { useApp } from "@/components/providers/AppProvider";
import type { LessonDto } from "@/types/chemlens";

export default function TopicLessonsPage() {
  const params = useParams<{ topicId: string }>();
  const { language, user } = useApp();
  const [lessons, setLessons] = useState<LessonDto[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    void apiRequest<LessonDto[]>(`/api/topics/${params.topicId}/lessons`, { token: user?.accessToken }).then((response) => {
      setLessons(response.data ?? []);
      setLoading(false);
    });
  }, [params.topicId, user?.accessToken]);

  return (
    <section className="mx-auto max-w-5xl px-4 py-10 lg:px-6">
      <Link href="/lessons" className="text-sm font-semibold text-slate-500">← {language === "en" ? "Topics" : "Chủ đề"}</Link>
      <h1 className="mt-3 text-3xl font-bold">{language === "en" ? "Lessons" : language === "vi" ? "Bài học" : "Bài học / Lessons"}</h1>
      {loading ? <p className="mt-6 text-slate-500">Đang tải / Loading...</p> : (
        <div className="mt-6 space-y-3">
          {lessons.map((lesson) => (
            <Link key={lesson.id} href={`/lessons/${lesson.id}`} className="flex items-center justify-between rounded-xl border border-slate-200 bg-white p-4 hover:border-emerald-300">
              <div>
                <h2 className="font-bold">{language === "en" ? lesson.titleEn : language === "vi" ? lesson.titleVi : `${lesson.titleVi} / ${lesson.titleEn}`}</h2>
                {!lesson.isPublished && <span className="mt-2 inline-block rounded-full bg-amber-100 px-2 py-1 text-xs font-bold text-amber-700">Draft / Bản nháp</span>}
              </div>
              <span className="text-slate-400">→</span>
            </Link>
          ))}
        </div>
      )}
    </section>
  );
}
