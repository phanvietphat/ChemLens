"use client";

import { FormEvent, useState } from "react";
import { useRouter, useSearchParams } from "next/navigation";
import { apiRequest } from "@/lib/api-client";
import { useApp } from "@/components/providers/AppProvider";
import type { AuthUser, LoginRequest, RegisterRequest } from "@/types/chemlens";

export default function AuthPage() {
  const router = useRouter();
  const searchParams = useSearchParams();
  const { setUser } = useApp();
  const [mode, setMode] = useState<"login" | "register">("login");
  const [message, setMessage] = useState("");
  const [busy, setBusy] = useState(false);

  async function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setBusy(true);
    setMessage("");
    const form = new FormData(event.currentTarget);

    if (mode === "login") {
      const body: LoginRequest = {
        username: String(form.get("username") ?? ""),
        password: String(form.get("password") ?? ""),
      };
      const response = await apiRequest<AuthUser>("/api/auth/login", {
        method: "POST",
        body,
      });
      if (response.success && response.data) {
        setUser(response.data);
        router.push(searchParams.get("next") || "/");
      } else {
        setMessage(response.message ?? "Đăng nhập không thành công / Sign-in failed.");
      }
    } else {
      const body: RegisterRequest = {
        username: String(form.get("username") ?? ""),
        email: String(form.get("email") ?? ""),
        password: String(form.get("password") ?? ""),
        fullName: String(form.get("fullName") ?? "") || null,
        grade: Number(process.env.NEXT_PUBLIC_DEFAULT_GRADE ?? "11"),
      };
      const response = await apiRequest<AuthUser>("/api/auth/register", {
        method: "POST",
        body,
      });
      if (response.success && response.data) {
        setUser(response.data);
        router.push(searchParams.get("next") || "/");
      } else {
        setMessage(response.message ?? "Đăng ký không thành công / Registration failed.");
      }
    }
    setBusy(false);
  }

  return (
    <section className="mx-auto max-w-md px-4 py-12">
      <div className="rounded-2xl border border-slate-200 bg-white p-6 shadow-sm">
        <h1 className="text-2xl font-bold">
          {mode === "login" ? "Đăng nhập / Sign in" : "Đăng ký học sinh / Student registration"}
        </h1>
        <div className="mt-5 grid grid-cols-2 rounded-lg bg-slate-100 p-1">
          <button type="button" onClick={() => setMode("login")} className={`rounded-md px-3 py-2 text-sm font-semibold ${mode === "login" ? "bg-white shadow-sm" : "text-slate-500"}`}>
            Đăng nhập
          </button>
          <button type="button" onClick={() => setMode("register")} className={`rounded-md px-3 py-2 text-sm font-semibold ${mode === "register" ? "bg-white shadow-sm" : "text-slate-500"}`}>
            Đăng ký
          </button>
        </div>
        <form onSubmit={submit} className="mt-5 space-y-4">
          {mode === "register" && (
            <>
              <label className="block text-sm font-semibold text-slate-700">
                Họ tên / Full name
                <input name="fullName" className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2" />
              </label>
              <label className="block text-sm font-semibold text-slate-700">
                Email
                <input name="email" type="email" required className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2" />
              </label>
            </>
          )}
          <label className="block text-sm font-semibold text-slate-700">
            Tài khoản / Username
            <input name="username" required className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2" />
          </label>
          <label className="block text-sm font-semibold text-slate-700">
            Mật khẩu / Password
            <input name="password" type="password" required className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2" />
          </label>
          {message && <p role="alert" className="rounded-lg bg-red-50 px-3 py-2 text-sm text-red-700">{message}</p>}
          <button disabled={busy} type="submit" className="w-full rounded-lg bg-emerald-600 px-4 py-2.5 text-sm font-bold text-white disabled:opacity-60">
            {busy ? "Đang xử lý / Processing..." : mode === "login" ? "Đăng nhập / Sign in" : "Tạo tài khoản / Register"}
          </button>
        </form>
      </div>
    </section>
  );
}
