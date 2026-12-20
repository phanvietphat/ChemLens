"use client";

import Link from "next/link";
import { useEffect } from "react";
import { useRouter, useSearchParams } from "next/navigation";
import { useApp } from "@/components/providers/AppProvider";
import {
  showHomepageSection,
  type HomepageSection,
} from "@/lib/homepageVisibility";

const section = {
  margin: "0 auto",
  maxWidth: "80rem",
  padding: "3rem 1rem",
} as const;

const card = {
  overflow: "hidden",
  borderRadius: "1.5rem",
  background: "#020617",
  color: "#fff",
} as const;

export default function Home() {
  const router = useRouter();
  const searchParams = useSearchParams();
  const { authReady, role, user } = useApp();
  const staffPreview =
    searchParams.get("view") === "home" ||
    searchParams.get("preview") === "1" ||
    searchParams.get("staff_preview") === "1";
  const dashboardOnlySections: HomepageSection[] = [
    "dashboardCrud",
    "batchProvisioning",
    "analyticsCards",
    "permissionWidgets",
  ];
  const visibleDashboardSections = dashboardOnlySections.filter(
    showHomepageSection,
  );

  useEffect(() => {
    if (!authReady || staffPreview) return;
    if (role === "Teacher" || role === "Admin") {
      router.replace("/dashboard");
    }
  }, [authReady, role, router, staffPreview]);

  if (!authReady) {
    return <main style={{ minHeight: "20rem" }} />;
  }

  if ((role === "Teacher" || role === "Admin") && !staffPreview) {
    return <main style={{ minHeight: "20rem" }} />;
  }

  return (
    <main>
      <section style={section}>
        <div style={card}>
          <div
            style={{
              display: "grid",
              gap: "2rem",
              alignItems: "center",
              padding: "2.5rem 1.5rem",
            }}
          >
            <div>
              <p style={{ marginBottom: ".75rem", fontSize: ".875rem", fontWeight: 700, letterSpacing: ".2em", color: "#6ee7b7" }}>
                Hóa học trực quan / Visual chemistry
              </p>
              <h1 style={{ maxWidth: "42rem", fontSize: "2.5rem", lineHeight: 1.1 }}>
                Hiểu phản ứng hóa học bằng hình ảnh
                <span style={{ display: "block", marginTop: ".5rem", color: "#cbd5e1", fontSize: ".8em" }}>
                  Understand chemistry through visuals
                </span>
              </h1>
              <p style={{ maxWidth: "48rem", marginTop: "1.25rem", lineHeight: 1.75, color: "#cbd5e1" }}>
                So sánh Việt - Anh, mô phỏng từng bước và thuật ngữ tương tác giúp hóa học trở nên trực quan.
                <span style={{ display: "block", color: "#94a3b8" }}>
                  Bilingual explanations, step-by-step scenes, and interactive terms make chemistry easier to grasp.
                </span>
              </p>
              <div style={{ display: "flex", flexWrap: "wrap", gap: ".75rem", marginTop: "2rem" }}>
                <Link href="/lessons" style={{ borderRadius: ".75rem", background: "#10b981", padding: ".75rem 1.25rem", color: "#020617", fontWeight: 700, textDecoration: "none" }}>
                  Bắt đầu học / Start learning
                </Link>
                <Link href="/entries" style={{ borderRadius: ".75rem", border: "1px solid #334155", padding: ".75rem 1.25rem", color: "#fff", fontWeight: 700, textDecoration: "none" }}>
                  Tra cứu thuật ngữ / Browse terms
                </Link>
                {role === "Student" && (
                  <Link href="/students/me/progress" style={{ borderRadius: ".75rem", border: "1px solid #34d399", padding: ".75rem 1.25rem", color: "#6ee7b7", fontWeight: 700, textDecoration: "none" }}>
                    Tiến độ của tôi / My progress
                  </Link>
                )}
              </div>
            </div>
          </div>
        </div>
        {(role === "Teacher" || role === "Admin") && staffPreview && (
          <p style={{ marginTop: "1rem", color: "#64748b", fontSize: ".875rem" }}>
            Staff homepage preview. Dashboard-only controls are intentionally not rendered here.
            {user ? " Live account permissions remain active." : ""}
          </p>
        )}
        {visibleDashboardSections.map((dashboardSection) => (
          <div key={dashboardSection} />
        ))}
      </section>
    </main>
  );
}
