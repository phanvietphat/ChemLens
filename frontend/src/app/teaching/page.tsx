"use client";

import { FormEvent, useEffect, useState } from "react";
import { useApp } from "@/components/providers/AppProvider";
import { apiRequest } from "@/lib/api-client";
import { hasPermission } from "@/lib/auth";
import type {
  EntryType,
  KnowledgeEntryCreateRequest,
  LessonCreateRequest,
  QuizCreateRequest,
  TeachingContentType,
  TopicDto,
  ContentBlockJson,
  GameTemplatePresetDto,
} from "@/types/chemlens";

type EditorTab = "basic" | "media" | "analogy" | "blocks" | "json";

const PRESETS: Record<TeachingContentType, string> = {
  lesson: JSON.stringify({
    visualScene: {
      sceneType: "before_after_reaction",
      moleculeFormula: "C2H4",
      highlightBond: "C=C",
      highlightColor: "#f59e0b",
      states: [],
    },
  }, null, 2),
  entry: JSON.stringify({
    atomicNumber: 8,
    symbol: "O",
    equation: "C2H4 + Br2 -> C2H4Br2",
    safetyNoteVi: "Đeo kính bảo hộ",
  }, null, 2),
  quiz: JSON.stringify({
    interactionConfig: {
      options: [
        { key: "A", textVi: "Lựa chọn A", textEn: "Option A" },
        { key: "B", textVi: "Lựa chọn B", textEn: "Option B" },
      ],
    },
    correctAnswer: { correctKey: "A" },
  }, null, 2),
};

export default function TeachingPage() {
  const { user, role } = useApp();
  const [contentType, setContentType] = useState<TeachingContentType>("lesson");
  const [activeTab, setActiveTab] = useState<EditorTab>("basic");
  const [topics, setTopics] = useState<TopicDto[]>([]);
  const [draftId, setDraftId] = useState<number | null>(null);
  const [isPublished, setIsPublished] = useState(false);
  const [jsonText, setJsonText] = useState(PRESETS.lesson);
  const [jsonError, setJsonError] = useState("");
  const [message, setMessage] = useState("");
  const [busy, setBusy] = useState(false);

  const [topicId, setTopicId] = useState("");
  const [lessonId, setLessonId] = useState("");
  const [titleVi, setTitleVi] = useState("");
  const [titleEn, setTitleEn] = useState("");
  const [summaryVi, setSummaryVi] = useState("");
  const [summaryEn, setSummaryEn] = useState("");
  const [formula, setFormula] = useState("");
  const [entryType, setEntryType] = useState<EntryType>("term");
  const [promptVi, setPromptVi] = useState("");
  const [promptEn, setPromptEn] = useState("");
  const [interactionType, setInteractionType] = useState<"mcq" | "matching" | "fill_blank" | "mini_lab">("mcq");
  const [difficulty, setDifficulty] = useState<"foundation" | "intermediate" | "advanced">("foundation");
  const [points, setPoints] = useState("1");
  const [hintVi, setHintVi] = useState("");
  const [feedbackVi, setFeedbackVi] = useState("");
  const [grade, setGrade] = useState(process.env.NEXT_PUBLIC_DEFAULT_GRADE ?? "11");
  const [imageUrl, setImageUrl] = useState("");
  const [videoUrl, setVideoUrl] = useState("");
  const [analogyVi, setAnalogyVi] = useState("");
  const [analogyEn, setAnalogyEn] = useState("");
  const [contentBlocks, setContentBlocks] = useState<ContentBlockJson[]>([]);
  const [gamePresets, setGamePresets] = useState<GameTemplatePresetDto[]>([]);

  const allowed = role === "Teacher" || role === "Admin" || Boolean(user && hasPermission(user, "content.write"));
  const canPublish = role === "Admin" || Boolean(user && hasPermission(user, "content.publish"));

  useEffect(() => {
    if (!allowed) return;
    void apiRequest<TopicDto[]>("/api/topics", { token: user?.accessToken }).then((response) => {
      setTopics(response.data ?? []);
    });
    void apiRequest<GameTemplatePresetDto[]>("/api/teaching/quizzes/templates", { token: user?.accessToken })
      .then((response) => setGamePresets(response.data ?? []));
  }, [allowed, user?.accessToken]);

  function changeContentType(next: TeachingContentType) {
    setContentType(next);
    setDraftId(null);
    setIsPublished(false);
    setJsonText(PRESETS[next]);
    setJsonError("");
    setMessage("");
  }

  function validateJson(value: string) {
    setJsonText(value);
    try {
      JSON.parse(value);
      setJsonError("");
    } catch {
      setJsonError("JSON không hợp lệ / Invalid JSON.");
    }
  }

  function preset() {
    setJsonText(PRESETS[contentType]);
    setJsonError("");
  }

  function addBlock(type: ContentBlockJson["type"]) {
    setContentBlocks((current) => [
      ...current,
      { id: `block-${Date.now()}`, type, textVi: type === "paragraph" ? "" : undefined },
    ]);
  }

  function moveBlock(index: number, direction: -1 | 1) {
    setContentBlocks((current) => {
      const next = [...current];
      const target = index + direction;
      if (target < 0 || target >= next.length) return current;
      [next[index], next[target]] = [next[target], next[index]];
      return next;
    });
  }

  function removeBlock(index: number) {
    setContentBlocks((current) => current.filter((_, itemIndex) => itemIndex !== index));
  }

  function applyGamePreset(preset: GameTemplatePresetDto) {
    setContentBlocks((current) => [
      ...current,
      {
        id: `game-${Date.now()}`,
        type: "game_block",
        interactionType: preset.interactionType,
        config: JSON.parse(preset.configJson) as Record<string, unknown>,
      },
    ]);
  }

  async function importDocx(file: File) {
    if (!topicId) {
      setMessage("Chọn chủ đề trước khi nhập DOCX / Select a topic before DOCX import.");
      return;
    }
    const form = new FormData();
    form.set("topicId", topicId);
    form.set("titleVi", titleVi || file.name);
    form.set("titleEn", titleEn || file.name);
    if (grade) form.set("grade", grade);
    form.set("file", file);
    setBusy(true);
    const response = await apiRequest<{ id: number; contentBlocks?: ContentBlockJson[] }>(
      "/api/teaching/lessons/import-docx",
      { method: "POST", token: user?.accessToken, body: form },
    );
    if (response.success && response.data) {
      setDraftId(response.data.id);
      setContentBlocks(response.data.contentBlocks ?? []);
      setMessage("Đã nhập DOCX thành bản nháp / DOCX imported as draft.");
    } else {
      setMessage(response.message ?? "Không thể nhập DOCX.");
    }
    setBusy(false);
  }

  function parseJson() {
    try {
      return JSON.parse(jsonText) as Record<string, unknown>;
    } catch {
      setJsonError("JSON không hợp lệ / Invalid JSON.");
      return null;
    }
  }

  async function save(event: FormEvent, publish?: boolean) {
    event.preventDefault();
    if (jsonError) return;
    if (contentType === "lesson" && !topicId) {
      setMessage("Chọn chủ đề / Select a topic.");
      return;
    }
    if (contentType === "quiz" && (!promptVi || !topicId && !lessonId)) {
      setMessage("Nhập nội dung câu hỏi và liên kết chủ đề/bài học / Add the prompt and link a topic or lesson.");
      return;
    }
    const nextPublished = publish ?? false;
    if (publish === true && !canPublish) {
      setMessage("Cần quyền content.publish / Publishing permission required.");
      return;
    }
    const parsed = parseJson();
    if (!parsed) return;
    setBusy(true);
    setMessage("");

    let path = "";
    let body: LessonCreateRequest | KnowledgeEntryCreateRequest | QuizCreateRequest;
    if (contentType === "lesson") {
      path = "/api/teaching/lessons";
      body = {
        topicId: Number(topicId),
        titleVi,
        titleEn,
        grade: Number(grade),
        summaryVi: summaryVi || null,
        summaryEn: summaryEn || null,
        analogy: analogyVi || analogyEn ? { analogyVi: analogyVi || null, analogyEn: analogyEn || null } : null,
        media: imageUrl || videoUrl ? { imageUrl: imageUrl || null, videoEmbedUrl: videoUrl || null } : null,
        visualScene: (parsed.visualScene as LessonCreateRequest["visualScene"]) ?? null,
        steps: (parsed.steps as LessonCreateRequest["steps"]) ?? null,
        contentBlocks,
        isPublished: nextPublished,
      };
    } else if (contentType === "entry") {
      path = "/api/teaching/entries";
      body = {
        entryType,
        titleVi,
        titleEn,
        summaryVi: summaryVi || null,
        summaryEn: summaryEn || null,
        formula: formula || null,
        imageUrl: imageUrl || null,
        videoEmbedUrl: videoUrl || null,
        extraData: parsed as KnowledgeEntryCreateRequest["extraData"],
        isPublished: nextPublished,
      };
    } else {
      path = "/api/teaching/quizzes";
      body = {
        lessonId: lessonId ? Number(lessonId) : null,
        topicId: topicId ? Number(topicId) : null,
        promptVi,
        promptEn: promptEn || null,
        interactionType,
        difficulty,
        interactionConfigJson: JSON.stringify(parsed.interactionConfig ?? {}),
        correctAnswerJson: JSON.stringify(parsed.correctAnswer ?? {}),
        hintVi: hintVi || null,
        feedbackVi: feedbackVi || null,
        points: Number(points) || 1,
        isPublished: nextPublished,
      };
    }

    const method = draftId ? "PUT" : "POST";
    const response = await apiRequest<{ id: number }>(draftId ? `${path}/${draftId}` : path, {
      method,
      token: user?.accessToken,
      body,
    });
    if (response.success) {
      const entityId = response.data?.id ?? draftId;
      if (entityId) setDraftId(entityId);
      setIsPublished(nextPublished);
      setMessage(nextPublished
        ? "Đã xuất bản / Published."
        : "Đã lưu bản nháp / Draft saved.");
    } else {
      setMessage(response.message ?? "Không thể lưu.");
    }
    setBusy(false);
  }

  async function togglePublished() {
    if (!draftId) return;
    if (!canPublish) {
      setMessage("Cần quyền content.publish / Publishing permission required.");
      return;
    }
    setBusy(true);
    const response = await apiRequest(`/api/teaching/${contentType}/${draftId}/publish?isPublished=${!isPublished}`, {
      method: "PATCH",
      token: user?.accessToken,
    });
    if (response.success) {
      setIsPublished((current) => !current);
      setMessage(isPublished ? "Đã bỏ xuất bản / Unpublished." : "Đã xuất bản / Published.");
    } else {
      setMessage(response.message ?? "Không thể thay đổi trạng thái.");
    }
    setBusy(false);
  }

  if (!allowed) {
    return <section className="mx-auto max-w-3xl px-4 py-12"><div className="rounded-2xl border border-amber-200 bg-amber-50 p-6"><h1 className="text-xl font-bold">Không có quyền truy cập / Access restricted</h1><p className="mt-2 text-slate-600">Cần quyền nội dung hoặc vai trò Teacher / Admin.</p></div></section>;
  }

  const tabs: Array<{ id: EditorTab; label: string }> = [
    { id: "basic", label: "1. Basic Core" },
    { id: "media", label: "2. Media: Image & Video" },
    { id: "analogy", label: "3. Analogy & Extra" },
    { id: "blocks", label: "4. Ordered blocks" },
    { id: "json", label: "5. Advanced JSON" },
  ];

  return (
    <section className="mx-auto max-w-6xl px-4 py-10">
      <p className="text-sm font-bold uppercase tracking-[0.18em] text-violet-700">Teaching studio</p>
      <h1 className="mt-2 text-3xl font-bold">Xưởng biên soạn / Authoring studio</h1>
      <div className="mt-5 flex flex-wrap gap-2">
        {(["lesson", "entry", "quiz"] as TeachingContentType[]).map((type) => (
          <button key={type} type="button" onClick={() => changeContentType(type)} className={`rounded-lg px-4 py-2 text-sm font-bold ${contentType === type ? "bg-violet-600 text-white" : "border border-slate-200 bg-white text-slate-600"}`}>
            {type === "lesson" ? "Lesson" : type === "entry" ? "Knowledge entry" : "Quiz question"}
          </button>
        ))}
      </div>

      <form onSubmit={(event) => save(event)} className="mt-4 overflow-hidden rounded-2xl border border-slate-200 bg-white">
        <div className="flex overflow-x-auto border-b border-slate-200 px-3">
          {tabs.map((tab) => (
            <button key={tab.id} type="button" onClick={() => setActiveTab(tab.id)} className={`min-w-max px-4 py-3 text-sm font-bold ${activeTab === tab.id ? "border-b-2 border-violet-600 text-violet-700" : "text-slate-500"}`}>{tab.label}</button>
          ))}
        </div>
        <div className="p-5">
          {activeTab === "basic" && contentType !== "quiz" && (
            <div className="grid gap-4 md:grid-cols-2">
              {contentType === "lesson" && <label className="text-sm font-semibold">Chủ đề / Topic<select value={topicId} onChange={(event) => setTopicId(event.target.value)} required className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2"><option value="">Chọn / Select</option>{topics.map((topic) => <option key={topic.id} value={topic.id}>{topic.titleVi} / {topic.titleEn}</option>)}</select></label>}
              {contentType === "entry" && <label className="text-sm font-semibold">Entry type<select value={entryType} onChange={(event) => setEntryType(event.target.value as EntryType)} className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2"><option value="element">element</option><option value="term">term</option><option value="compound_or_substance">compound_or_substance</option><option value="reaction_or_process">reaction_or_process</option><option value="lab_tool_or_method">lab_tool_or_method</option><option value="property_or_law">property_or_law</option></select></label>}
              {contentType === "lesson" && <label className="text-sm font-semibold">Grade / Lớp<input value={grade} onChange={(event) => setGrade(event.target.value)} type="number" min="1" max="12" className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2" /></label>}
              <label className="text-sm font-semibold">Tiêu đề tiếng Việt<input value={titleVi} onChange={(event) => setTitleVi(event.target.value)} required className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2" /></label>
              <label className="text-sm font-semibold">English title<input value={titleEn} onChange={(event) => setTitleEn(event.target.value)} required className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2" /></label>
              {contentType === "entry" && <label className="text-sm font-semibold">Formula / Symbol<input value={formula} onChange={(event) => setFormula(event.target.value)} className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2" /></label>}
              <label className="text-sm font-semibold">Tóm tắt Việt<textarea value={summaryVi} onChange={(event) => setSummaryVi(event.target.value)} rows={3} className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2" /></label>
              <label className="text-sm font-semibold">English summary<textarea value={summaryEn} onChange={(event) => setSummaryEn(event.target.value)} rows={3} className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2" /></label>
            </div>
          )}
          {activeTab === "basic" && contentType === "quiz" && (
            <div className="grid gap-4 md:grid-cols-2">
              <label className="text-sm font-semibold">Topic ID<input value={topicId} onChange={(event) => setTopicId(event.target.value)} type="number" className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2" /></label>
              <label className="text-sm font-semibold">Lesson ID<input value={lessonId} onChange={(event) => setLessonId(event.target.value)} type="number" className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2" /></label>
              <label className="text-sm font-semibold">Câu hỏi tiếng Việt<textarea value={promptVi} onChange={(event) => setPromptVi(event.target.value)} required rows={3} className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2" /></label>
              <label className="text-sm font-semibold">English prompt<textarea value={promptEn} onChange={(event) => setPromptEn(event.target.value)} rows={3} className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2" /></label>
              <label className="text-sm font-semibold">Exercise type<select value={interactionType} onChange={(event) => setInteractionType(event.target.value as typeof interactionType)} className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2"><option value="mcq">mcq</option><option value="matching">matching</option><option value="fill_blank">fill_blank</option><option value="mini_lab">mini_lab</option></select></label>
              <label className="text-sm font-semibold">Difficulty<select value={difficulty} onChange={(event) => setDifficulty(event.target.value as typeof difficulty)} className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2"><option value="foundation">foundation</option><option value="intermediate">intermediate</option><option value="advanced">advanced</option></select></label>
              <label className="text-sm font-semibold">Points<input value={points} onChange={(event) => setPoints(event.target.value)} type="number" min="1" className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2" /></label>
            </div>
          )}
          {activeTab === "media" && (
            <div className="grid gap-5 md:grid-cols-2">
              <div className="space-y-4"><label className="block text-sm font-semibold">Image URL<input value={imageUrl} onChange={(event) => setImageUrl(event.target.value)} className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2" /></label><label className="block text-sm font-semibold">Video embed URL<input value={videoUrl} onChange={(event) => setVideoUrl(event.target.value)} className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2" /></label></div>
              <div className="grid min-h-48 place-items-center overflow-hidden rounded-xl border border-dashed border-slate-300 bg-slate-50 p-3">{imageUrl ? (
                // eslint-disable-next-line @next/next/no-img-element
                <img src={imageUrl} alt="Content media preview" className="max-h-72 w-full object-contain" />
              ) : videoUrl ? <iframe title="Content video preview" src={videoUrl} className="aspect-video w-full" /> : <span className="text-sm text-slate-400">Live preview</span>}</div>
            </div>
          )}
          {activeTab === "analogy" && (
            <div className="grid gap-4 md:grid-cols-2">
              {contentType === "lesson" ? <><label className="text-sm font-semibold">Ví dụ đời thường<textarea value={analogyVi} onChange={(event) => setAnalogyVi(event.target.value)} rows={6} className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2" /></label><label className="text-sm font-semibold">Everyday analogy<textarea value={analogyEn} onChange={(event) => setAnalogyEn(event.target.value)} rows={6} className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2" /></label></> : contentType === "entry" ? <div className="md:col-span-2 rounded-xl border border-slate-200 bg-slate-50 p-4 text-sm text-slate-600">Use the Advanced JSON tab for <strong>extraData</strong> fields.</div> : <><label className="text-sm font-semibold">Gợi ý tiếng Việt<textarea value={hintVi} onChange={(event) => setHintVi(event.target.value)} rows={5} className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2" /></label><label className="text-sm font-semibold">Phản hồi tiếng Việt<textarea value={feedbackVi} onChange={(event) => setFeedbackVi(event.target.value)} rows={5} className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2" /></label></>}
            </div>
          )}
          {activeTab === "blocks" && contentType === "lesson" && (
            <div className="space-y-4">
              <div className="flex flex-wrap gap-2">
                {(["heading", "paragraph", "callout", "image", "video", "interactive_scene", "game_block"] as ContentBlockJson["type"][]).map((type) => (
                  <button key={type} type="button" onClick={() => addBlock(type)} className="rounded-lg border border-slate-300 px-3 py-2 text-xs font-bold">
                    + {type}
                  </button>
                ))}
              </div>
              <label className="block text-sm font-semibold">
                Import DOCX draft
                <input type="file" accept=".docx,application/vnd.openxmlformats-officedocument.wordprocessingml.document" onChange={(event) => event.target.files?.[0] && void importDocx(event.target.files[0])} className="mt-1 block w-full text-sm" />
              </label>
              {gamePresets.length > 0 && (
                <div className="flex flex-wrap gap-2">
                  {gamePresets.map((preset) => (
                    <button key={preset.id} type="button" onClick={() => applyGamePreset(preset)} className="rounded-lg bg-violet-50 px-3 py-2 text-xs font-bold text-violet-700">
                      Template: {preset.nameVi}
                    </button>
                  ))}
                </div>
              )}
              <div className="space-y-3">
                {contentBlocks.map((block, index) => (
                  <article key={block.id ?? index} className="rounded-xl border border-slate-200 p-4">
                    <div className="flex items-center justify-between gap-3">
                      <strong className="text-sm">{index + 1}. {block.type}</strong>
                      <div className="flex gap-2">
                        <button type="button" disabled={index === 0} onClick={() => moveBlock(index, -1)} className="rounded border px-2 py-1 text-xs">Up</button>
                        <button type="button" disabled={index === contentBlocks.length - 1} onClick={() => moveBlock(index, 1)} className="rounded border px-2 py-1 text-xs">Down</button>
                        <button type="button" onClick={() => removeBlock(index)} className="rounded border border-red-200 px-2 py-1 text-xs text-red-700">Remove</button>
                      </div>
                    </div>
                    {(block.type === "heading" || block.type === "paragraph" || block.type === "callout") && (
                      <div className="mt-3 grid gap-3 md:grid-cols-2">
                        <textarea value={block.textVi ?? ""} onChange={(event) => setContentBlocks((current) => current.map((item, itemIndex) => itemIndex === index ? { ...item, textVi: event.target.value } : item))} placeholder="Tiếng Việt" rows={3} className="rounded-lg border border-slate-300 px-3 py-2 text-sm" />
                        <textarea value={block.textEn ?? ""} onChange={(event) => setContentBlocks((current) => current.map((item, itemIndex) => itemIndex === index ? { ...item, textEn: event.target.value } : item))} placeholder="English" rows={3} className="rounded-lg border border-slate-300 px-3 py-2 text-sm" />
                      </div>
                    )}
                  </article>
                ))}
                {contentBlocks.length === 0 && <p className="rounded-xl border border-dashed border-slate-300 p-6 text-center text-sm text-slate-500">No ordered blocks yet.</p>}
              </div>
            </div>
          )}
          {activeTab === "blocks" && contentType !== "lesson" && (
            <p className="text-sm text-slate-600">Ordered blocks are available for lessons.</p>
          )}
          {activeTab === "json" && (
            <div><div className="mb-2 flex justify-end"><button type="button" onClick={preset} className="rounded-lg border border-slate-200 px-3 py-2 text-xs font-bold">Load preset template</button></div><textarea value={jsonText} onChange={(event) => validateJson(event.target.value)} rows={14} spellCheck={false} className="w-full rounded-xl border border-slate-300 bg-slate-950 p-4 font-mono text-sm text-slate-100" />{jsonError && <p className="mt-2 text-sm text-red-600">{jsonError}</p>}</div>
          )}
        </div>
        <div className="flex flex-wrap items-center gap-3 border-t border-slate-200 px-5 py-4">
          <button type="submit" disabled={busy} className="rounded-lg border border-slate-300 px-4 py-2.5 text-sm font-bold">Lưu bản nháp / Save draft</button>
          {canPublish && <button type="button" disabled={busy} onClick={(event) => save(event, true)} className="rounded-lg bg-violet-600 px-4 py-2.5 text-sm font-bold text-white">Xuất bản / Publish</button>}
          {draftId && canPublish && <button type="button" disabled={busy} onClick={togglePublished} className="rounded-lg border border-violet-300 px-4 py-2.5 text-sm font-bold text-violet-700">{isPublished ? "Bỏ xuất bản / Unpublish" : "Xuất bản / Publish"}</button>}
          {message && <p role="status" className="text-sm text-slate-600">{message}</p>}
        </div>
      </form>
    </section>
  );
}
