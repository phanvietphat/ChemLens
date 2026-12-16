"use client";

import { FormEvent, useEffect, useState } from "react";
import { useApp } from "@/components/providers/AppProvider";
import { hasPermission } from "@/lib/auth";
import { apiRequest } from "@/lib/api-client";
import type { AssessmentBatchDto, ProvisionStudentRequest } from "@/types/chemlens";

export default function ProvisionStudentsPage() {
  const { user } = useApp();
  const [batches, setBatches] = useState<AssessmentBatchDto[]>([]);
  const [selectedBatchId, setSelectedBatchId] = useState("");
  const [batchName, setBatchName] = useState("");
  const [message, setMessage] = useState("");
  const [busy, setBusy] = useState(false);

  useEffect(() => {
    if (!user || !hasPermission(user, "users.provision_student")) return;
    void apiRequest<AssessmentBatchDto[]>("/api/batches", { token: user.accessToken }).then((response) => {
      if (response.success) setBatches(response.data ?? []);
    });
  }, [user]);

  async function createBatch(event: FormEvent) {
    event.preventDefault();
    const name = batchName.trim();
    if (!name) return;
    const response = await apiRequest<AssessmentBatchDto>("/api/batches", {
      method: "POST",
      token: user?.accessToken,
      body: {
      name,
        grade: Number(process.env.NEXT_PUBLIC_DEFAULT_GRADE ?? 11),
        isActive: true,
      },
    });
    if (response.success && response.data) {
      setBatches((current) => [response.data!, ...current]);
      setSelectedBatchId(String(response.data.id));
      setBatchName("");
      setMessage("Đã tạo lô / Batch created.");
    } else {
      setMessage(response.message ?? "Không thể tạo lô.");
    }
  }

  async function provision(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setBusy(true);
    setMessage("");
    const form = new FormData(event.currentTarget);
    const body: ProvisionStudentRequest = {
      username: String(form.get("username") ?? ""),
      email: String(form.get("email") ?? ""),
      password: String(form.get("password") ?? ""),
      fullName: String(form.get("fullName") ?? "") || null,
      studentCode: String(form.get("studentCode") ?? "") || null,
      grade: Number(form.get("grade") ?? process.env.NEXT_PUBLIC_DEFAULT_GRADE ?? 11),
      batchId: selectedBatchId ? Number(selectedBatchId) : null,
    };
    const response = await apiRequest("/api/provisioning/students", {
      method: "POST",
      token: user?.accessToken,
      body,
    });
    setMessage(response.success ? "Tạo tài khoản học sinh thành công / Student created." : response.message ?? "Không thể tạo tài khoản.");
    if (response.success) event.currentTarget.reset();
    setBusy(false);
  }

  if (!user || !hasPermission(user, "users.provision_student")) {
    return (
      <section className="mx-auto max-w-3xl px-4 py-12">
        <div className="rounded-2xl border border-amber-200 bg-amber-50 p-6">
          <h1 className="text-xl font-bold">Không có quyền / Permission required</h1>
          <p className="mt-2 text-slate-600">Cần quyền users.provision_student.</p>
        </div>
      </section>
    );
  }

  return (
    <section className="mx-auto max-w-5xl px-4 py-10">
      <h1 className="text-3xl font-bold">Lô kiểm tra & cấp tài khoản / Batches & student provisioning</h1>
      <div className="mt-6 grid gap-6 lg:grid-cols-[.8fr_1.2fr]">
        <div className="rounded-2xl border border-slate-200 bg-white p-5">
          <h2 className="font-bold">Assessment batches</h2>
          <form onSubmit={createBatch} className="mt-4 flex gap-2">
            <input value={batchName} onChange={(event) => setBatchName(event.target.value)} placeholder="Tên lô / Batch name" className="min-w-0 flex-1 rounded-lg border border-slate-300 px-3 py-2" />
            <button type="submit" className="rounded-lg bg-sky-600 px-3 py-2 text-sm font-bold text-white">Tạo</button>
          </form>
          <div className="mt-4 space-y-2">
            {batches.map((batch) => (
              <button key={batch.id} type="button" onClick={() => setSelectedBatchId(String(batch.id))} className={`w-full rounded-lg border px-3 py-2 text-left text-sm ${selectedBatchId === String(batch.id) ? "border-sky-500 bg-sky-50" : "border-slate-200"}`}>
                <strong>{batch.name}</strong>
                <span className="ml-2 text-xs text-slate-400">#{batch.id}</span>
              </button>
            ))}
            {batches.length === 0 && <p className="text-sm text-slate-500">Chưa có lô / No batches yet.</p>}
          </div>
        </div>

        <form onSubmit={provision} className="rounded-2xl border border-slate-200 bg-white p-5">
          <h2 className="font-bold">Tạo tài khoản học sinh / Create Student account</h2>
          <div className="mt-4 grid gap-4 sm:grid-cols-2">
            <label className="text-sm font-semibold">Tài khoản / Username<input name="username" required className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2" /></label>
            <label className="text-sm font-semibold">Email<input name="email" type="email" required className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2" /></label>
            <label className="text-sm font-semibold">Mật khẩu / Password<input name="password" type="password" required className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2" /></label>
            <label className="text-sm font-semibold">Họ tên / Full name<input name="fullName" className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2" /></label>
            <label className="text-sm font-semibold">Student code<input name="studentCode" className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2" /></label>
            <label className="text-sm font-semibold">Grade / Lớp<input name="grade" type="number" min="1" max="12" defaultValue={process.env.NEXT_PUBLIC_DEFAULT_GRADE ?? "11"} className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2" /></label>
          </div>
          <label className="mt-4 block text-sm font-semibold">
            Assessment batch
            <select value={selectedBatchId} onChange={(event) => setSelectedBatchId(event.target.value)} className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2">
              <option value="">Không chọn / None</option>
              {batches.map((batch) => <option key={batch.id} value={batch.id}>{batch.name}</option>)}
            </select>
          </label>
          {message && <p role="status" className="mt-4 rounded-lg bg-sky-50 p-3 text-sm text-sky-800">{message}</p>}
          <button type="submit" disabled={busy} className="mt-4 rounded-lg bg-emerald-600 px-4 py-2.5 text-sm font-bold text-white disabled:opacity-50">
            {busy ? "Đang tạo..." : "Cấp tài khoản / Provision"}
          </button>
        </form>
      </div>
    </section>
  );
}
