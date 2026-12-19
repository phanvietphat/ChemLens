"use client";

import { useEffect, useState } from "react";
import { useApp } from "@/components/providers/AppProvider";
import { apiRequest } from "@/lib/api-client";
import type { RoleDto } from "@/types/chemlens";

export default function DashboardRolesPage() {
  const { user } = useApp();
  const [roles, setRoles] = useState<RoleDto[]>([]);
  const [message, setMessage] = useState("");

  useEffect(() => {
    if (!user) return;
    void apiRequest<RoleDto[]>("/api/admin/roles-permissions", { token: user.accessToken }).then(response => {
      if (response.success) setRoles(response.data ?? []);
      else setMessage(response.message ?? "Không thể tải vai trò.");
    });
  }, [user]);

  return (
    <section className="mx-auto max-w-6xl px-4 py-10 md:px-8">
      <h1 className="text-3xl font-bold">Vai trò & quyền / Roles & Permissions</h1>
      {message && <p className="mt-3 text-sm text-red-600">{message}</p>}
      <div className="mt-6 grid gap-4 lg:grid-cols-2">
        {roles.map(role => (
          <article key={role.id} className="rounded-2xl border bg-white p-5">
            <h2 className="font-bold">{role.name}</h2>
            <p className="text-sm text-slate-500">{role.descriptionVi ?? role.descriptionEn}</p>
            <div className="mt-3 flex flex-wrap gap-2">{(role.rolePermissions ?? []).map(rolePermission => <span key={rolePermission.permissionId} className="rounded-full bg-slate-100 px-2 py-1 text-xs">{rolePermission.permission?.key ?? rolePermission.permissionId}</span>)}</div>
          </article>
        ))}
      </div>
      <p className="mt-5 text-sm text-slate-500">Cấp/thu hồi quyền theo người dùng được thực hiện trong trang quản trị nhân sự / Delegated user permissions are managed in Staff administration.</p>
    </section>
  );
}
