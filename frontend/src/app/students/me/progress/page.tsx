"use client";

import { useEffect, useState } from "react";
import { useApp } from "@/components/providers/AppProvider";
import { apiRequest } from "@/lib/api-client";
import type { StudentProgressDto } from "@/types/chemlens";

export default function StudentProgressPage() {
  const { role, user, language } = useApp();
  const [progress, setProgress] = useState<StudentProgressDto | null>(null);
  const [error, setError] = useState("");

  useEffect(() => {
    if (role !== "Student" || !user) return;
    void apiRequest<StudentProgressDto>("/api/students/me/progress", { token: user.accessToken }).then((response) => {
      if (response.success) setProgress(response.data ?? null);
      else setError(response.message ?? "Unable to load progress.");
    });
  }, [role, user]);

  if (role !== "Student") {
    return (
      <section className="mx-auto max-w-3xl px-4 py-12">
        <div className="rounded-2xl border border-amber-200 bg-amber-50 p-6">
          <h1 className="text-xl font-bold">Tiến độ học tập / Student progress</h1>
          <p className="mt-2 text-slate-600">Vui lòng đăng nhập bằng tài khoản Học sinh / Sign in with a Student account.</p>
        </div>
      </section>
    );
  }

  return (
    <section className="mx-auto max-w-5xl px-4 py-10">
      <p className="text-sm font-bold uppercase tracking-[0.18em] text-emerald-700">Tiến độ / Progress</p>
      <h1 className="mt-2 text-3xl font-bold">{language === "en" ? "My learning progress" : "Tiến độ học tập của tôi"}</h1>
      {error && <p className="mt-5 rounded-xl bg-red-50 p-4 text-red-700">{error}</p>}
      {progress && (
        <>
          <div className="mt-6 grid gap-4 sm:grid-cols-3">
            <div className="rounded-xl border border-slate-200 bg-white p-5"><span className="text-sm text-slate-500">Bài đã học / Lessons</span><strong className="mt-1 block text-3xl">{progress.completedLessons}</strong></div>
            <div className="rounded-xl border border-slate-200 bg-white p-5"><span className="text-sm text-slate-500">Câu đã làm / Quizzes</span><strong className="mt-1 block text-3xl">{progress.completedQuizzes}</strong></div>
            <div className="rounded-xl border border-slate-200 bg-white p-5"><span className="text-sm text-slate-500">Điểm trung bình / Average</span><strong className="mt-1 block text-3xl">{progress.averageScore}</strong></div>
          </div>
          <div className="mt-6 overflow-hidden rounded-xl border border-slate-200 bg-white">
            {progress.attempts.map((attempt) => (
              <div key={attempt.attemptId} className="flex items-center justify-between border-b border-slate-100 px-4 py-3 last:border-0">
                <div><span className="font-bold">{attempt.assessmentStage}</span><span className="ml-2 text-sm text-slate-400">{new Date(attempt.submittedAt).toLocaleString()}</span></div>
                <strong className={attempt.isCorrect ? "text-emerald-700" : "text-amber-700"}>{attempt.score ?? 0}</strong>
              </div>
            ))}
          </div>
        </>
      )}
    </section>
  );
}
