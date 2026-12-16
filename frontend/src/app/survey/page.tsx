"use client";

import { FormEvent, useState } from "react";
import { apiRequest } from "@/lib/api-client";
import { useApp } from "@/components/providers/AppProvider";

export default function SurveyPage() {
  const { session, user } = useApp();
  const [message, setMessage] = useState("");
  const [busy, setBusy] = useState(false);

  async function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setBusy(true);
    const form = new FormData(event.currentTarget);
    const response = await apiRequest("/api/surveys", {
      method: "POST",
      token: user?.accessToken,
      body: {
        sessionId: session?.id,
        visualHelpfulRating: Number(form.get("visual")),
        bilingualClarityRating: Number(form.get("bilingual")),
        engagementRating: Number(form.get("engagement")),
        comment: String(form.get("comment") ?? ""),
      },
    });
    setMessage(response.success ? "Cảm ơn phản hồi của bạn / Thank you." : response.message ?? "Gửi khảo sát thất bại.");
    setBusy(false);
  }

  return (
    <section className="mx-auto max-w-2xl px-4 py-10">
      <h1 className="text-3xl font-bold">Khảo sát trực quan & song ngữ / Visual & bilingual survey</h1>
      <form onSubmit={submit} className="mt-6 space-y-5 rounded-2xl border border-slate-200 bg-white p-5">
        {[
          ["visual", "Hình ảnh có giúp hiểu bài? / Were visuals helpful?"],
          ["bilingual", "Cách trình bày song ngữ rõ ràng? / Was bilingual clarity good?"],
          ["engagement", "Mức độ hứng thú / Engagement level"],
        ].map(([name, label]) => (
          <label key={name} className="block text-sm font-semibold">
            {label}
            <select name={name} required defaultValue="5" className="mt-2 w-full rounded-lg border border-slate-300 px-3 py-2">
              {[1, 2, 3, 4, 5].map((rating) => <option key={rating} value={rating}>{rating}</option>)}
            </select>
          </label>
        ))}
        <label className="block text-sm font-semibold">
          Ý kiến khác / Comments
          <textarea name="comment" rows={4} className="mt-2 w-full resize-y rounded-lg border border-slate-300 px-3 py-2" />
        </label>
        {message && <p role="status" className="rounded-lg bg-sky-50 p-3 text-sm text-sky-800">{message}</p>}
        <button type="submit" disabled={busy} className="rounded-lg bg-sky-600 px-4 py-2.5 text-sm font-bold text-white disabled:opacity-50">
          {busy ? "Đang gửi..." : "Gửi khảo sát / Submit"}
        </button>
      </form>
    </section>
  );
}
