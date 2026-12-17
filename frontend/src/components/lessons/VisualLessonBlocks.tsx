"use client";

import { useEffect, useState } from "react";
import { Clock3, Lightbulb, Play } from "lucide-react";
import { useApp } from "@/components/providers/AppProvider";
import { dispatchLearningLog } from "@/lib/telemetry";
import type { LessonDto } from "@/types/chemlens";
import { apiRequest } from "@/lib/api-client";
import type { QuizDto } from "@/types/chemlens";
import { QuizPlayer } from "@/components/quizzes/QuizPlayer";

export function VisualLessonBlocks({ lesson }: { lesson: LessonDto }) {
  const { language, openEntry, session, user } = useApp();
  const [activeStep, setActiveStep] = useState(0);
  const [sceneIndex, setSceneIndex] = useState(0);
  const [embeddedQuizzes, setEmbeddedQuizzes] = useState<Record<number, QuizDto>>({});

  useEffect(() => {
    const ids = (lesson.contentBlocks ?? [])
      .map((block) => block.quizQuestionId)
      .filter((id): id is number => typeof id === "number");
    if (ids.length === 0) return;
    void apiRequest<QuizDto[]>(`/api/quizzes?lessonId=${lesson.id}`, { token: user?.accessToken })
      .then((response) => {
        if (!response.data) return;
        setEmbeddedQuizzes(Object.fromEntries(
          response.data.filter((quiz) => ids.includes(quiz.id)).map((quiz) => [quiz.id, quiz]),
        ));
      });
  }, [lesson.id, lesson.contentBlocks, user?.accessToken]);

  const bilingual = (
    vi: string | null | undefined,
    en: string | null | undefined,
  ) => {
    if (language === "vi") return vi ?? en ?? "";
    if (language === "en") return en ?? vi ?? "";
    return vi && en ? `${vi} / ${en}` : vi ?? en ?? "";
  };

  function dispatch(type: "play_step_by_step" | "watch_video_segment" | "open_lesson") {
    if (!session) return;
    dispatchLearningLog(
      { sessionId: session.id, lessonId: lesson.id, interactionType: type },
      user?.accessToken,
    );
  }

  const steps = lesson.steps ?? [];
  const scenes = lesson.visualScene?.states ?? [];

  if (lesson.contentBlocks && lesson.contentBlocks.length > 0) {
    return (
      <div className="space-y-6">
        {lesson.contentBlocks.map((block, index) => {
          const key = block.id ?? `${block.type}-${index}`;
          if (block.type === "heading") {
            return <h2 key={key} className="text-2xl font-bold text-slate-950">{bilingual(block.textVi, block.textEn)}</h2>;
          }
          if (block.type === "paragraph" || block.type === "callout") {
            return (
              <section key={key} className={block.type === "callout"
                ? "rounded-2xl border border-amber-200 bg-amber-50 p-5 text-amber-900"
                : "leading-7 text-slate-700"}>
                {bilingual(block.textVi, block.textEn)}
              </section>
            );
          }
          if (block.type === "image") {
            return block.imageUrl ? (
              <figure key={key} className="overflow-hidden rounded-2xl border border-slate-200 bg-white">
                {/* eslint-disable-next-line @next/next/no-img-element */}
                <img src={block.imageUrl} alt={bilingual(block.imageAltVi, block.imageAltEn)} className="max-h-[28rem] w-full object-contain" />
              </figure>
            ) : null;
          }
          if (block.type === "video") {
            return block.videoEmbedUrl ? (
              <section key={key} className="rounded-2xl border border-slate-200 bg-white p-5">
                <h3 className="font-bold">{bilingual(block.videoTitleVi, block.videoTitleEn)}</h3>
                <iframe title={bilingual(block.videoTitleVi, block.videoTitleEn)} src={block.videoEmbedUrl} className="mt-3 aspect-video w-full rounded-xl" allowFullScreen />
                {block.keyTimestamps && (
                  <div className="mt-3 flex flex-wrap gap-2">
                    {block.keyTimestamps.map((timestamp) => (
                      <button key={timestamp.seconds} type="button" onClick={() => dispatch("watch_video_segment")} className="flex items-center gap-1 rounded-lg border border-slate-200 px-3 py-2 text-xs font-semibold">
                        <Clock3 className="size-3.5" />{timestamp.seconds}s - {bilingual(timestamp.labelVi, timestamp.labelEn)}
                      </button>
                    ))}
                  </div>
                )}
              </section>
            ) : null;
          }
          if (block.type === "interactive_scene" && block.scene) {
            const sceneStates = block.scene.states ?? [];
            return (
              <section key={key} className="rounded-2xl border border-sky-200 bg-sky-50 p-5">
                <h3 className="font-bold">{bilingual("Cảnh trực quan", "Visual scene")}</h3>
                <div className="mt-4 grid min-h-44 place-items-center rounded-xl border border-dashed border-sky-300 bg-white p-6 text-center">
                  {sceneStates[0] ? (
                    <div>
                      <div className="mx-auto size-20 rounded-full border-8 border-white shadow-lg" style={{ background: sceneStates[0].solutionColor ?? "#38bdf8" }} />
                      <h4 className="mt-4 font-bold">{bilingual(sceneStates[0].titleVi, sceneStates[0].titleEn)}</h4>
                      <p className="mt-1 text-sm text-slate-600">{sceneStates[0].descriptionVi}</p>
                    </div>
                  ) : <span className="font-mono text-xl font-bold text-sky-700">{block.scene.moleculeFormula ?? lesson.titleEn}</span>}
                </div>
              </section>
            );
          }
          if (block.type === "game_block" && block.quizQuestionId) {
            const quiz = embeddedQuizzes[block.quizQuestionId];
            return quiz ? <QuizPlayer key={key} quiz={quiz} stage="practice" /> : null;
          }
          return null;
        })}
      </div>
    );
  }

  return (
    <div className="space-y-6">
      {lesson.analogy && (
        <section className="rounded-2xl border border-amber-200 bg-amber-50 p-5">
          <div className="flex items-center gap-2 text-amber-800">
            <Lightbulb className="size-5" />
            <h2 className="font-bold">{bilingual("Ví dụ đời thường", "Everyday analogy")}</h2>
          </div>
          <p className="mt-3 text-lg leading-7 text-slate-800">
            {bilingual(lesson.analogy.analogyVi, lesson.analogy.analogyEn)}
          </p>
          {(lesson.analogy.everydayTagVi || lesson.analogy.everydayTagEn) && (
            <span className="mt-4 inline-block rounded-full bg-white px-3 py-1 text-xs font-bold text-amber-700">
              {bilingual(lesson.analogy.everydayTagVi, lesson.analogy.everydayTagEn)}
            </span>
          )}
        </section>
      )}

      {steps.length > 0 && (
        <section className="rounded-2xl border border-slate-200 bg-white p-5">
          <div className="flex items-center justify-between">
            <h2 className="font-bold">{bilingual("Các bước", "Step-by-step")}</h2>
            <button type="button" onClick={() => dispatch("play_step_by_step")} className="flex items-center gap-1 text-xs font-bold text-emerald-700">
              <Play className="size-4" /> {bilingual("Phát", "Play")}
            </button>
          </div>
          <div className="mt-4 flex gap-2 overflow-x-auto pb-2">
            {steps.map((step, index) => (
              <button
                key={step.step}
                type="button"
                onClick={() => setActiveStep(index)}
                className={`min-w-14 rounded-lg px-3 py-2 text-sm font-bold ${activeStep === index ? "bg-emerald-600 text-white" : "bg-slate-100 text-slate-600"}`}
              >
                {index + 1}
              </button>
            ))}
          </div>
          {steps[activeStep] && (
            <div className="mt-3 rounded-xl bg-slate-50 p-4">
              <p className="text-xs font-bold text-emerald-700">{bilingual(steps[activeStep].labelVi, steps[activeStep].labelEn)}</p>
              <p className="mt-2 leading-7 text-slate-800">{bilingual(steps[activeStep].contentVi, steps[activeStep].contentEn)}</p>
              {steps[activeStep].memoryTipVi && (
                <p className="mt-3 border-l-4 border-amber-400 pl-3 text-sm text-slate-600">
                  <strong>{bilingual("Mẹo nhớ:", "Memory tip:")}</strong> {steps[activeStep].memoryTipVi}
                </p>
              )}
            </div>
          )}
        </section>
      )}

      {lesson.visualScene && (
        <section className="rounded-2xl border border-sky-200 bg-sky-50 p-5">
          <h2 className="font-bold">{bilingual("Cảnh trực quan", "Visual scene")}</h2>
          <div className="mt-4 grid min-h-44 place-items-center rounded-xl border border-dashed border-sky-300 bg-white p-6 text-center">
            {scenes.length > 0 ? (
              <div>
                <div
                  className="mx-auto size-20 rounded-full border-8 border-white shadow-lg"
                  style={{ background: scenes[sceneIndex]?.solutionColor ?? "#38bdf8" }}
                />
                <h3 className="mt-4 font-bold">{bilingual(scenes[sceneIndex]?.titleVi, scenes[sceneIndex]?.titleEn)}</h3>
                {scenes[sceneIndex]?.descriptionVi && (
                  <p className="mt-1 text-sm text-slate-600">{bilingual(scenes[sceneIndex]?.descriptionVi, scenes[sceneIndex]?.titleEn)}</p>
                )}
              </div>
            ) : (
              <button type="button" onClick={() => openEntry(lesson.slug)} className="font-mono text-xl font-bold text-sky-700">
                {lesson.visualScene.moleculeFormula ?? lesson.titleEn}
              </button>
            )}
          </div>
          {scenes.length > 1 && (
            <div className="mt-3 flex gap-2">
              {scenes.map((scene, index) => (
                <button key={scene.id ?? index} type="button" onClick={() => setSceneIndex(index)} className={`rounded-lg px-3 py-2 text-xs font-bold ${sceneIndex === index ? "bg-sky-600 text-white" : "bg-white text-slate-600"}`}>
                  {bilingual(scene.titleVi, scene.titleEn)}
                </button>
              ))}
            </div>
          )}
        </section>
      )}

      {lesson.media && (
        <section className="rounded-2xl border border-slate-200 bg-white p-5">
          <h2 className="font-bold">{bilingual("Hình ảnh & video", "Media")}</h2>
          {lesson.media.imageUrl && (
            // Images are remote API content and remain controlled by the Next.js host configuration.
            // eslint-disable-next-line @next/next/no-img-element
            <img
              src={lesson.media.imageUrl}
              alt={bilingual(lesson.media.imageAltVi, lesson.media.imageAltEn)}
              className="mt-4 max-h-96 w-full rounded-xl object-contain"
            />
          )}
          {lesson.media.videoEmbedUrl && (
            <iframe
              title={bilingual(lesson.media.videoTitleVi, lesson.media.videoTitleEn)}
              src={lesson.media.videoEmbedUrl}
              className="mt-4 aspect-video w-full rounded-xl"
              allowFullScreen
            />
          )}
          {lesson.media.keyTimestamps && lesson.media.keyTimestamps.length > 0 && (
            <div className="mt-4 flex flex-wrap gap-2">
              {lesson.media.keyTimestamps.map((timestamp) => (
                <button
                  key={timestamp.seconds}
                  type="button"
                  onClick={() => dispatch("watch_video_segment")}
                  className="flex items-center gap-1 rounded-lg border border-slate-200 px-3 py-2 text-xs font-semibold"
                >
                  <Clock3 className="size-3.5" />
                  {timestamp.seconds}s — {bilingual(timestamp.labelVi, timestamp.labelEn)}
                </button>
              ))}
            </div>
          )}
        </section>
      )}
    </div>
  );
}
