/** Central HTTP client. Access tokens stay in memory; rotating refresh token is tab-scoped. */
export const API_BASE = (import.meta.env.VITE_BACKEND_URL || 'http://localhost:5000').replace(/\/$/, '');
const REFRESH_KEY = 'english_live_tutor_refresh_token';

export class ApiError extends Error {
  constructor(public readonly status: number, message: string) { super(message); this.name = 'ApiError'; }
}

export type AuthUser = { id: string; email: string; displayName: string; roles: string[]; permissions: string[] };
export type AuthResult = { user: AuthUser; tokens: { accessToken: string; refreshToken: string; accessTokenExpiresAt: string; refreshTokenExpiresAt: string } };

let accessToken: string | null = null;
let accessExpires = 0;
let refreshInFlight: Promise<AuthResult | null> | null = null;
let onSessionLost: (() => void) | null = null;
let onSessionUpdated: ((user: AuthUser) => void) | null = null;

export function listenForSessionLoss(listener: () => void) {
  onSessionLost = listener;
  return () => { if (onSessionLost === listener) onSessionLost = null; };
}

export function listenForSessionUpdate(listener: (user: AuthUser) => void) {
  onSessionUpdated = listener;
  return () => { if (onSessionUpdated === listener) onSessionUpdated = null; };
}

export function saveSession(result: AuthResult) {
  accessToken = result.tokens.accessToken;
  accessExpires = Date.parse(result.tokens.accessTokenExpiresAt);
  sessionStorage.setItem(REFRESH_KEY, result.tokens.refreshToken);
  onSessionUpdated?.(result.user);
}

export function clearSession() {
  accessToken = null;
  accessExpires = 0;
  sessionStorage.removeItem(REFRESH_KEY);
}

export function getRefreshToken() { return sessionStorage.getItem(REFRESH_KEY); }

async function getErrorMessage(res: Response): Promise<string> {
  if (res.status === 401) return 'Phiên đăng nhập không hợp lệ hoặc đã hết hạn.';
  if (res.status === 403) return 'Bạn không có quyền thực hiện thao tác này.';
  if (res.status === 429) return 'Quá nhiều yêu cầu. Vui lòng thử lại sau.';
  try {
    const value: unknown = await res.json();
    if (value && typeof value === 'object') {
      const payload = value as Record<string, unknown>;
      if (typeof payload.error === 'string') return payload.error;
      if (typeof payload.detail === 'string') return payload.detail;
      if (typeof payload.title === 'string') return payload.title;
    }
  } catch { /* Empty error body */ }
  return `Yêu cầu thất bại (HTTP ${res.status}).`;
}

async function parseResponse<T>(response: Response): Promise<T> {
  if (!response.ok) throw new ApiError(response.status, await getErrorMessage(response));
  if (response.status === 204) return undefined as T;
  return await response.json() as T;
}

async function renew(): Promise<AuthResult | null> {
  if (refreshInFlight) return refreshInFlight;
  const refreshToken = getRefreshToken();
  if (!refreshToken) return null;
  refreshInFlight = (async () => {
    try {
      const res = await fetch(`${API_BASE}/api/auth/refresh`, {
        method: 'POST', headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ refreshToken }),
      });
      if (!res.ok) {
        // Keep tab session on temporary server/network failures; clear only invalid tokens.
        if (res.status === 400 || res.status === 401 || res.status === 403) {
          clearSession(); onSessionLost?.();
          return null;
        }
        throw new ApiError(res.status, await getErrorMessage(res));
      }
      const result = await parseResponse<AuthResult>(res);
      saveSession(result);
      return result;
    } catch (error) {
      if (error instanceof ApiError) throw error;
      throw new Error('Không thể kết nối máy chủ để làm mới phiên đăng nhập.');
    }
  })().finally(() => { refreshInFlight = null; });
  return refreshInFlight;
}

export async function restoreSession(): Promise<AuthResult | null> { return renew(); }

/** Called by SignalR accessTokenFactory; refresh happens before hub negotiation. */
export async function validAccessToken(): Promise<string> {
  if (accessToken && Date.now() < accessExpires - 45_000) return accessToken;
  const result = await renew();
  if (!result) throw new ApiError(401, 'Vui lòng đăng nhập lại.');
  return result.tokens.accessToken;
}

type ApiFetchOptions = RequestInit & { public?: boolean };

export async function apiFetch(path: string, options: ApiFetchOptions = {}): Promise<Response> {
  const { public: isPublic = false, ...init } = options;
  const send = async (token: string | null): Promise<Response> => {
    const headers = new Headers(init.headers);
    if (init.body !== undefined && !(init.body instanceof FormData) && !headers.has('Content-Type')) {
      headers.set('Content-Type', 'application/json');
    }
    if (token) headers.set('Authorization', `Bearer ${token}`);
    return fetch(`${API_BASE}${path}`, { ...init, headers });
  };
  if (isPublic) return send(null);
  const token = await validAccessToken();
  let response = await send(token);
  if (response.status === 401) {
    // JWT may have expired between read and request; perform one serialized rotation.
    const next = accessToken !== token && accessToken ? accessToken : (await renew())?.tokens.accessToken;
    if (next) response = await send(next);
    if (response.status === 401) {
      clearSession(); onSessionLost?.();
    }
  }
  return response;
}

export async function apiJson<T>(path: string, options?: ApiFetchOptions): Promise<T> {
  return parseResponse<T>(await apiFetch(path, options));
}

export async function authRequest(path: 'register' | 'login', payload: object): Promise<AuthResult> {
  return apiJson<AuthResult>(`/api/auth/${path}`, { method: 'POST', body: JSON.stringify(payload), public: true });
}

export async function revokeAndClear(): Promise<void> {
  const token = getRefreshToken();
  // Clear locally first, even when the backend is unavailable.
  clearSession();
  sessionStorage.removeItem('lingomint_api_key');
  localStorage.removeItem('lingomint_api_key'); // legacy key from the previous frontend
  if (token) {
    try { await apiJson<void>('/api/auth/logout', { method: 'POST', public: true, body: JSON.stringify({ refreshToken: token }) }); }
    catch { /* Local session is already cleared. */ }
  }
}
