"use client";

import { useEffect, useState } from "react";
import { useApp } from "@/components/providers/AppProvider";
import { hasPermission } from "@/lib/auth";
import { apiRequest, getApiBaseUrl } from "@/lib/api-client";
import type { AssessmentAggregateDto, TopicDto } from "@/types/chemlens";

export default function AnalyticsPage() {
  const { role, user, language } = useApp();
  const [topics, setTopics] = useState<TopicDto[]>([]);
  const [aggregates, setAggregates] = useState<AssessmentAggregateDto[]>([]);
  const [topicId, setTopicId] = useState("");
  const [lessonId, setLessonId] = useState("");
  const [provisionedByUserId, setProvisionedByUserId] = useState("");
  const [loading, setLoading] = useState(true);

  const canViewSkkn =
    role === "Teacher" ||
    role === "Admin" ||
    Boolean(user && hasPermission(user, "analytics.view_skkn"));
  const canExport =
    role === "Admin" ||
    Boolean(user && hasPermission(user, "analytics.export_csv"));

  useEffect(() => {
    void apiRequest<TopicDto[]>("/api/topics", { token: user?.accessToken }).then((response) => {
      setTopics(response.data ?? []);
    });
  }, [user?.accessToken]);

  useEffect(() => {
    queueMicrotask(() => setLoading(true));
    const params = new URLSearchParams();
    if (topicId) params.set("topicId", topicId);
    if (lessonId) params.set("lessonId", lessonId);
    if (canViewSkkn && provisionedByUserId) params.set("provisionedByUserId", provisionedByUserId);

    const path = canViewSkkn
      ? `/api/analytics/skkn-summary${params.size ? `?${params.toString()}` : ""}`
      : "/api/analytics/public-overview";

    void apiRequest<Array<{ stage?: string; assessmentStage?: string; attemptCount?: number; count?: number; averageScore?: number; averageCorrectRate?: number }>>(path, { token: user?.accessToken }).then((response) => {
      setAggregates((response.data ?? []).map((row) => ({
        stage: (row.stage ?? row.assessmentStage) === "pre_test" ? "pre_test" : "post_test",
        attemptCount: row.attemptCount ?? row.count ?? 0,
        averageScore: row.averageScore ?? 0,
        averageCorrectRate: row.averageCorrectRate ?? 0,
      })));
      setLoading(false);
    });
  }, [topicId, lessonId, provisionedByUserId, canViewSkkn, user?.accessToken]);

  async function exportCsv(type: "attempts" | "surveys") {
    const url = `${getApiBaseUrl()}/api/analytics/export-csv?type=${type}`;
    const response = await fetch(url, {
      headers: user?.accessToken ? { Authorization: `Bearer ${user.accessToken}` } : {},
    });
    if (!response.ok) return;
    const bytes = await response.arrayBuffer();
    let blobBytes = new Uint8Array(bytes);
    const bom = [0xef, 0xbb, 0xbf];
    if (!(blobBytes[0] === bom[0] && blobBytes[1] === bom[1] && blobBytes[2] === bom[2])) {
      blobBytes = new Uint8Array([...bom, ...blobBytes]);
    }
    const urlObject = URL.createObjectURL(new Blob([blobBytes], { type: "text/csv;charset=utf-8" }));
    const link = document.createElement("a");
    link.href = urlObject;
    link.download = `${type}.csv`;
    link.click();
    URL.revokeObjectURL(urlObject);
  }

  const preTest = aggregates.find((row) => row.stage === "pre_test");
  const postTest = aggregates.find((row) => row.stage === "post_test");

  return (
    <section className="mx-auto max-w-7xl px-4 py-10 lg:px-6">
      <p className="text-sm font-bold uppercase tracking-[0.18em] text-violet-700">Sáng kiến kinh nghiệm / SKKN</p>
      <h1 className="mt-2 text-3xl font-bold">{language === "en" ? "Analytics" : "Phân tích & chỉ số"}</h1>

      {canViewSkkn && (
        <div className="mt-6 grid gap-3 rounded-2xl border border-slate-200 bg-white p-4 sm:grid-cols-2 lg:grid-cols-4">
          <label className="text-sm font-semibold">Topic / Chủ đề
            <select value={topicId} onChange={(event) => { setTopicId(event.target.value); setLessonId(""); }} className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2">
              <option value="">Tất cả / All</option>
              {topics.map((topic) => <option key={topic.id} value={topic.id}>{topic.titleVi} / {topic.titleEn}</option>)}
            </select>
          </label>
          <label className="text-sm font-semibold">Lesson ID
            <input value={lessonId} onChange={(event) => setLessonId(event.target.value)} type="number" placeholder="Optional" className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2" />
          </label>
          <label className="text-sm font-semibold">Provisioned by user ID
            <input value={provisionedByUserId} onChange={(event) => setProvisionedByUserId(event.target.value)} type="number" placeholder="Optional" className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2" />
          </label>
          <div className="flex items-end gap-2">
            {canExport && (
              <>
                <button type="button" onClick={() => exportCsv("attempts")} className="rounded-lg bg-violet-600 px-3 py-2 text-xs font-bold text-white">Attempts CSV</button>
                <button type="button" onClick={() => exportCsv("surveys")} className="rounded-lg border border-slate-300 px-3 py-2 text-xs font-bold">Surveys CSV</button>
              </>
            )}
          </div>
        </div>
      )}

      {loading ? <p className="mt-6 text-slate-500">Đang tải / Loading...</p> : (
        <div className="mt-6 grid gap-4 md:grid-cols-2">
          {[
            { label: "Pre-test", vi: "Trước học", row: preTest },
            { label: "Post-test", vi: "Sau học", row: postTest },
          ].map((item) => (
            <div key={item.label} className="rounded-2xl border border-slate-200 bg-white p-5">
              <p className="text-xs font-bold uppercase text-slate-400">{item.vi} / {item.label}</p>
              <div className="mt-4 grid grid-cols-3 gap-3">
                <div><span className="text-xs text-slate-500">Attempts</span><strong className="block text-2xl">{item.row?.attemptCount ?? 0}</strong></div>
                <div><span className="text-xs text-slate-500">Average</span><strong className="block text-2xl">{item.row?.averageScore ?? 0}</strong></div>
                <div><span className="text-xs text-slate-500">Correct rate</span><strong className="block text-2xl">{Math.round((item.row?.averageCorrectRate ?? 0) * 100)}%</strong></div>
              </div>
            </div>
          ))}
        </div>
      )}
    </section>
  );
}
