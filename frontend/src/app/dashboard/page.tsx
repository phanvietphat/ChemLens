import Link from "next/link";

export default function DashboardPage() {
  return (
    <section className="mx-auto max-w-6xl px-4 py-10 md:px-8">
      <h1 className="text-3xl font-bold">ChemLens Dashboard / Bảng điều khiển</h1>
      <p className="mt-2 text-slate-600">Quản lý nội dung và hệ thống / Manage learning content and system settings.</p>
      <div className="mt-8 grid gap-4 sm:grid-cols-2 lg:grid-cols-3">
        {[
          ["/dashboard/lessons", "Bài học / Lessons"],
          ["/dashboard/topics", "Chủ đề / Topics"],
          ["/dashboard/entries", "Mục kiến thức / Knowledge Entries"],
          ["/dashboard/quizzes", "Bài tập / Quizzes"],
          ["/dashboard/entry-types", "Loại mục / Entry Types"],
          ["/dashboard/roles", "Vai trò & quyền / Roles & Permissions"],
        ].map(([href, label]) => (
          <Link key={href} href={href} className="rounded-2xl border border-slate-200 bg-white p-5 font-bold shadow-sm hover:border-emerald-300">
            {label}
          </Link>
        ))}
      </div>
    </section>
  );
}
