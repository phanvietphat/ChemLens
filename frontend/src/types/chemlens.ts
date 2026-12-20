export type ApiResponse<T> = {
  success: boolean;
  data?: T | null;
  message?: string | null;
  errors?: Record<string, string[]> | null;
};

export type RoleCode = "Guest" | "Student" | "Teacher" | "Admin";
export type EntryType =
  | "element"
  | "term"
  | "compound_or_substance"
  | "reaction_or_process"
  | "lab_tool_or_method"
  | "property_or_law";
export type AssessmentStage = "practice" | "pre_test" | "post_test";
export type DifficultyLevel = "foundation" | "intermediate" | "advanced";
export type InteractionType =
  | "mcq"
  | "matching"
  | "fill_blank"
  | "mini_lab"
  | "open_lesson"
  | "inspect_entry"
  | "play_step_by_step"
  | "view_hint"
  | "watch_video_segment"
  | "complete_matching"
  | "run_mini_lab";
export type LanguageCode = "vi" | "en" | "bilingual";

export interface AnalogyJson {
  analogyVi?: string | null;
  analogyEn?: string | null;
  everydayTagVi?: string | null;
  everydayTagEn?: string | null;
}

export interface LessonStepJson {
  step: number;
  labelVi?: string | null;
  labelEn?: string | null;
  contentVi?: string | null;
  contentEn?: string | null;
  memoryTipVi?: string | null;
}

export interface VisualSceneStateJson {
  id?: string | null;
  titleVi?: string | null;
  titleEn?: string | null;
  descriptionVi?: string | null;
  solutionColor?: string | null;
}

export interface VisualSceneJson {
  sceneType?: string | null;
  moleculeFormula?: string | null;
  highlightBond?: string | null;
  highlightColor?: string | null;
  states?: VisualSceneStateJson[] | null;
}

export interface MediaTimestampJson {
  seconds: number;
  labelVi?: string | null;
  labelEn?: string | null;
}

export interface MediaJson {
  imageUrl?: string | null;
  imageAltVi?: string | null;
  imageAltEn?: string | null;
  videoEmbedUrl?: string | null;
  videoTitleVi?: string | null;
  videoTitleEn?: string | null;
  keyTimestamps?: MediaTimestampJson[] | null;
}

export interface MediaUploadResponse {
  url: string;
  fileName: string;
  contentType: string;
  size: number;
}

export type ContentBlockType =
  | "heading"
  | "paragraph"
  | "callout"
  | "image"
  | "video"
  | "interactive_scene"
  | "game_block";

export interface ContentBlockJson {
  id?: string | null;
  type: ContentBlockType;
  textVi?: string | null;
  textEn?: string | null;
  imageUrl?: string | null;
  imageAltVi?: string | null;
  imageAltEn?: string | null;
  videoEmbedUrl?: string | null;
  videoTitleVi?: string | null;
  videoTitleEn?: string | null;
  keyTimestamps?: MediaTimestampJson[] | null;
  scene?: VisualSceneJson | null;
  interactionType?: "mcq" | "matching" | "fill_blank" | "mini_lab" | null;
  quizQuestionId?: number | null;
  config?: Record<string, unknown> | null;
}

export interface GameTemplatePresetDto {
  id: number;
  presetKey: string;
  nameVi: string;
  nameEn: string;
  interactionType: "mcq" | "matching" | "fill_blank" | "mini_lab";
  configJson: string;
  answerJson: string;
  isPublished: boolean;
}

export interface ExtraDataJson {
  atomicNumber?: number | null;
  symbol?: string | null;
  equation?: string | null;
  bondType?: string | null;
  molarMassGPerMol?: number | null;
  stateAtRoomTemperature?: string | null;
  hazard?: string | null;
  observationVi?: string | null;
  observationEn?: string | null;
  statementVi?: string | null;
  statementEn?: string | null;
  safetyNoteVi?: string | null;
  colorToken?: string | null;
}

export interface TopicDto {
  id: number;
  titleVi: string;
  titleEn: string;
  slug: string;
  grade: number;
  summaryVi?: string | null;
  summaryEn?: string | null;
  isPublished: boolean;
}

export interface LessonDto {
  id: number;
  topicId: number;
  titleVi: string;
  titleEn: string;
  slug: string;
  grade?: number | null;
  isPublished: boolean;
  analogy?: AnalogyJson | null;
  steps?: LessonStepJson[] | null;
  visualScene?: VisualSceneJson | null;
  media?: MediaJson | null;
  contentBlocks?: ContentBlockJson[] | null;
}

export interface KnowledgeEntryDto {
  id: number;
  entryType: EntryType;
  titleVi: string;
  titleEn: string;
  slug: string;
  formula?: string | null;
  summaryVi?: string | null;
  summaryEn?: string | null;
  extraData?: ExtraDataJson | null;
  isPublished: boolean;
}

export interface QuizDto {
  id: number;
  lessonId?: number | null;
  topicId?: number | null;
  promptVi: string;
  promptEn?: string | null;
  interactionType: InteractionType;
  difficulty: DifficultyLevel;
  interactionConfigJson: string;
  hintVi?: string | null;
  hintEn?: string | null;
  feedbackVi?: string | null;
  feedbackEn?: string | null;
  points: number;
  isPublished: boolean;
}

export interface QuizSubmissionRequest {
  quizQuestionId?: number | null;
  lessonId?: number | null;
  topicId?: number | null;
  sessionId?: number | null;
  assessmentStage: AssessmentStage;
  submittedAnswerJson?: string | null;
  durationSeconds: number;
}

export interface QuizSubmissionResult {
  attemptId: number;
  isCorrect: boolean;
  score: number;
  correctCount: number;
  totalQuestions: number;
  feedback?: string | null;
}

export interface AuthUser {
  userId: number;
  username: string;
  role: RoleCode;
  permissions: string[];
  accessToken: string;
  expiresAt: string;
}

export interface AuthProfile {
  userId: number;
  username: string;
  role: RoleCode;
  permissions: string[];
}

export interface RegisterRequest {
  username: string;
  email: string;
  password: string;
  fullName?: string | null;
  grade?: number | null;
}

export interface LoginRequest {
  username: string;
  password: string;
}

export interface SessionDto {
  id: number;
  sessionGuid: string;
  isGuest: boolean;
  userId?: number | null;
  grade?: number | null;
  startedAt: string;
  expiresAt?: string | null;
}

export interface McqQuizConfig {
  options?: Array<{ key: string; textVi: string; textEn?: string | null }> | null;
}

export interface MatchingQuizConfig {
  leftItems?: Array<{ id: string; text: string }> | null;
  rightItems?: Array<{ id: string; text: string }> | null;
}

export interface FillBlankQuizConfig {
  template?: string | null;
  choices?: string[] | null;
}

export interface MiniLabReagent {
  id: string;
  labelVi: string;
  resultColor?: string | null;
  observationVi?: string | null;
}

export interface MiniLabQuizConfig {
  reagents?: MiniLabReagent[] | null;
}

export interface StudentProgressDto {
  completedLessons: number;
  completedQuizzes: number;
  averageScore: number;
  attempts: Array<{
    attemptId: number;
    assessmentStage: AssessmentStage;
    score: number;
    isCorrect: boolean;
    lessonId?: number | null;
    topicId?: number | null;
    submittedAt: string;
  }>;
}

export interface AssessmentBatchDto {
  id: number;
  name: string;
  topicId?: number | null;
  lessonId?: number | null;
  grade?: number | null;
  ownerUserId?: number | null;
  isActive: boolean;
  createdAt: string;
}

export interface ProvisionStudentRequest {
  username: string;
  email: string;
  password: string;
  fullName?: string | null;
  studentCode?: string | null;
  grade?: number | null;
  batchId?: number | null;
}

export type TeachingContentType = "lesson" | "entry" | "quiz";

export interface LessonCreateRequest {
  topicId: number;
  titleVi: string;
  titleEn: string;
  slug?: string | null;
  grade?: number | null;
  summaryVi?: string | null;
  summaryEn?: string | null;
  analogy?: AnalogyJson | null;
  steps?: LessonStepJson[] | null;
  visualScene?: VisualSceneJson | null;
  media?: MediaJson | null;
  contentBlocks?: ContentBlockJson[] | null;
  isPublished: boolean;
}

export interface KnowledgeEntryCreateRequest {
  entryType: EntryType;
  titleVi: string;
  titleEn: string;
  slug?: string | null;
  summaryVi?: string | null;
  summaryEn?: string | null;
  formula?: string | null;
  imageUrl?: string | null;
  videoEmbedUrl?: string | null;
  extraData?: ExtraDataJson | null;
  isPublished: boolean;
}

export interface QuizCreateRequest {
  lessonId?: number | null;
  topicId?: number | null;
  promptVi: string;
  promptEn?: string | null;
  interactionType: "mcq" | "matching" | "fill_blank" | "mini_lab";
  difficulty: DifficultyLevel;
  interactionConfigJson: string;
  correctAnswerJson: string;
  hintVi?: string | null;
  hintEn?: string | null;
  feedbackVi?: string | null;
  feedbackEn?: string | null;
  points: number;
  isPublished: boolean;
}

export interface AssessmentBatchCreateRequest {
  name: string;
  topicId?: number | null;
  lessonId?: number | null;
  grade?: number | null;
  isActive: boolean;
}

export interface StaffCreateRequest {
  username: string;
  email: string;
  password: string;
  role: "Teacher" | "Admin";
  fullName?: string | null;
}

export interface PermissionDto {
  id: number;
  key: string;
  descriptionVi?: string | null;
  descriptionEn?: string | null;
}

export interface RolePermissionDto {
  roleId: number;
  permissionId: number;
  permission?: PermissionDto | null;
}

export interface RoleDto {
  id: number;
  name: string;
  descriptionVi?: string | null;
  descriptionEn?: string | null;
  rolePermissions?: RolePermissionDto[] | null;
}

export interface AssessmentAggregateDto {
  stage: "pre_test" | "post_test";
  attemptCount: number;
  averageScore: number;
  averageCorrectRate: number;
}

export interface LearningInteractionMetricDto {
  interactionType: string;
  count: number;
}

export interface SkknSummaryDto {
  topicId?: number | null;
  lessonId?: number | null;
  batchId?: number | null;
  assessments?: AssessmentAggregateDto[] | null;
  interactionCount?: number | null;
  learningInteractions?: LearningInteractionMetricDto[] | null;
}
