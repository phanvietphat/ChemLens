"use client";

import { useApp } from "@/components/providers/AppProvider";

interface BilingualTextProps {
  vi: string;
  en: string;
  as?: "span" | "div";
  compact?: boolean;
}

export function BilingualText({
  vi,
  en,
  as: Component = "span",
  compact = false,
}: BilingualTextProps) {
  const { language } = useApp();

  if (language === "vi") return <Component>{vi}</Component>;
  if (language === "en") return <Component>{en}</Component>;

  return (
    <Component>
      <span>{vi}</span>
      {!compact && <span className="text-slate-500"> / </span>}
      {compact ? null : <span className="text-slate-500">{en}</span>}
    </Component>
  );
}
