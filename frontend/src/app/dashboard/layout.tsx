"use client";

import Link from "next/link";
import { usePathname } from "next/navigation";
import { useEffect, useState } from "react";
import {
  BarChart3,
  BookOpen,
  Boxes,
  ChevronLeft,
  ChevronRight,
  FlaskConical,
  Menu,
  ShieldCheck,
  Tags,
  Users,
  X,
} from "lucide-react";
import { useApp } from "@/components/providers/AppProvider";
import { hasPermission } from "@/lib/auth";

const links = [
  { href: "/dashboard", labelVi: "Tổng quan", labelEn: "Overview", icon: BarChart3, exact: true },
  { href: "/dashboard/lessons", labelVi: "Bài học", labelEn: "Lessons", icon: BookOpen, permission: "content.write" },
  { href: "/dashboard/topics", labelVi: "Chủ đề", labelEn: "Topics", icon: Tags, permission: "content.write" },
  { href: "/dashboard/entries", labelVi: "Kiến thức", labelEn: "Knowledge Entries", icon: Boxes, permission: "content.write" },
  { href: "/dashboard/entry-types", labelVi: "Loại mục kiến thức", labelEn: "Entry Types", icon: Boxes, permission: "content.write" },
  { href: "/dashboard/quizzes", labelVi: "Câu hỏi", labelEn: "Quizzes", icon: FlaskConical, permission: "content.write" },
  { href: "/dashboard/roles", labelVi: "Vai trò & quyền", labelEn: "Roles & Permissions", icon: ShieldCheck, permission: "permissions.manage" },
  { href: "/dashboard/users", labelVi: "Nhân sự", labelEn: "Staff", icon: Users, permission: "users.manage_staff" },
];

export default function DashboardLayout({ children }: { children: React.ReactNode }) {
  const pathname = usePathname();
  const {
    authReady,
    language: storedLanguage,
    role: storedRole,
    user: storedUser,
  } = useApp();
  const language = authReady ? storedLanguage : "bilingual";
  const role = authReady ? storedRole : "Guest";
  const user = authReady ? storedUser : null;
  const [collapsed, setCollapsed] = useState(false);
  const [mobileOpen, setMobileOpen] = useState(false);

  useEffect(() => {
    queueMicrotask(() => {
      setCollapsed(
        window.localStorage.getItem("chemlens-dashboard-collapsed") === "true",
      );
    });
  }, []);

  function toggleCollapsed() {
    setCollapsed((current) => {
      localStorage.setItem("chemlens-dashboard-collapsed", String(!current));
      return !current;
    });
  }

  const visibleLinks = links.filter((link) => {
    if (!("permission" in link) || !link.permission) return true;
    return role === "Admin" || Boolean(user && hasPermission(user, link.permission));
  });

  const sidebar = (
    <div className="flex h-full flex-col">
      <div className="flex h-16 items-center justify-between border-b border-slate-200 px-3">
        {!collapsed && <span className="font-bold text-slate-900">ChemLens {language === "en" ? "Dashboard" : "Bảng điều khiển"}</span>}
        <button type="button" onClick={toggleCollapsed} className="hidden rounded-lg p-2 text-slate-500 hover:bg-slate-100 md:block" aria-label="Collapse sidebar">
          {collapsed ? <ChevronRight className="size-5" /> : <ChevronLeft className="size-5" />}
        </button>
        <button type="button" onClick={() => setMobileOpen(false)} className="rounded-lg p-2 md:hidden" aria-label="Close menu"><X className="size-5" /></button>
      </div>
      <nav className="flex-1 space-y-1 p-2">
        {visibleLinks.map((link) => {
          const active = link.exact ? pathname === link.href : pathname === link.href || pathname.startsWith(`${link.href}/`);
          const Icon = link.icon;
          return (
            <Link key={link.href} href={link.href} onClick={() => setMobileOpen(false)} title={collapsed ? (language === "en" ? link.labelEn : link.labelVi) : undefined}
              className={`flex items-center gap-3 rounded-xl px-3 py-2.5 text-sm font-semibold ${active ? "bg-emerald-50 text-emerald-700" : "text-slate-600 hover:bg-slate-100"}`}>
              <Icon className="size-5 shrink-0" />
              {!collapsed && <span>{language === "en" ? link.labelEn : language === "vi" ? link.labelVi : `${link.labelVi} / ${link.labelEn}`}</span>}
            </Link>
          );
        })}
      </nav>
    </div>
  );

  return (
    <div className="min-h-[calc(100vh-4rem)] bg-slate-50">
      <button type="button" onClick={() => setMobileOpen(true)} className="fixed left-3 top-20 z-30 rounded-lg border border-slate-200 bg-white p-2 shadow md:hidden"><Menu className="size-5" /></button>
      <aside className={`fixed bottom-0 top-16 z-40 hidden border-r border-slate-200 bg-white transition-all md:block ${collapsed ? "w-16" : "w-64"}`}>{sidebar}</aside>
      {mobileOpen && (
        <div className="fixed inset-0 z-50 md:hidden">
          <button type="button" aria-label="Close menu" className="absolute inset-0 bg-slate-950/40" onClick={() => setMobileOpen(false)} />
          <aside className="relative h-full w-72 bg-white shadow-xl">{sidebar}</aside>
        </div>
      )}
      <main className={`min-h-[calc(100vh-4rem)] transition-all ${collapsed ? "md:ml-16" : "md:ml-64"}`}>{children}</main>
    </div>
  );
}
