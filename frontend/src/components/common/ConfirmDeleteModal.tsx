"use client";

import { CrudModal } from "./CrudModal";

type ConfirmDeleteModalProps = {
  open: boolean;
  name: string;
  busy?: boolean;
  onClose: () => void;
  onConfirm: () => void;
};

export function ConfirmDeleteModal({ open, name, busy = false, onClose, onConfirm }: ConfirmDeleteModalProps) {
  return (
    <CrudModal open={open} title="Xác nhận xóa / Confirm delete" onClose={onClose}>
      <p className="text-sm text-slate-600">
        Xóa <strong>{name}</strong>? / Delete <strong>{name}</strong>?
      </p>
      <div className="mt-5 flex justify-end gap-2">
        <button type="button" disabled={busy} onClick={onClose} className="rounded-lg border px-4 py-2">Hủy / Cancel</button>
        <button type="button" disabled={busy} onClick={onConfirm} className="rounded-lg bg-red-600 px-4 py-2 font-bold text-white disabled:opacity-50">
          {busy ? "Đang xóa / Deleting..." : "Xóa / Delete"}
        </button>
      </div>
    </CrudModal>
  );
}
