"use client";

import { SyntheticEvent, useEffect, useState } from "react";
import { useApp } from "@/components/providers/AppProvider";
import { hasPermission } from "@/lib/auth";
import { apiRequest } from "@/lib/api-client";
import type { TopicDto } from "@/types/chemlens";

type EditorTab = "basic" | "media" | "analogy" | "json";

export default function TeachingPage() {
  const { role, user } = useApp();
  const [activeTab, setActiveTab] = useState<EditorTab>("basic");
  const [topics, setTopics] = useState<TopicDto[]>([]);
  const [jsonText, setJsonText] = useState("{}");
  const [jsonError, setJsonError] = useState("");
  const [message, setMessage] = useState("");
  const [busy, setBusy] = useState(false);
  const [topicId, setTopicId] = useState("");
  const [titleVi, setTitleVi] = useState("");
  const [titleEn, setTitleEn] = useState("");
  const [summaryVi, setSummaryVi] = useState("");
  const [summaryEn, setSummaryEn] = useState("");
  const [grade, setGrade] = useState(process.env.NEXT_PUBLIC_DEFAULT_GRADE ?? "11");
  const [imageUrl, setImageUrl] = useState("");
  const [videoUrl, setVideoUrl] = useState("");
  const [analogyVi, setAnalogyVi] = useState("");
  const [analogyEn, setAnalogyEn] = useState("");

  const allowed =
    role === "Teacher" ||
    role === "Admin" ||
    Boolean(user && hasPermission(user, "content.write"));
  const canPublish =
    role === "Admin" ||
    Boolean(user && hasPermission(user, "content.publish"));

  useEffect(() => {
    if (!allowed) return;
    void apiRequest<TopicDto[]>("/api/topics", { token: user?.accessToken }).then((response) => {
      setTopics(response.data ?? []);
    });
  }, [allowed, user?.accessToken]);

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
    setJsonText(JSON.stringify({
      visualScene: {
        sceneType: "before_after_reaction",
        moleculeFormula: "C2H4",
        highlightBond: "C=C",
        highlightColor: "#f59e0b",
        states: []
      }
    }, null, 2));
    setJsonError("");
  }

  async function save(event: SyntheticEvent, isPublished: boolean) {
    event.preventDefault();
    if (!topicId) {
      setMessage("Chọn chủ đề / Select a topic.");
      return;
    }
    if (jsonError) return;
    setBusy(true);
    setMessage("");
    let extraJson: Record<string, unknown> = {};
    try {
      extraJson = JSON.parse(jsonText) as Record<string, unknown>;
    } catch {
      setJsonError("JSON không hợp lệ / Invalid JSON.");
      setBusy(false);
      return;
    }

    const media = imageUrl || videoUrl
      ? { imageUrl: imageUrl || null, videoEmbedUrl: videoUrl || null }
      : null;
    const analogy = analogyVi || analogyEn
      ? { analogyVi: analogyVi || null, analogyEn: analogyEn || null }
      : null;

    const response = await apiRequest("/api/teaching/lessons", {
      method: "POST",
      token: user?.accessToken,
      body: {
        topicId: Number(topicId),
        titleVi,
        titleEn,
        slug: null,
        grade: Number(grade),
        summaryVi: summaryVi || null,
        summaryEn: summaryEn || null,
        analogy,
        media,
        visualScene: extraJson.visualScene ?? null,
        steps: extraJson.steps ?? null,
        isPublished,
      },
    });
    setMessage(response.success
      ? isPublished ? "Đã xuất bản / Published." : "Đã lưu bản nháp / Draft saved."
      : response.message ?? "Không thể lưu.");
    setBusy(false);
  }

  if (!allowed) {
    return (
      <section className="mx-auto max-w-3xl px-4 py-12">
        <div className="rounded-2xl border border-amber-200 bg-amber-50 p-6">
          <h1 className="text-xl font-bold">Không có quyền truy cập / Access restricted</h1>
          <p className="mt-2 text-slate-600">Cần quyền nội dung hoặc vai trò Teacher / Admin.</p>
        </div>
      </section>
    );
  }

  const tabs: Array<{ id: EditorTab; label: string }> = [
    { id: "basic", label: "1. Basic Core" },
    { id: "media", label: "2. Media" },
    { id: "analogy", label: "3. Analogy & Extra" },
    { id: "json", label: "4. Advanced JSON" },
  ];

  return (
    <section className="mx-auto max-w-6xl px-4 py-10">
      <p className="text-sm font-bold uppercase tracking-[0.18em] text-violet-700">Teaching studio</p>
      <h1 className="mt-2 text-3xl font-bold">Xưởng biên soạn / Authoring studio</h1>
      <form onSubmit={(event) => save(event, false)} className="mt-6 overflow-hidden rounded-2xl border border-slate-200 bg-white">
        <div className="flex overflow-x-auto border-b border-slate-200 px-3">
          {tabs.map((tab) => (
            <button key={tab.id} type="button" onClick={() => setActiveTab(tab.id)} className={`min-w-max px-4 py-3 text-sm font-bold ${activeTab === tab.id ? "border-b-2 border-violet-600 text-violet-700" : "text-slate-500"}`}>
              {tab.label}
            </button>
          ))}
        </div>

        <div className="p-5">
          {activeTab === "basic" && (
            <div className="grid gap-4 md:grid-cols-2">
              <label className="text-sm font-semibold">Chủ đề / Topic<select value={topicId} onChange={(event) => setTopicId(event.target.value)} required className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2"><option value="">Chọn / Select</option>{topics.map((topic) => <option key={topic.id} value={topic.id}>{topic.titleVi} / {topic.titleEn}</option>)}</select></label>
              <label className="text-sm font-semibold">Lớp / Grade<input value={grade} onChange={(event) => setGrade(event.target.value)} type="number" min="1" max="12" className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2" /></label>
              <label className="text-sm font-semibold">Tiêu đề tiếng Việt<input value={titleVi} onChange={(event) => setTitleVi(event.target.value)} required className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2" /></label>
              <label className="text-sm font-semibold">English title<input value={titleEn} onChange={(event) => setTitleEn(event.target.value)} required className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2" /></label>
              <label className="text-sm font-semibold">Tóm tắt Việt<textarea value={summaryVi} onChange={(event) => setSummaryVi(event.target.value)} rows={3} className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2" /></label>
              <label className="text-sm font-semibold">English summary<textarea value={summaryEn} onChange={(event) => setSummaryEn(event.target.value)} rows={3} className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2" /></label>
            </div>
          )}
          {activeTab === "media" && (
            <div className="grid gap-5 md:grid-cols-2">
              <div className="space-y-4">
                <label className="block text-sm font-semibold">Image URL<input value={imageUrl} onChange={(event) => setImageUrl(event.target.value)} className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2" /></label>
                <label className="block text-sm font-semibold">Video embed URL<input value={videoUrl} onChange={(event) => setVideoUrl(event.target.value)} className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2" /></label>
              </div>
              <div className="grid min-h-48 place-items-center overflow-hidden rounded-xl border border-dashed border-slate-300 bg-slate-50 p-3">
                {imageUrl ? (
                  // eslint-disable-next-line @next/next/no-img-element
                  <img src={imageUrl} alt="Lesson media preview" className="max-h-72 w-full object-contain" />
                ) : videoUrl ? <iframe title="Lesson video preview" src={videoUrl} className="aspect-video w-full" /> : <span className="text-sm text-slate-400">Live preview</span>}
              </div>
            </div>
          )}
          {activeTab === "analogy" && (
            <div className="grid gap-4 md:grid-cols-2">
              <label className="text-sm font-semibold">Ví dụ đời thường<textarea value={analogyVi} onChange={(event) => setAnalogyVi(event.target.value)} rows={6} className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2" /></label>
              <label className="text-sm font-semibold">Everyday analogy<textarea value={analogyEn} onChange={(event) => setAnalogyEn(event.target.value)} rows={6} className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2" /></label>
            </div>
          )}
          {activeTab === "json" && (
            <div>
              <div className="mb-2 flex justify-end"><button type="button" onClick={preset} className="rounded-lg border border-slate-200 px-3 py-2 text-xs font-bold">Use visual scene preset</button></div>
              <textarea value={jsonText} onChange={(event) => validateJson(event.target.value)} rows={14} spellCheck={false} className="w-full rounded-xl border border-slate-300 bg-slate-950 p-4 font-mono text-sm text-slate-100" />
              {jsonError && <p className="mt-2 text-sm text-red-600">{jsonError}</p>}
            </div>
          )}
        </div>
        <div className="flex flex-wrap items-center gap-3 border-t border-slate-200 px-5 py-4">
          <button type="submit" disabled={busy} className="rounded-lg border border-slate-300 px-4 py-2.5 text-sm font-bold">Lưu bản nháp / Save draft</button>
          {canPublish && <button type="button" disabled={busy} onClick={(event) => save(event, true)} className="rounded-lg bg-violet-600 px-4 py-2.5 text-sm font-bold text-white">Xuất bản / Publish</button>}
          {message && <p role="status" className="text-sm text-slate-600">{message}</p>}
        </div>
      </form>
    </section>
  );
}
