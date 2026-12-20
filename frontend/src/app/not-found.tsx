import Link from "next/link";

export default function NotFound() {
  return (
    <main style={{ minHeight: "50vh", display: "grid", placeItems: "center", padding: "2rem", textAlign: "center" }}>
      <div>
        <h1 style={{ fontSize: "2rem", fontWeight: 700 }}>Not found / Không tồn tại</h1>
        <p style={{ marginTop: ".75rem", color: "#64748b" }}>The requested page or resource is unavailable.</p>
        <Link href="/" style={{ display: "inline-block", marginTop: "1.25rem", color: "#047857", fontWeight: 700 }}>
          ChemLens
        </Link>
      </div>
    </main>
  );
}
