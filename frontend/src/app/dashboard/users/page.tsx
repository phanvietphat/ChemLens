"use client";

import { FormEvent, useEffect, useState } from "react";
import { useApp } from "@/components/providers/AppProvider";
import { apiRequest } from "@/lib/api-client";
import { hasPermission } from "@/lib/auth";
import type { RoleDto, StaffCreateRequest } from "@/types/chemlens";

export default function TeachingAdminPage() {
  const { role, user } = useApp();
  const [roles, setRoles] = useState<RoleDto[]>([]);
  const [message, setMessage] = useState("");
  const [busy, setBusy] = useState(false);
  const [targetUserId, setTargetUserId] = useState("");

  const canManageStaff = role === "Admin" || Boolean(user && hasPermission(user, "users.manage_staff"));
  const canManagePermissions = role === "Admin" || Boolean(user && hasPermission(user, "permissions.manage"));
  const allowed = canManageStaff || canManagePermissions;

  useEffect(() => {
    if (!canManagePermissions || !user) return;
    void apiRequest<RoleDto[]>("/api/admin/roles-permissions", { token: user.accessToken }).then((response) => {
      if (response.success) setRoles(response.data ?? []);
      else setMessage(response.message ?? "Không thể tải vai trò.");
    });
  }, [canManagePermissions, user]);

  async function createStaff(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    if (!canManageStaff) return;
    setBusy(true);
    setMessage("");
    const form = new FormData(event.currentTarget);
    const body: StaffCreateRequest = {
      username: String(form.get("username") ?? ""),
      email: String(form.get("email") ?? ""),
      password: String(form.get("password") ?? ""),
      role: String(form.get("role") ?? "Teacher") as "Teacher" | "Admin",
      fullName: String(form.get("fullName") ?? "") || null,
    };
    const response = await apiRequest("/api/admin/users/staff", {
      method: "POST",
      token: user?.accessToken,
      body,
    });
    if (response.success) {
      setMessage("Đã tạo tài khoản nhân sự / Staff account created.");
      event.currentTarget.reset();
    } else {
      setMessage(response.message ?? "Không thể tạo tài khoản.");
    }
    setBusy(false);
  }

  async function updateUserPermission(permissionId: number, grant: boolean) {
    if (!canManagePermissions || !targetUserId) {
      setMessage("Nhập User ID / Enter a user ID.");
      return;
    }
    setBusy(true);
    const path = `/api/admin/users/${Number(targetUserId)}/permissions?permissionId=${permissionId}`;
    const response = await apiRequest(path, {
      method: grant ? "POST" : "DELETE",
      token: user?.accessToken,
    });
    setMessage(response.success
      ? grant ? "Đã cấp quyền / Permission granted." : "Đã thu hồi quyền / Permission revoked."
      : response.message ?? "Không thể cập nhật quyền.");
    setBusy(false);
  }

  if (!allowed) {
    return <section className="mx-auto max-w-3xl px-4 py-12"><div className="rounded-2xl border border-amber-200 bg-amber-50 p-6"><h1 className="text-xl font-bold">Không có quyền quản trị / Administration restricted</h1><p className="mt-2 text-slate-600">Cần quyền users.manage_staff hoặc permissions.manage.</p></div></section>;
  }

  return (
    <section className="mx-auto max-w-6xl px-4 py-10">
      <h1 className="text-3xl font-bold">Quản trị vai trò / Role & staff administration</h1>
      <div className="mt-6 grid gap-6 lg:grid-cols-2">
        {canManageStaff && (
          <form onSubmit={createStaff} className="rounded-2xl border border-slate-200 bg-white p-5">
            <p className="text-xs font-bold uppercase tracking-[0.16em] text-amber-700">Staff</p>
            <h2 className="mt-1 text-xl font-bold">Tạo nhân sự / Create staff account</h2>
            <div className="mt-4 grid gap-4 sm:grid-cols-2">
              <label className="text-sm font-semibold">Username<input name="username" required className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2" /></label>
              <label className="text-sm font-semibold">Email<input name="email" type="email" required className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2" /></label>
              <label className="text-sm font-semibold">Password<input name="password" type="password" required className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2" /></label>
              <label className="text-sm font-semibold">Role<select name="role" className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2"><option value="Teacher">Teacher</option><option value="Admin">Admin</option></select></label>
              <label className="text-sm font-semibold sm:col-span-2">Full name<input name="fullName" className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2" /></label>
            </div>
            <button type="submit" disabled={busy} className="mt-4 rounded-lg bg-amber-600 px-4 py-2.5 text-sm font-bold text-white disabled:opacity-50">Tạo nhân sự / Create staff</button>
          </form>
        )}

        {canManagePermissions && (
          <div className="rounded-2xl border border-slate-200 bg-white p-5">
            <p className="text-xs font-bold uppercase tracking-[0.16em] text-sky-700">Permissions</p>
            <h2 className="mt-1 text-xl font-bold">Quyền hiệu lực / Live permission state</h2>
            <label className="mt-4 block text-sm font-semibold">Target user ID<input value={targetUserId} onChange={(event) => setTargetUserId(event.target.value)} type="number" min="1" placeholder="Ví dụ / Example: 42" className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2" /></label>
            <div className="mt-4 space-y-4">
              {roles.map((roleDto) => (
                <div key={roleDto.id} className="rounded-xl border border-slate-200 p-4">
                  <h3 className="font-bold">{roleDto.name}</h3>
                  <div className="mt-3 flex flex-wrap gap-2">
                    {(roleDto.rolePermissions ?? []).map((mapping) => {
                      const permission = mapping.permission;
                      if (!permission) return null;
                      return (
                        <div key={mapping.permissionId} className="flex items-center gap-1 rounded-lg bg-sky-50 px-2 py-1.5">
                          <span className="text-xs font-semibold text-sky-800">{permission.key}</span>
                          {targetUserId && <>
                            <button type="button" disabled={busy} onClick={() => updateUserPermission(permission.id, true)} className="rounded px-1.5 py-1 text-[11px] font-bold text-emerald-700 hover:bg-emerald-100">Grant</button>
                            <button type="button" disabled={busy} onClick={() => updateUserPermission(permission.id, false)} className="rounded px-1.5 py-1 text-[11px] font-bold text-red-700 hover:bg-red-100">Revoke</button>
                          </>}
                        </div>
                      );
                    })}
                  </div>
                </div>
              ))}
              {roles.length === 0 && <p className="text-sm text-slate-500">Không có dữ liệu vai trò / No role data loaded.</p>}
            </div>
          </div>
        )}
      </div>
      {message && <p role="status" className="mt-5 rounded-lg bg-slate-100 p-3 text-sm text-slate-700">{message}</p>}
    </section>
  );
}
