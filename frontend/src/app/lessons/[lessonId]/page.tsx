"use client";

import { useEffect, useState } from "react";
import { useParams } from "next/navigation";
import { apiRequest } from "@/lib/api-client";
import { useApp } from "@/components/providers/AppProvider";
import { VisualLessonBlocks } from "@/components/lessons/VisualLessonBlocks";
import type { LessonDto } from "@/types/chemlens";

export default function LessonDetailPage() {
  const params = useParams<{ lessonId: string }>();
  const { language, user } = useApp();
  const [lesson, setLesson] = useState<LessonDto | null>(null);
  const [error, setError] = useState("");

  useEffect(() => {
    void apiRequest<LessonDto>(`/api/lessons/${params.lessonId}`, { token: user?.accessToken }).then((response) => {
      if (response.success && response.data) setLesson(response.data);
      else setError(response.message ?? "Lesson not found.");
    });
  }, [params.lessonId, user?.accessToken]);

  if (error) return <section className="mx-auto max-w-3xl px-4 py-12"><p className="rounded-xl bg-red-50 p-4 text-red-700">{error}</p></section>;
  if (!lesson) return <section className="mx-auto max-w-5xl px-4 py-10"><p className="text-slate-500">Đang tải / Loading...</p></section>;

  return (
    <section className="mx-auto max-w-5xl px-4 py-8 lg:px-6">
      <p className="text-xs font-bold uppercase tracking-[0.18em] text-emerald-700">{lesson.grade ? `Grade / Lớp ${lesson.grade}` : "ChemLens"}</p>
      <h1 className="mt-2 text-3xl font-bold">{language === "en" ? lesson.titleEn : language === "vi" ? lesson.titleVi : `${lesson.titleVi} / ${lesson.titleEn}`}</h1>
      <div className="mt-6"><VisualLessonBlocks lesson={lesson} /></div>
      <a href={`/quizzes?lessonId=${lesson.id}`} className="mt-6 inline-block rounded-xl bg-slate-950 px-5 py-3 text-sm font-bold text-white">
        {language === "en" ? "Practice now" : language === "vi" ? "Làm bài tập" : "Làm bài tập / Practice"}
      </a>
    </section>
  );
}
