"use client";

import { FormEvent, useEffect, useMemo, useState } from "react";
import { useApp } from "@/components/providers/AppProvider";
import { ConfirmDeleteModal } from "@/components/common/ConfirmDeleteModal";
import { CrudModal } from "@/components/common/CrudModal";
import { hasPermission } from "@/lib/auth";
import { apiRequest } from "@/lib/api-client";
import type { TopicDto } from "@/types/chemlens";

export default function DashboardTopicsPage() {
  const { user, role } = useApp();
  const [topics, setTopics] = useState<TopicDto[]>([]);
  const [editing, setEditing] = useState<TopicDto | null>(null);
  const [modalOpen, setModalOpen] = useState(false);
  const [deleteTarget, setDeleteTarget] = useState<TopicDto | null>(null);
  const [search, setSearch] = useState("");
  const [publishedFilter, setPublishedFilter] = useState<"all" | "published" | "draft">("all");
  const [dirty, setDirty] = useState(false);
  const [busy, setBusy] = useState(false);
  const [message, setMessage] = useState("");

  const canWrite = role === "Admin" || role === "Teacher" || Boolean(user && hasPermission(user, "content.write"));
  const canPublish = role === "Admin" || Boolean(user && hasPermission(user, "content.publish"));
  const canDelete = role === "Admin" || Boolean(user && hasPermission(user, "content.delete"));

  async function load() {
    const response = await apiRequest<TopicDto[]>("/api/teaching/topics", { token: user?.accessToken });
    if (response.success) setTopics(response.data ?? []);
  }

  useEffect(() => {
    if (!user) return;
    void apiRequest<TopicDto[]>("/api/teaching/topics", { token: user.accessToken }).then((response) => {
      if (response.success) setTopics(response.data ?? []);
    });
  }, [user]);

  const visibleTopics = useMemo(() => {
    const query = search.trim().toLowerCase();
    return topics.filter((topic) => {
      const matchesSearch = !query || `${topic.titleVi} ${topic.titleEn} ${topic.slug}`.toLowerCase().includes(query);
      const matchesPublished = publishedFilter === "all"
        || (publishedFilter === "published" ? topic.isPublished : !topic.isPublished);
      return matchesSearch && matchesPublished;
    });
  }, [publishedFilter, search, topics]);

  function openCreate() {
    setEditing(null);
    setDirty(false);
    setModalOpen(true);
  }

  function openEdit(topic: TopicDto) {
    setEditing(topic);
    setDirty(false);
    setModalOpen(true);
  }

  async function save(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const form = new FormData(event.currentTarget);
    const body = {
      titleVi: String(form.get("titleVi") ?? ""),
      titleEn: String(form.get("titleEn") ?? ""),
      slug: String(form.get("slug") ?? "") || null,
      grade: Number(form.get("grade")),
      summaryVi: String(form.get("summaryVi") ?? "") || null,
      summaryEn: String(form.get("summaryEn") ?? "") || null,
      isPublished: form.get("isPublished") === "on",
    };
    setBusy(true);
    const response = await apiRequest(editing ? `/api/teaching/topics/${editing.id}` : "/api/teaching/topics", {
      method: editing ? "PUT" : "POST",
      token: user?.accessToken,
      body,
    });
    setBusy(false);
    setMessage(response.success ? "Đã lưu / Saved." : response.message ?? "Không thể lưu.");
    if (response.success) {
      setDirty(false);
      setModalOpen(false);
      await load();
    }
  }

  async function togglePublished(topic: TopicDto) {
    const response = await apiRequest(`/api/teaching/topic/${topic.id}/publish?isPublished=${!topic.isPublished}`, {
      method: "PATCH",
      token: user?.accessToken,
    });
    if (response.success) await load();
  }

  async function remove() {
    if (!deleteTarget) return;
    setBusy(true);
    const response = await apiRequest(`/api/teaching/topics/${deleteTarget.id}`, {
      method: "DELETE",
      token: user?.accessToken,
    });
    setBusy(false);
    if (response.success) {
      setDeleteTarget(null);
      await load();
    }
  }

  return (
    <section className="mx-auto max-w-6xl px-4 py-10 md:px-8">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <h1 className="text-3xl font-bold">Chủ đề / Topics</h1>
        {canWrite && <button type="button" onClick={openCreate} className="rounded-lg bg-emerald-600 px-4 py-2 font-bold text-white">Tạo chủ đề / Create</button>}
      </div>
      {message && <p className="mt-3 text-sm text-emerald-700">{message}</p>}
      <div className="mt-6 flex flex-wrap gap-3">
        <input value={search} onChange={(event) => setSearch(event.target.value)} placeholder="Tìm kiếm / Search" className="rounded-lg border px-3 py-2" />
        <select value={publishedFilter} onChange={(event) => setPublishedFilter(event.target.value as typeof publishedFilter)} className="rounded-lg border px-3 py-2">
          <option value="all">Tất cả / All</option>
          <option value="published">Đã xuất bản / Published</option>
          <option value="draft">Bản nháp / Draft</option>
        </select>
      </div>
      <div className="mt-4 overflow-x-auto rounded-2xl border bg-white">
        <table className="w-full text-left text-sm">
          <thead><tr className="border-b text-slate-500"><th className="p-3">Chủ đề / Topic</th><th>Lớp / Grade</th><th>Trạng thái / Status</th><th className="p-3">Thao tác / Actions</th></tr></thead>
          <tbody>{visibleTopics.map((topic) => (
            <tr key={topic.id} className="border-b last:border-0">
              <td className="p-3 font-semibold">{topic.titleVi}<div className="text-xs text-slate-500">{topic.titleEn}</div></td>
              <td>{topic.grade}</td>
              <td><span className={`rounded-full px-2 py-1 text-xs font-bold ${topic.isPublished ? "bg-emerald-100 text-emerald-700" : "bg-slate-100 text-slate-600"}`}>{topic.isPublished ? "Published" : "Draft"}</span></td>
              <td className="p-3"><div className="flex gap-2">
                {canWrite && <button type="button" onClick={() => openEdit(topic)} className="rounded border px-2 py-1">Sửa / Edit</button>}
                {canPublish && <button type="button" onClick={() => void togglePublished(topic)} className="rounded border px-2 py-1">{topic.isPublished ? "Ẩn / Unpublish" : "Xuất bản / Publish"}</button>}
                {canDelete && <button type="button" onClick={() => setDeleteTarget(topic)} className="rounded border border-red-200 px-2 py-1 text-red-600">Xóa / Delete</button>}
              </div></td>
            </tr>
          ))}</tbody>
        </table>
        {visibleTopics.length === 0 && <p className="p-5 text-sm text-slate-500">Không có kết quả / No results.</p>}
      </div>

      <CrudModal open={modalOpen} title={editing ? "Sửa chủ đề / Edit topic" : "Tạo chủ đề / Create topic"} dirty={dirty} onClose={() => setModalOpen(false)}>
        <form onSubmit={save} onChange={() => setDirty(true)} className="grid gap-3 md:grid-cols-2">
          <input name="titleVi" defaultValue={editing?.titleVi} required placeholder="Tên tiếng Việt" className="rounded-lg border px-3 py-2" />
          <input name="titleEn" defaultValue={editing?.titleEn} required placeholder="English title" className="rounded-lg border px-3 py-2" />
          <input name="slug" defaultValue={editing?.slug} placeholder="slug" className="rounded-lg border px-3 py-2" />
          <input name="grade" type="number" min={1} max={12} defaultValue={editing?.grade ?? 11} required className="rounded-lg border px-3 py-2" />
          <textarea name="summaryVi" defaultValue={editing?.summaryVi ?? ""} placeholder="Tóm tắt VI" className="rounded-lg border px-3 py-2" />
          <textarea name="summaryEn" defaultValue={editing?.summaryEn ?? ""} placeholder="Summary EN" className="rounded-lg border px-3 py-2" />
          <label className="flex items-center gap-2 text-sm"><input name="isPublished" type="checkbox" defaultChecked={editing?.isPublished} /> Xuất bản / Published</label>
          <div className="flex justify-end gap-2 md:col-span-2">
            <button type="button" onClick={() => setModalOpen(false)} className="rounded-lg border px-4 py-2">Hủy / Cancel</button>
            <button disabled={busy} className="rounded-lg bg-emerald-600 px-4 py-2 font-semibold text-white disabled:opacity-50">{editing ? "Cập nhật / Update" : "Tạo / Create"}</button>
          </div>
        </form>
      </CrudModal>

      <ConfirmDeleteModal open={Boolean(deleteTarget)} name={deleteTarget?.titleVi ?? ""} busy={busy} onClose={() => setDeleteTarget(null)} onConfirm={remove} />
    </section>
  );
}
