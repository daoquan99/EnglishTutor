/** Wire contracts from EnglishLiveTutor.Api minimal endpoints (camelCase JSON). */
export type AdminUser = { id: string; email: string; displayName: string; isEnabled: boolean; roles: string[] };
export type AdminRole = { id: string; name: string; description: string; permissions: string[] };
export type AiPrompt = { id: string; code: string; category: string; content: string; version: number; isEnabled: boolean; updatedAt: string | null; updatedBy: string | null };
export type TeacherVoice = { code: string; id: string; displayName: string; gender: string; persona: string; description: string; type: string; labelVi: string | null; styleVi: string | null; isRecommended: boolean; isEnabled: boolean };
