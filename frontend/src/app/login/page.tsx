"use client";

import { useEffect } from "react";
import { useRouter, useSearchParams } from "next/navigation";

export default function LoginAliasPage() {
  const router = useRouter();
  const searchParams = useSearchParams();

  useEffect(() => {
    const next = searchParams.get("next");
    router.replace(next ? `/auth?next=${encodeURIComponent(next)}` : "/auth");
  }, [router, searchParams]);

  return <main style={{ minHeight: "20rem" }} />;
}
