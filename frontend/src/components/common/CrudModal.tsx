"use client";

import { useEffect, type ReactNode } from "react";
import { X } from "lucide-react";

type CrudModalProps = {
  open: boolean;
  title: string;
  dirty?: boolean;
  onClose: () => void;
  children: ReactNode;
};

export function CrudModal({ open, title, dirty = false, onClose, children }: CrudModalProps) {
  useEffect(() => {
    if (!open) return;
    function handleKeyDown(event: KeyboardEvent) {
      if (event.key !== "Escape") return;
      if (!dirty || window.confirm("Discard unsaved changes? / Hủy thay đổi chưa lưu?")) onClose();
    }
    window.addEventListener("keydown", handleKeyDown);
    return () => window.removeEventListener("keydown", handleKeyDown);
  }, [dirty, onClose, open]);

  if (!open) return null;

  function close() {
    if (!dirty || window.confirm("Discard unsaved changes? / Hủy thay đổi chưa lưu?")) onClose();
  }

  return (
    <div className="fixed inset-0 z-50 grid place-items-center p-4" role="dialog" aria-modal="true" aria-label={title}>
      <button type="button" aria-label="Close" className="absolute inset-0 bg-slate-950/35" onClick={close} />
      <div className="relative max-h-[90vh] w-full max-w-2xl overflow-y-auto rounded-2xl bg-white p-5 shadow-xl">
        <div className="flex items-center justify-between border-b pb-4">
          <h2 className="text-xl font-bold">{title}</h2>
          <button type="button" onClick={close} className="grid size-9 place-items-center rounded-lg border">
            <X className="size-4" />
          </button>
        </div>
        <div className="pt-5">{children}</div>
      </div>
    </div>
  );
}
