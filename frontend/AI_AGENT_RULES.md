# AI Coding Agent Instructions — ChemLens Frontend (Next.js + TypeScript + pnpm)

Follow these rules strictly across every frontend milestone and prompt:

1. **Tooling & Package Manager (`pnpm` Only):**
   - Always use **`pnpm`** (`pnpm add`, `pnpm remove`, `pnpm run dev`, `pnpm build`) — never generate `package-lock.json` or `yarn.lock`.
   - Use Next.js App Router (`src/app/`), strict TypeScript (`src/types/chemlens.ts`), Tailwind CSS, and `lucide-react`.

2. **Strict Contract Alignment with Backend (`ChemLens.API`):**
   - Never include `class_name` or `className` in any form, query parameter, table column, or TypeScript interface.
   - Match all TypeScript interfaces in `src/types/chemlens.ts` to the exact camelCase JSONB contracts (`analogyJson`, `stepsJson`, `visualSceneJson`, `mediaJson`, `extraDataJson`, `interactionConfigJson`) and `ApiResponse<T>` envelope returned by `ChemLens.API`.
   - Never implement client-side answer keys for grading; always submit answers to `POST /api/quizzes/submit` and render the server-returned score and feedback.

3. **Bilingual-First & Beginner-Friendly UX (Vietnamese – English):**
   - Every learning screen must support instant toggling or side-by-side display of Vietnamese (`*Vi`) and English (`*En`) labels, analogies, steps, and clickable entries.
   - Clicking any chemical element, Vietnamese term, English term, compound, reaction, or lab tool must open the **same unified Knowledge Entry drawer/modal** (`GET /api/entries/{slug}`), gracefully handling missing/null optional fields (image-only, video-only, both, or draft text-only).

4. **Permission-Driven UI & Draft-First Authoring:**
   - Gate UI actions (Draft toggle, Publish button, CSV Export, Student Provisioning, Staff/Permission Management) using the effective `permissions` list from the authenticated JWT/user context rather than hardcoding role checks alone.
   - Build the `/teaching` editor around the **"Minimal draft first, enrich later"** workflow using clear tabs (`1. Basic Core` -> `2. Media: Image & Video` -> `3. Analogy & Extra` -> `4. Advanced JSON`) with `Save Draft` (`isPublished: false`) and `Publish` (`isPublished: true`).

5. **Non-Blocking SKKN Telemetry:**
   - Dispatch interaction events (`open_lesson`, `inspect_entry`, `play_step_by_step`, `view_hint`, `watch_video_segment`, `complete_matching`, `run_mini_lab`) via `src/lib/telemetry.ts` asynchronously so network errors never block student learning.