"use client";

import Link from "next/link";
import { usePathname } from "next/navigation";
import {
  BarChart3,
  BookOpen,
  Boxes,
  FlaskConical,
  GraduationCap,
  Languages,
  LogIn,
  LogOut,
  MessageSquareText,
  TrendingUp,
  ShieldCheck,
  Sparkles,
  Users,
} from "lucide-react";
import { useApp } from "@/components/providers/AppProvider";
import { hasPermission } from "@/lib/auth";
import type { LanguageCode } from "@/types/chemlens";

const primaryLinks = [
  { href: "/lessons", labelVi: "Bài học", labelEn: "Lessons", icon: BookOpen },
  { href: "/entries", labelVi: "Từ điển", labelEn: "Dictionary", icon: Boxes },
  { href: "/quizzes", labelVi: "Bài tập", labelEn: "Quizzes", icon: FlaskConical },
  { href: "/analytics", labelVi: "Tổng quan", labelEn: "Overview", icon: BarChart3, publicOnly: true },
  { href: "/survey", labelVi: "Khảo sát", labelEn: "Survey", icon: MessageSquareText },
];

export function AppShell({ children }: { children: React.ReactNode }) {
  const pathname = usePathname();
  const {
    authReady,
    language: storedLanguage,
    setLanguage,
    role: storedRole,
    user: storedUser,
    logout,
  } = useApp();
  const language = authReady ? storedLanguage : "bilingual";
  const role = authReady ? storedRole : "Guest";
  const user = authReady ? storedUser : null;

  const visibleLinks = primaryLinks.filter((link) => {
    if (link.href === "/analytics" && role === "Guest") return true;
    return true;
  });

  const teachingVisible =
    role === "Teacher" ||
    role === "Admin" ||
    Boolean(user && hasPermission(user, "content.write"));
  const studentProvisionVisible =
    Boolean(user && hasPermission(user, "users.provision_student"));
  const adminVisible =
    role === "Admin" ||
    Boolean(
      user &&
        (hasPermission(user, "users.manage_staff") ||
          hasPermission(user, "permissions.manage")),
    );
    const studentVisible = role === "Student";

  return (
    <div className="min-h-screen bg-slate-50 text-slate-950">
      <header className="sticky top-0 z-40 border-b border-slate-200 bg-white/95 backdrop-blur">
        <div className="mx-auto flex min-h-16 max-w-7xl items-center gap-4 px-4 lg:px-6">
          <Link href="/" className="flex shrink-0 items-center gap-2">
            <span className="grid size-9 place-items-center rounded-xl bg-emerald-600 text-white shadow-sm">
              <GraduationCap className="size-5" />
            </span>
            <span>
              <span className="block text-base font-bold leading-none">
                {process.env.NEXT_PUBLIC_APP_NAME ?? "ChemLens"}
              </span>
              <span className="mt-1 hidden text-[10px] font-semibold uppercase tracking-[0.18em] text-slate-500 sm:block">
                Visual Chemistry
              </span>
            </span>
          </Link>

          <nav className="hidden items-center gap-1 md:flex">
            {visibleLinks.map((link) => {
              const Icon = link.icon;
              const active =
                pathname === link.href || pathname.startsWith(`${link.href}/`);
              return (
                <Link
                  key={link.href}
                  href={link.href}
                  className={`flex items-center gap-2 rounded-lg px-3 py-2 text-sm font-medium transition ${
                    active
                      ? "bg-emerald-50 text-emerald-700"
                      : "text-slate-600 hover:bg-slate-100 hover:text-slate-950"
                  }`}
                >
                  <Icon className="size-4" />
                  {language === "en"
                    ? link.labelEn
                    : language === "vi"
                      ? link.labelVi
                      : `${link.labelVi} / ${link.labelEn}`}
                </Link>
              );
            })}
          </nav>

          <div className="ml-auto flex items-center gap-2">
            <label className="flex items-center gap-1 rounded-lg border border-slate-200 bg-white px-2 py-1.5 text-xs font-semibold text-slate-600">
              <Languages className="size-4" />
              <select
                aria-label="Display language"
                value={language}
                onChange={(event) =>
                  setLanguage(event.target.value as LanguageCode)
                }
                className="bg-transparent outline-none"
              >
                <option value="vi">VI</option>
                <option value="en">EN</option>
                <option value="bilingual">VI / EN</option>
              </select>
            </label>

            {user ? (
              <button
                type="button"
                onClick={logout}
                title="Sign out"
                className="grid size-9 place-items-center rounded-lg border border-slate-200 text-slate-600 hover:bg-slate-100"
              >
                <LogOut className="size-4" />
              </button>
            ) : (
              <Link
                href="/auth"
                className="flex items-center gap-2 rounded-lg bg-slate-950 px-3 py-2 text-sm font-semibold text-white hover:bg-slate-800"
              >
                <LogIn className="size-4" />
                <span className="hidden sm:inline">
                  {language === "en" ? "Sign in" : language === "vi" ? "Đăng nhập" : "Đăng nhập / Sign in"}
                </span>
              </Link>
            )}
          </div>
        </div>

        <div className="border-t border-slate-100 md:hidden">
          <nav className="flex overflow-x-auto px-2 py-2">
            {visibleLinks.map((link) => {
              const Icon = link.icon;
              const active =
                pathname === link.href || pathname.startsWith(`${link.href}/`);
              return (
                <Link
                  key={link.href}
                  href={link.href}
                  className={`flex min-w-max items-center gap-1.5 rounded-lg px-3 py-1.5 text-xs font-semibold ${
                    active
                      ? "bg-emerald-50 text-emerald-700"
                      : "text-slate-600"
                  }`}
                >
                  <Icon className="size-3.5" />
                  {language === "en" ? link.labelEn : link.labelVi}
                </Link>
              );
            })}
            {teachingVisible && (
              <Link href="/dashboard" className="flex min-w-max items-center gap-1.5 rounded-lg px-3 py-1.5 text-xs font-semibold text-slate-600">
                <Sparkles className="size-3.5" />
                {language === "en" ? "Dashboard" : "Bảng điều khiển"}
              </Link>
            )}
            {studentProvisionVisible && (
              <Link href="/dashboard/users" className="flex min-w-max items-center gap-1.5 rounded-lg px-3 py-1.5 text-xs font-semibold text-slate-600">
                <Users className="size-3.5" />
                {language === "en" ? "Provision" : "Cấp tài khoản"}
              </Link>
            )}
            {adminVisible && (
              <Link href="/dashboard/users" className="flex min-w-max items-center gap-1.5 rounded-lg px-3 py-1.5 text-xs font-semibold text-slate-600">
                <ShieldCheck className="size-3.5" />
                {language === "en" ? "Administration" : "Quản trị"}
              </Link>
            )}
          </nav>
        </div>
      </header>

      {pathname !== "/" &&
        (studentVisible || teachingVisible || studentProvisionVisible || adminVisible) && (
        <aside className="fixed bottom-4 left-4 z-30 hidden lg:block">
          <div className="flex flex-col gap-1 rounded-xl border border-slate-200 bg-white p-2 shadow-lg">
            {studentVisible && (
              <Link href="/students/me/progress" className="flex items-center gap-2 rounded-lg px-3 py-2 text-sm font-medium text-slate-700 hover:bg-slate-100">
                <TrendingUp className="size-4 text-emerald-600" />
                My progress
              </Link>
            )}
            {teachingVisible && (
              <Link href="/dashboard" className="flex items-center gap-2 rounded-lg px-3 py-2 text-sm font-medium text-slate-700 hover:bg-slate-100">
                <Sparkles className="size-4 text-violet-600" />
                Dashboard
              </Link>
            )}
            {studentProvisionVisible && (
              <Link href="/dashboard/users" className="flex items-center gap-2 rounded-lg px-3 py-2 text-sm font-medium text-slate-700 hover:bg-slate-100">
                <Users className="size-4 text-sky-600" />
                Provision students
              </Link>
            )}
            {adminVisible && (
              <Link href="/dashboard/users" className="flex items-center gap-2 rounded-lg px-3 py-2 text-sm font-medium text-slate-700 hover:bg-slate-100">
                <ShieldCheck className="size-4 text-amber-600" />
                Administration
              </Link>
            )}
            {(role === "Teacher" || role === "Admin") && (
              <Link href="/?view=home" className="flex items-center gap-2 rounded-lg px-3 py-2 text-sm font-medium text-slate-700 hover:bg-slate-100">
                <BookOpen className="size-4 text-emerald-600" />
                View Learner Homepage
              </Link>
            )}
          </div>
        </aside>
        )}

      <main>{children}</main>
    </div>
  );
}
