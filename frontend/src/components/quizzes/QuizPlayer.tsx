"use client";

import { useMemo, useState } from "react";
import { apiRequest } from "@/lib/api-client";
import { useApp } from "@/components/providers/AppProvider";
import { dispatchLearningLog } from "@/lib/telemetry";
import type {
  AssessmentStage,
  FillBlankQuizConfig,
  MatchingQuizConfig,
  McqQuizConfig,
  MiniLabQuizConfig,
  QuizDto,
  QuizSubmissionRequest,
  QuizSubmissionResult,
} from "@/types/chemlens";

function parseConfig<T>(value: string): T {
  try {
    return JSON.parse(value) as T;
  } catch {
    return {} as T;
  }
}

export function QuizPlayer({ quiz, stage }: { quiz: QuizDto; stage: AssessmentStage }) {
  const { language, session, user, openEntry } = useApp();
  const [answer, setAnswer] = useState<string>("");
  const [pairs, setPairs] = useState<Record<string, string>>({});
  const [selectedMiniLab, setSelectedMiniLab] = useState("");
  const [submitting, setSubmitting] = useState(false);
  const [result, setResult] = useState<QuizSubmissionResult | null>(null);

  const mcq = useMemo(() => parseConfig<McqQuizConfig>(quiz.interactionConfigJson), [quiz.interactionConfigJson]);
  const matching = useMemo(() => parseConfig<MatchingQuizConfig>(quiz.interactionConfigJson), [quiz.interactionConfigJson]);
  const fillBlank = useMemo(() => parseConfig<FillBlankQuizConfig>(quiz.interactionConfigJson), [quiz.interactionConfigJson]);
  const miniLab = useMemo(() => parseConfig<MiniLabQuizConfig>(quiz.interactionConfigJson), [quiz.interactionConfigJson]);

  function answerJson(): string {
    if (quiz.interactionType === "matching") {
      return JSON.stringify({ pairs: Object.entries(pairs).map(([leftId, rightId]) => ({ leftId, rightId })) });
    }
    if (quiz.interactionType === "mcq") return JSON.stringify({ selectedKey: answer });
    if (quiz.interactionType === "fill_blank") return JSON.stringify({ value: answer });
    if (quiz.interactionType === "mini_lab") return JSON.stringify({ targetReagentId: selectedMiniLab });
    return "{}";
  }

  async function submit() {
    if (stage !== "practice" && roleRequiresOfficialAccess()) return;
    setSubmitting(true);
    const body: QuizSubmissionRequest = {
      quizQuestionId: quiz.id,
      lessonId: quiz.lessonId,
      topicId: quiz.topicId,
      sessionId: session?.id,
      assessmentStage: stage,
      submittedAnswerJson: answerJson(),
      durationSeconds: 0,
    };
    const response = await apiRequest<QuizSubmissionResult>("/api/quizzes/submit", {
      method: "POST",
      body,
      token: user?.accessToken,
    });
    if (response.success && response.data) {
      setResult(response.data);
      if (session) {
        dispatchLearningLog(
          {
            sessionId: session.id,
            lessonId: quiz.lessonId,
            interactionType:
              quiz.interactionType === "matching"
                ? "complete_matching"
                : quiz.interactionType === "mini_lab"
                  ? "run_mini_lab"
                  : quiz.interactionType === "fill_blank"
                    ? "view_hint"
                    : "open_lesson",
          },
          user?.accessToken,
        );
      }
    }
    setSubmitting(false);
  }

  function roleRequiresOfficialAccess() {
    return user?.role !== "Student";
  }

  const prompt = language === "en" ? quiz.promptEn ?? quiz.promptVi : language === "vi" ? quiz.promptVi : `${quiz.promptVi}${quiz.promptEn ? ` / ${quiz.promptEn}` : ""}`;

  return (
    <article className="rounded-2xl border border-slate-200 bg-white p-5">
      <p className="text-xs font-bold uppercase tracking-[0.16em] text-slate-400">{quiz.interactionType.replaceAll("_", " ")}</p>
      <h2 className="mt-2 text-lg font-bold">{prompt}</h2>

      {quiz.interactionType === "mcq" && (
        <div className="mt-4 grid gap-2 sm:grid-cols-2">
          {mcq.options?.map((option) => (
            <button
              key={option.key}
              type="button"
              onClick={() => setAnswer(option.key)}
              className={`rounded-xl border p-3 text-left font-semibold ${answer === option.key ? "border-emerald-500 bg-emerald-50" : "border-slate-200"}`}
            >
              <span className="mr-2 inline-grid size-7 place-items-center rounded-full bg-slate-950 text-xs text-white">{option.key}</span>
              {language === "en" ? option.textEn ?? option.textVi : language === "vi" ? option.textVi : `${option.textVi}${option.textEn ? ` / ${option.textEn}` : ""}`}
            </button>
          ))}
        </div>
      )}

      {quiz.interactionType === "matching" && (
        <div className="mt-4 grid gap-3 md:grid-cols-2">
          {matching.leftItems?.map((left) => (
            <div key={left.id} className="flex items-center gap-2">
              <button type="button" onClick={() => openEntry(left.text)} className="min-w-32 rounded-lg border border-slate-200 px-3 py-2 text-left text-sm font-semibold">{left.text}</button>
              <select
                aria-label={`Match ${left.text}`}
                value={pairs[left.id] ?? ""}
                onChange={(event) => setPairs((current) => ({ ...current, [left.id]: event.target.value }))}
                className="w-full rounded-lg border border-slate-200 px-2 py-2"
              >
                <option value="">Chọn / Choose</option>
                {matching.rightItems?.map((right) => <option key={right.id} value={right.id}>{right.text}</option>)}
              </select>
            </div>
          ))}
        </div>
      )}

      {quiz.interactionType === "fill_blank" && (
        <div className="mt-4">
          <p className="mb-3 text-slate-600">{fillBlank.template}</p>
          <div className="flex flex-wrap gap-2">
            {fillBlank.choices?.map((choice) => (
              <button key={choice} type="button" onClick={() => setAnswer(choice)} className={`rounded-lg border px-3 py-2 text-sm font-semibold ${answer === choice ? "border-emerald-500 bg-emerald-50" : "border-slate-200"}`}>
                {choice}
              </button>
            ))}
          </div>
        </div>
      )}

      {quiz.interactionType === "mini_lab" && (
        <div className="mt-4 grid gap-3 sm:grid-cols-2">
          {miniLab.reagents?.map((reagent) => (
            <button key={reagent.id} type="button" onClick={() => setSelectedMiniLab(reagent.id)} className={`rounded-xl border p-4 text-left ${selectedMiniLab === reagent.id ? "border-emerald-500" : "border-slate-200"}`}>
              <span className="block size-8 rounded-full" style={{ background: reagent.resultColor ?? "#e2e8f0" }} />
              <span className="mt-2 block text-sm font-bold">{reagent.labelVi}</span>
              {reagent.observationVi && <span className="mt-1 block text-xs text-slate-500">{reagent.observationVi}</span>}
            </button>
          ))}
        </div>
      )}

      <div className="mt-5 flex items-center justify-between">
        {quiz.hintVi && <button type="button" onClick={() => dispatchLearningLog(session ? { sessionId: session.id, lessonId: quiz.lessonId, interactionType: "view_hint" } : { sessionId: 0, interactionType: "view_hint" })} className="text-sm font-semibold text-sky-700">
          {language === "en" ? quiz.hintEn ?? "Hint" : quiz.hintVi}
        </button>}
        <button type="button" disabled={submitting} onClick={submit} className="ml-auto rounded-lg bg-emerald-600 px-4 py-2 text-sm font-bold text-white disabled:opacity-50">
          {submitting ? "Đang gửi / Sending..." : "Nộp / Submit"}
        </button>
      </div>

      {result && (
        <div className={`mt-4 rounded-xl p-4 text-sm ${result.isCorrect ? "bg-emerald-50 text-emerald-800" : "bg-amber-50 text-amber-800"}`}>
          <strong>{result.isCorrect ? "Đúng / Correct" : "Chưa đúng / Not yet"}:</strong> {result.feedback ?? `${result.correctCount}/${result.totalQuestions}`}
        </div>
      )}
    </article>
  );
}
