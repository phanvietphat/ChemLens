"use client";

import { FormEvent, useEffect, useMemo, useState } from "react";
import { useApp } from "@/components/providers/AppProvider";
import { ConfirmDeleteModal } from "@/components/common/ConfirmDeleteModal";
import { CrudModal } from "@/components/common/CrudModal";
import { apiRequest } from "@/lib/api-client";

type EntryTypeDefinition = {
  id: number;
  key: string;
  labelVi: string;
  labelEn: string;
  icon?: string | null;
  color?: string | null;
  schemaTemplateJson?: string | null;
  isActive: boolean;
  isPublished: boolean;
};

export default function EntryTypesPage() {
  const { user } = useApp();
  const [items, setItems] = useState<EntryTypeDefinition[]>([]);
  const [editing, setEditing] = useState<EntryTypeDefinition | null>(null);
  const [deleteTarget, setDeleteTarget] = useState<EntryTypeDefinition | null>(null);
  const [modalOpen, setModalOpen] = useState(false);
  const [dirty, setDirty] = useState(false);
  const [busy, setBusy] = useState(false);
  const [search, setSearch] = useState("");
  const [message, setMessage] = useState("");

  useEffect(() => {
    if (!user) return;
    void apiRequest<EntryTypeDefinition[]>("/api/entry-types?includeInactive=true", { token: user.accessToken }).then((response) => {
      if (response.success) setItems(response.data ?? []);
      else setMessage(response.message ?? "Không thể tải loại mục.");
    });
  }, [user]);

  async function load() {
    const response = await apiRequest<EntryTypeDefinition[]>("/api/entry-types?includeInactive=true", { token: user?.accessToken });
    if (response.success) setItems(response.data ?? []);
  }

  const visibleItems = useMemo(() => {
    const query = search.trim().toLowerCase();
    return items.filter((item) => !query || `${item.key} ${item.labelVi} ${item.labelEn}`.toLowerCase().includes(query));
  }, [items, search]);

  function openCreate() {
    setEditing(null);
    setDirty(false);
    setModalOpen(true);
  }

  function openEdit(item: EntryTypeDefinition) {
    setEditing(item);
    setDirty(false);
    setModalOpen(true);
  }

  async function save(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const form = new FormData(event.currentTarget);
    const body = {
      key: String(form.get("key") ?? ""),
      labelVi: String(form.get("labelVi") ?? ""),
      labelEn: String(form.get("labelEn") ?? ""),
      icon: String(form.get("icon") ?? "") || null,
      color: String(form.get("color") ?? "") || null,
      schemaTemplateJson: String(form.get("schemaTemplateJson") ?? "") || null,
      isActive: form.get("isActive") === "on",
      isPublished: form.get("isPublished") === "on",
    };
    setBusy(true);
    const response = await apiRequest(editing ? `/api/entry-types/${editing.id}` : "/api/entry-types", {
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

  async function remove() {
    if (!deleteTarget) return;
    setBusy(true);
    const response = await apiRequest(`/api/entry-types/${deleteTarget.id}`, { method: "DELETE", token: user?.accessToken });
    setBusy(false);
    if (response.success) {
      setDeleteTarget(null);
      await load();
    }
  }

  return (
    <section className="mx-auto max-w-6xl px-4 py-10 md:px-8">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <h1 className="text-3xl font-bold">Loại mục kiến thức / Entry Types</h1>
        <button type="button" onClick={openCreate} className="rounded-lg bg-emerald-600 px-4 py-2 font-bold text-white">Tạo loại / Create</button>
      </div>
      {message && <p className="mt-3 text-sm text-emerald-700">{message}</p>}
      <input value={search} onChange={(event) => setSearch(event.target.value)} placeholder="Tìm kiếm / Search" className="mt-6 rounded-lg border px-3 py-2" />
      <div className="mt-4 overflow-x-auto rounded-2xl border bg-white">
        <table className="w-full text-left text-sm">
          <thead><tr className="border-b text-slate-500"><th className="p-3">Loại / Type</th><th>Trạng thái / Status</th><th className="p-3">Thao tác / Actions</th></tr></thead>
          <tbody>{visibleItems.map((item) => (
            <tr key={item.id} className="border-b last:border-0">
              <td className="p-3"><div className="flex items-center gap-2"><span className="size-3 rounded-full" style={{ background: item.color ?? "#94a3b8" }} /><strong>{item.labelVi} / {item.labelEn}</strong></div><div className="text-xs text-slate-500">{item.key}</div></td>
              <td><div className="flex gap-2"><span className={`rounded-full px-2 py-1 text-xs font-bold ${item.isPublished ? "bg-emerald-100 text-emerald-700" : "bg-slate-100 text-slate-600"}`}>{item.isPublished ? "Published" : "Draft"}</span><span className="text-xs text-slate-500">{item.isActive ? "Active" : "Inactive"}</span></div></td>
              <td className="p-3"><div className="flex gap-2"><button type="button" onClick={() => openEdit(item)} className="rounded border px-2 py-1">Sửa / Edit</button><button type="button" onClick={() => setDeleteTarget(item)} className="rounded border border-red-200 px-2 py-1 text-red-600">Xóa / Delete</button></div></td>
            </tr>
          ))}</tbody>
        </table>
        {visibleItems.length === 0 && <p className="p-5 text-sm text-slate-500">Không có kết quả / No results.</p>}
      </div>

      <CrudModal open={modalOpen} title={editing ? "Sửa loại mục / Edit entry type" : "Tạo loại mục / Create entry type"} dirty={dirty} onClose={() => setModalOpen(false)}>
        <form onSubmit={save} onChange={() => setDirty(true)} className="grid gap-3 md:grid-cols-2">
          <input name="key" defaultValue={editing?.key} required placeholder="key" className="rounded border px-3 py-2" />
          <input name="labelVi" defaultValue={editing?.labelVi} required placeholder="Nhãn VI" className="rounded border px-3 py-2" />
          <input name="labelEn" defaultValue={editing?.labelEn} required placeholder="English label" className="rounded border px-3 py-2" />
          <div className="grid grid-cols-2 gap-2"><input name="icon" defaultValue={editing?.icon ?? ""} placeholder="Icon" className="rounded border px-3 py-2" /><input name="color" defaultValue={editing?.color ?? ""} placeholder="#hex" className="rounded border px-3 py-2" /></div>
          <textarea name="schemaTemplateJson" defaultValue={editing?.schemaTemplateJson ?? ""} placeholder="Schema template JSON" rows={5} className="rounded border px-3 py-2 md:col-span-2" />
          <label className="flex items-center gap-2 text-sm"><input name="isActive" type="checkbox" defaultChecked={editing?.isActive ?? true} /> Hoạt động / Active</label>
          <label className="flex items-center gap-2 text-sm"><input name="isPublished" type="checkbox" defaultChecked={editing?.isPublished} /> Xuất bản / Published</label>
          <div className="flex justify-end gap-2 md:col-span-2"><button type="button" onClick={() => setModalOpen(false)} className="rounded border px-4 py-2">Hủy / Cancel</button><button disabled={busy} className="rounded bg-emerald-600 px-4 py-2 font-semibold text-white disabled:opacity-50">{editing ? "Cập nhật / Update" : "Tạo / Create"}</button></div>
        </form>
      </CrudModal>
      <ConfirmDeleteModal open={Boolean(deleteTarget)} name={deleteTarget?.labelVi ?? ""} busy={busy} onClose={() => setDeleteTarget(null)} onConfirm={remove} />
    </section>
  );
}
