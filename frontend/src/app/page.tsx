import Link from "next/link";

export default function Home() {
  return (
    <section className="mx-auto max-w-7xl px-4 py-12 lg:px-6 lg:py-16">
      <div className="overflow-hidden rounded-3xl bg-slate-950 text-white">
        <div className="grid items-center gap-8 px-6 py-10 md:grid-cols-[1.2fr_.8fr] md:px-10 lg:px-14">
          <div>
            <p className="mb-3 text-sm font-bold uppercase tracking-[0.2em] text-emerald-300">
              Hóa học trực quan / Visual chemistry
            </p>
            <h1 className="max-w-2xl text-4xl font-bold leading-tight md:text-5xl">
              Hiểu phản ứng hóa học bằng hình ảnh
              <span className="mt-2 block text-slate-300">Understand chemistry through visuals</span>
            </h1>
            <p className="mt-5 max-w-xl text-base leading-7 text-slate-300">
              So sánh Việt - Anh, mô phỏng từng bước và thuật ngữ tương tác giúp hóa học trở nên trực quan.
              <span className="block text-slate-400">Bilingual explanations, step-by-step scenes, and interactive terms make chemistry easier to grasp.</span>
            </p>
            <div className="mt-8 flex flex-wrap gap-3">
              <Link href="/lessons" className="rounded-xl bg-emerald-500 px-5 py-3 text-sm font-bold text-slate-950 hover:bg-emerald-400">
                Bắt đầu học / Start learning
              </Link>
              <Link href="/entries" className="rounded-xl border border-slate-700 px-5 py-3 text-sm font-bold text-white hover:bg-slate-900">
                Tra cứu thuật ngữ / Browse terms
              </Link>
            </div>
          </div>
          <div className="rounded-2xl border border-slate-800 bg-slate-900 p-5">
            <div className="mb-4 flex items-center justify-between">
              <span className="text-xs font-bold uppercase tracking-widest text-slate-400">Cộng hưởng</span>
              <span className="rounded-full bg-amber-400/15 px-2 py-1 text-xs font-bold text-amber-300">C=C</span>
            </div>
            <div className="grid grid-cols-3 gap-3 text-center">
              {["C2H4", "Br2", "C2H4Br2"].map((formula, index) => (
                <div key={formula} className="rounded-xl bg-slate-950 px-2 py-8">
                  <span className="text-lg font-bold">{formula}</span>
                  <span className="mt-2 block text-xs text-slate-500">{["Alkene", "Bromine", "Product"][index]}</span>
                </div>
              ))}
            </div>
          </div>
        </div>
      </div>
    </section>
  );
}
