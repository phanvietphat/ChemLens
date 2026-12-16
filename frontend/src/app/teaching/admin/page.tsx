"use client";

import { useApp } from "@/components/providers/AppProvider";
import { hasPermission } from "@/lib/auth";

export default function TeachingAdminPage() {
  const { role, user } = useApp();
  const allowed =
    role === "Admin" ||
    Boolean(
      user &&
        (hasPermission(user, "users.manage_staff") ||
          hasPermission(user, "permissions.manage")),
    );

  if (!allowed) {
    return (
      <section className="mx-auto max-w-3xl px-4 py-12">
        <div className="rounded-2xl border border-amber-200 bg-amber-50 p-6">
          <h1 className="text-xl font-bold">Không có quyền quản trị / Administration restricted</h1>
          <p className="mt-2 text-slate-600">Cần quyền users.manage_staff hoặc permissions.manage.</p>
        </div>
      </section>
    );
  }

  return (
    <section className="mx-auto max-w-5xl px-4 py-10">
      <h1 className="text-3xl font-bold">Quản trị vai trò / Role administration</h1>
      <p className="mt-3 text-slate-600">Staff và permission management sẽ được triển khai trong Frontend Phase 4.</p>
    </section>
  );
}
