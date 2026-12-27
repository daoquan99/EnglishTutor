# EnglishLiveTutor FE – Authentication, RBAC Admin & Teacher Voices

Refactored on 2026-10-15 from the provided `frontend.zip`. The implementation targets the API contracts in `EnglishLiveTutor_Identity_RBAC_Prompts_Voices.zip` (the previously prepared BE), not an assumed unrelated backend.

## Run locally

Prerequisites: Node.js 20+, npm; .NET backend listening on `http://localhost:5000` (or update FE URL).

```powershell
cd D:\Projects\EnglishTutor\frontend
Copy-Item .env.example .env -ErrorAction SilentlyContinue
npm ci
npm run build
npm run dev
```

Open `http://localhost:5173/`.

- `/login`: login with email/password
- `/register`: create Student account; password must be **12+ characters**
- `/`: Live Tutor / Vocabulary Flashcards; requires login
- `/admin`: Admin dashboard with Users, Roles/Permissions, AI Prompts and Teacher Voices, permission-gated

`VITE_BACKEND_URL=http://localhost:5000` is the default. The backend CORS configuration in the referenced BE accepts `http://localhost:5173` and `http://127.0.0.1:5173`. If you use another port/host, configure both sides.

The **Admin account is created on the backend** by the secure bootstrap seeder (`Auth:BootstrapAdmin:Email`, `Auth:BootstrapAdmin:Password`). The public registration endpoint only creates Students; it does not create Admin accounts. Set `Jwt:Key` (32+ UTF-8 bytes) in BE user-secrets/environment; consult the backend's `README_IDENTITY_PROMPTS_TEACHER_VOICES.md`.

## Architectural layout

```
src/
  App.tsx                         # Simple location gate (/login,/register,/admin,/)
  features/
    auth/
      AuthProvider.tsx            # session & permission context
      AuthPage.tsx                # Login & Register forms
    admin/
      AdminPage.tsx               # Permission-guarded admin dashboard
    tutor/
      TutorPage.tsx               # Existing live tutor UI, preserved
      config.ts                   # CEFR and conversation mode definitions
      hooks/useThreeHubLiveSession.ts
    vocabulary/DailyVocabularyWorkspace.tsx
  shared/api/
    client.ts                     # API base, JSON client, 401 retry, refresh rotation
    contracts.ts                  # BE DTO contracts for administration/voices
  types/                          # Existing live and vocabulary DTOs
```

No new frontend libraries are required; existing React/Vite/Tailwind/Lucide/SignalR dependencies are reused. The navigation uses the History API with standard links; **configure SPA fallback to `index.html` on production hosting** so that `/admin`, `/login` and `/register` work after refresh.

## Auth lifecycle

- Login/Register use `POST /api/auth/login`, `/api/auth/register` and the BE's `{ user, tokens }` response.
- Access token stays **in JS memory**; refresh token uses **sessionStorage (current tab only)**, not permanent localStorage. Closing the tab ends the tab-scoped session; a new tab usually requires login. This is a compromise required by the existing BE, which accepts refresh tokens in JSON rather than via HttpOnly cookies.
- On load, when session refresh token exists, `POST /api/auth/refresh` restores the session.
- Before expiry (or on 401), the client runs **one concurrent refresh operation** and retries the request at most once. Changed roles/permissions are reflected after refresh. Invalid sessions return to login. Network failures do not silently clear refresh tokens.
- Logout invokes `POST /api/auth/logout` (best-effort revoke) and immediately clears local session data, including previous FE Google API key storage.
- All existing REST calls now use the central authenticated API client, and all three SignalR hubs use `accessTokenFactory`.
- The Google AI Studio API key is separate from app login; for compatibility with the BE's Gemini API it is still provided as a request field. It now stays in **sessionStorage** rather than localStorage. Avoid entering provider keys in untrusted browsers.

## Admin features and required permissions

| Section | GET | Write |
|---|---|---|
| Users | `users.read` | `users.manage` (create, enable/disable, assign/unassign roles) |
| Roles/permissions | `roles.read` | `roles.manage` (create/delete, grant/revoke) |
| AI Prompt Templates | `prompts.read` | `prompts.manage` (edit content/enable) |
| Teacher Voices | Authenticated Admin UI; voice GET is public in BE | `voices.manage` (enable/disable voice) |

Admin screen hides unavailable actions, but **server-side policies remain the security boundary**. The Admin area includes summary cards, searchable user list, role-permission matrix, prompt editor and 30-voice catalog. The Tutor selector fetches enabled voices dynamically from `/api/teacher-voices`.

## API compatibility checked from the provided BE source

- `POST /api/auth/register` `{email,displayName,password}`
- `POST /api/auth/login` `{email,password}`
- `POST /api/auth/refresh` `{refreshToken}`
- `POST /api/auth/logout` `{refreshToken}`
- `GET /api/auth/me`
- `/api/admin/users`, `/api/admin/users/{id}/enabled`, `/api/admin/users/{id}/roles/{role}`
- `/api/admin/roles`, `/api/admin/roles/{role}/permissions/{code}`, `/api/admin/permissions`
- `/api/ai-prompts`, `/api/ai-prompts/{code}`
- `/api/teacher-voices`, `/api/teacher-voices/{code}/enabled`

## Important backend limitations (security before multi-user production)

1. **Current BE conversation/learning/pronunciation endpoints and hubs are not consistently `RequireAuthorization`-protected.** A FE route guard is not a substitute for backend authorization. Enforce `.RequireAuthorization()` on relevant BE endpoints and hubs, and check resource ownership on every read/write.
2. **DailyLearningEndpoints currently uses `"default-learner"` for all users.** This will mix learning data across accounts until BE handlers use `ICurrentUser`/`UserId` and filter by owner. Similar ownership review is needed for conversations and assessments.
3. The existing BE still accepts Google AI Studio keys sent by the FE in request bodies. If deploying publicly, prefer server-managed encrypted provider credentials and never store personal provider keys in JS-accessible long-lived storage.
4. Refresh tokens in `sessionStorage` can be accessed by injected scripts. For higher assurance, update the BE for Secure HttpOnly SameSite cookies plus CSRF defenses and adapt the client.
5. Production deployments must use HTTPS for the BE and SignalR; configure CORS and SPA fallback carefully.

## Verification

- TypeScript/TSX syntax transpilation: **13 source files passed** with no syntax diagnostics.
- Mocked auth client smoke test: **passed** login response handling, Authorization header, serialized concurrent refresh rotation, and logout.
- `npm run build`: **not completed in this sandbox**. Dependencies were unavailable; `npm ci` failed due to npm registry DNS `EAI_AGAIN`. Run the full build and browser/BE integration tests locally. Do not treat this archive as a verified production deployment.

Suggested manual QA: Register -> login -> reload -> auto refresh -> dashboard, Admin -> Users -> disable/enable -> Roles permission toggle -> Prompts save -> Voices toggle -> Tutor voice dropdown -> 3 SignalR hubs -> Logout -> Login. Also test 401/403 and expired refresh tokens.
