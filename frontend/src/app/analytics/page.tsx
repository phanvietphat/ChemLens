"use client";

import { useEffect, useState } from "react";
import { useApp } from "@/components/providers/AppProvider";
import { hasPermission } from "@/lib/auth";
import { apiRequest, getApiBaseUrl } from "@/lib/api-client";
import type {
  AssessmentAggregateDto,
  AssessmentBatchDto,
  LearningInteractionMetricDto,
  SkknSummaryDto,
  TopicDto,
} from "@/types/chemlens";

export default function AnalyticsPage() {
  const { role, user, language } = useApp();
  const [topics, setTopics] = useState<TopicDto[]>([]);
  const [aggregates, setAggregates] = useState<AssessmentAggregateDto[]>([]);
  const [batches, setBatches] = useState<AssessmentBatchDto[]>([]);
  const [interactions, setInteractions] = useState<LearningInteractionMetricDto[]>([]);
  const [interactionCount, setInteractionCount] = useState(0);
  const [topicId, setTopicId] = useState("");
  const [lessonId, setLessonId] = useState("");
  const [batchId, setBatchId] = useState("");
  const [provisionedByUserId, setProvisionedByUserId] = useState("");
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");
  const [exportError, setExportError] = useState("");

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
    if (!canViewSkkn || !user) return;
    void apiRequest<AssessmentBatchDto[]>("/api/batches", { token: user.accessToken }).then((response) => {
      if (response.success) setBatches(response.data ?? []);
    });
  }, [canViewSkkn, user]);

  useEffect(() => {
    queueMicrotask(() => setLoading(true));
    const params = new URLSearchParams();
    if (topicId) params.set("topicId", topicId);
    if (lessonId) params.set("lessonId", lessonId);
    if (canViewSkkn && batchId) params.set("batchId", batchId);
    if (canViewSkkn && provisionedByUserId) params.set("provisionedByUserId", provisionedByUserId);

    const path = canViewSkkn
      ? `/api/analytics/skkn-summary${params.size ? `?${params.toString()}` : ""}`
      : "/api/analytics/public-overview";

    void apiRequest<SkknSummaryDto | AssessmentAggregateDto[]>(path, { token: user?.accessToken }).then((response) => {
      if (!response.success) {
        setError(response.message ?? "Không thể tải dữ liệu phân tích.");
        setAggregates([]);
        setInteractions([]);
        setInteractionCount(0);
        setLoading(false);
        return;
      }
      setError("");
      const payload = response.data;
      const rows = Array.isArray(payload)
        ? payload
        : payload?.assessments ?? [];
      setAggregates(rows.map((row) => {
        const aggregate = row as AssessmentAggregateDto & {
          stage?: "pre_test" | "post_test";
          assessmentStage?: "pre_test" | "post_test";
          count?: number;
        };
        return {
          stage: (aggregate.stage ?? aggregate.assessmentStage) === "pre_test" ? "pre_test" : "post_test",
          attemptCount: aggregate.attemptCount ?? aggregate.count ?? 0,
          averageScore: aggregate.averageScore ?? 0,
          averageCorrectRate: aggregate.averageCorrectRate ?? 0,
        };
      }));
      if (!Array.isArray(payload)) {
        setInteractionCount(payload?.interactionCount ?? 0);
        setInteractions(payload?.learningInteractions ?? []);
      } else {
        setInteractionCount(0);
        setInteractions([]);
      }
      setLoading(false);
    });
  }, [topicId, lessonId, batchId, provisionedByUserId, canViewSkkn, user?.accessToken]);

  async function exportCsv(type: "attempts" | "surveys") {
    setExportError("");
    const url = `${getApiBaseUrl()}/api/analytics/export-csv?type=${type}`;
    try {
      const response = await fetch(url, {
        headers: user?.accessToken ? { Authorization: `Bearer ${user.accessToken}` } : {},
      });
      if (!response.ok) {
        setExportError("Không thể tải CSV / CSV export failed.");
        return;
      }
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
      document.body.appendChild(link);
      link.click();
      link.remove();
      URL.revokeObjectURL(urlObject);
    } catch {
      setExportError("Không thể tải CSV / CSV export failed.");
    }
  }

  const preTest = aggregates.find((row) => row.stage === "pre_test");
  const postTest = aggregates.find((row) => row.stage === "post_test");
  const scoreGain = (postTest?.averageScore ?? 0) - (preTest?.averageScore ?? 0);
  const correctRateGain = (postTest?.averageCorrectRate ?? 0) - (preTest?.averageCorrectRate ?? 0);

  return (
    <section className="mx-auto max-w-7xl px-4 py-8 sm:py-10 lg:px-6">
      <p className="text-sm font-bold uppercase tracking-[0.18em] text-violet-700">Sáng kiến kinh nghiệm / SKKN</p>
      <h1 className="mt-2 text-2xl font-bold sm:text-3xl">{language === "en" ? "Analytics" : "Phân tích & chỉ số"}</h1>

      {canViewSkkn && (
        <div className="mt-6 grid gap-3 rounded-2xl border border-slate-200 bg-white p-4 sm:grid-cols-2 lg:grid-cols-5">
          <label className="text-sm font-semibold">Topic / Chủ đề
            <select value={topicId} onChange={(event) => { setTopicId(event.target.value); setLessonId(""); }} className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2">
              <option value="">Tất cả / All</option>
              {topics.map((topic) => <option key={topic.id} value={topic.id}>{topic.titleVi} / {topic.titleEn}</option>)}
            </select>
          </label>
          <label className="text-sm font-semibold">Lesson ID
            <input value={lessonId} onChange={(event) => setLessonId(event.target.value)} type="number" placeholder="Optional" className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2" />
          </label>
          <label className="text-sm font-semibold">Batch / Lô
            <select value={batchId} onChange={(event) => setBatchId(event.target.value)} className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2">
              <option value="">Tất cả / All</option>
              {batches.map((batch) => <option key={batch.id} value={batch.id}>{batch.name}</option>)}
            </select>
          </label>
          <label className="text-sm font-semibold">Provisioned by user ID
            <input value={provisionedByUserId} onChange={(event) => setProvisionedByUserId(event.target.value)} type="number" placeholder="Optional" className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2" />
          </label>
          <div className="flex flex-wrap items-end gap-2 sm:col-span-2 lg:col-span-1">
            {canExport && (
              <>
                <button type="button" onClick={() => exportCsv("attempts")} className="rounded-lg bg-violet-600 px-3 py-2 text-xs font-bold text-white">Attempts CSV</button>
                <button type="button" onClick={() => exportCsv("surveys")} className="rounded-lg border border-slate-300 px-3 py-2 text-xs font-bold">Surveys CSV</button>
              </>
            )}
          </div>
        </div>
      )}

      {(error || exportError) && (
        <p role="alert" className="mt-5 rounded-xl border border-red-200 bg-red-50 p-3 text-sm text-red-700">
          {error || exportError}
        </p>
      )}

      {loading ? <p className="mt-6 text-slate-500">Đang tải / Loading...</p> : (
        <div className="mt-6 grid gap-4 md:grid-cols-2">
          {[
            { label: "Pre-test", vi: "Trước học", row: preTest },
            { label: "Post-test", vi: "Sau học", row: postTest },
          ].map((item) => (
            <article key={item.label} className="rounded-2xl border border-slate-200 bg-white p-5">
              <p className="text-xs font-bold uppercase text-slate-400">{item.vi} / {item.label}</p>
              <div className="mt-4 grid grid-cols-1 gap-3 sm:grid-cols-3">
                <div className="rounded-xl bg-slate-50 p-3"><span className="text-xs text-slate-500">Attempts</span><strong className="mt-1 block text-2xl">{item.row?.attemptCount ?? 0}</strong></div>
                <div className="rounded-xl bg-slate-50 p-3"><span className="text-xs text-slate-500">Average</span><strong className="mt-1 block text-2xl">{(item.row?.averageScore ?? 0).toFixed(2)}</strong></div>
                <div className="rounded-xl bg-slate-50 p-3"><span className="text-xs text-slate-500">Correct rate</span><strong className="mt-1 block text-2xl">{Math.round((item.row?.averageCorrectRate ?? 0) * 100)}%</strong></div>
              </div>
            </article>
          ))}
        </div>
      )}

      {!loading && canViewSkkn && (
        <div className="mt-4 grid gap-4 md:grid-cols-2">
          <article className="rounded-2xl border border-emerald-200 bg-emerald-50 p-5">
            <p className="text-xs font-bold uppercase text-emerald-700">Pre-test → Post-test</p>
            <div className="mt-3 grid grid-cols-2 gap-3">
              <div><span className="text-xs text-emerald-700">Điểm tăng / Score gain</span><strong className="mt-1 block text-2xl">{scoreGain >= 0 ? "+" : ""}{scoreGain.toFixed(2)}</strong></div>
              <div><span className="text-xs text-emerald-700">Tỷ lệ đúng / Correct gain</span><strong className="mt-1 block text-2xl">{correctRateGain >= 0 ? "+" : ""}{Math.round(correctRateGain * 100)}%</strong></div>
            </div>
          </article>
          <article className="rounded-2xl border border-sky-200 bg-sky-50 p-5">
            <p className="text-xs font-bold uppercase text-sky-700">Learning interaction telemetry</p>
            <strong className="mt-2 block text-3xl">{interactionCount}</strong>
            {interactions.length > 0 ? (
              <div className="mt-3 flex flex-wrap gap-2">
                {interactions.map((metric) => (
                  <span key={metric.interactionType} className="rounded-full bg-white px-3 py-1 text-xs font-semibold text-sky-800">
                    {metric.interactionType}: {metric.count}
                  </span>
                ))}
              </div>
            ) : <p className="mt-2 text-sm text-sky-800">Tổng tương tác trong phạm vi hiện tại / Interactions in the current scope.</p>}
          </article>
        </div>
      )}
    </section>
  );
}
