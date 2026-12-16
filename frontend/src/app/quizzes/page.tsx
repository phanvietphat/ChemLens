 "use client";

import { Suspense, useEffect, useMemo, useState } from "react";
import { useSearchParams } from "next/navigation";
import { apiRequest } from "@/lib/api-client";
import { useApp } from "@/components/providers/AppProvider";
import { QuizPlayer } from "@/components/quizzes/QuizPlayer";
import type { AssessmentStage, QuizDto } from "@/types/chemlens";

function QuizContent() {
  const searchParams = useSearchParams();
  const lessonId = searchParams.get("lessonId");
  const { role, user, language } = useApp();
  const [quizzes, setQuizzes] = useState<QuizDto[]>([]);
  const [stage, setStage] = useState<AssessmentStage>("practice");
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    const path = `/api/quizzes${lessonId ? `?lessonId=${encodeURIComponent(lessonId)}` : ""}`;
    void apiRequest<QuizDto[]>(path, { token: user?.accessToken }).then((response) => {
      setQuizzes(response.data ?? []);
      setLoading(false);
    });
  }, [lessonId, user?.accessToken]);

  const allowedStages = useMemo<AssessmentStage[]>(
    () => role === "Student" ? ["practice", "pre_test", "post_test"] : ["practice"],
    [role],
  );

  return (
    <section className="mx-auto max-w-7xl px-4 py-10 lg:px-6">
      <p className="text-sm font-bold uppercase tracking-[0.18em] text-amber-700">Thực hành / Practice</p>
      <h1 className="mt-2 text-3xl font-bold">Bài tập tương tác / Interactive quizzes</h1>
      {role !== "Student" && (
        <p className="mt-3 max-w-2xl text-slate-600">
          Khách chỉ được thực hành; bài kiểm tra chính thức yêu cầu đăng nhập với vai trò Học sinh.
          <span className="block text-slate-500">Guests can practice only; official assessments require a Student account.</span>
        </p>
      )}
      <div className="mt-5 flex flex-wrap gap-2">
        {allowedStages.map((allowedStage) => (
          <button key={allowedStage} type="button" onClick={() => setStage(allowedStage)} className={`rounded-lg px-3 py-2 text-sm font-bold ${stage === allowedStage ? "bg-amber-500 text-slate-950" : "bg-slate-100 text-slate-600"}`}>
            {allowedStage === "practice" ? "Thực hành / Practice" : allowedStage === "pre_test" ? "Pre-test / Trước" : "Post-test / Sau"}
          </button>
        ))}
      </div>
      {loading ? <p className="mt-6 text-slate-500">Đang tải / Loading...</p> : (
        <div className="mt-6 grid gap-4 lg:grid-cols-2">
          {quizzes.map((quiz) => <QuizPlayer key={quiz.id} quiz={quiz} stage={stage} />)}
        </div>
      )}
      {!loading && quizzes.length === 0 && <p className="mt-6 text-slate-500">{language === "en" ? "No published quizzes." : "Chưa có bài tập."}</p>}
    </section>
  );
}

export default function QuizzesPage() {
  return (
    <Suspense fallback={<section className="mx-auto max-w-7xl px-4 py-10">Đang tải / Loading...</section>}>
      <QuizContent />
    </Suspense>
  );
}
