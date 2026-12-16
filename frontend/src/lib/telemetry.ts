import type { InteractionType } from "@/types/chemlens";
import { apiRequest } from "@/lib/api-client";

export interface LearningLogPayload {
  sessionId: number;
  lessonId?: number | null;
  knowledgeEntryId?: number | null;
  interactionType: InteractionType;
  metadataJson?: string | null;
}

export function dispatchLearningLog(
  payload: LearningLogPayload,
  token?: string,
): void {
  void apiRequest("/api/logs", {
    method: "POST",
    body: payload,
    token,
  });
}
