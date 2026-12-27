import { createContext, useCallback, useContext, useEffect, useMemo, useState } from 'react';
import type { ReactNode } from 'react';
import { authRequest, clearSession, listenForSessionLoss, listenForSessionUpdate, restoreSession, revokeAndClear, saveSession } from '../../shared/api/client';
import type { AuthUser } from '../../shared/api/client';

type AuthContextValue = {
  user: AuthUser | null;
  initializing: boolean;
  loading: boolean;
  error: string;
  login: (email: string, password: string) => Promise<void>;
  register: (email: string, displayName: string, password: string) => Promise<void>;
  logout: () => Promise<void>;
  can: (permission: string) => boolean;
  dismissError: () => void;
};

const AuthContext = createContext<AuthContextValue | null>(null);
let startupPromise: ReturnType<typeof restoreSession> | null = null;

export function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<AuthUser | null>(null);
  const [initializing, setInitializing] = useState(true);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');

  useEffect(() => {
    let active = true;
    const unsubscribe = listenForSessionLoss(() => { if (active) setUser(null); });
    const unsubscribeUpdate = listenForSessionUpdate(nextUser => { if (active) setUser(nextUser); });
    if (!startupPromise) startupPromise = restoreSession();
    startupPromise.then(result => { if (active) setUser(result?.user ?? null); })
      .catch(err => { if (active) setError(err instanceof Error ? err.message : 'Lỗi khi kết nối máy chủ.'); })
      .finally(() => { if (active) setInitializing(false); startupPromise = null; });
    return () => { active = false; unsubscribe(); unsubscribeUpdate(); };
  }, []);

  const authenticate = useCallback(async (path: 'register' | 'login', payload: object) => {
    setError(''); setLoading(true);
    try {
      const result = await authRequest(path, payload);
      saveSession(result);
      setUser(result.user);
    } catch (e) {
      const message = e instanceof Error ? e.message : 'Không thể xác thực tài khoản.';
      setError(message);
      throw e;
    } finally { setLoading(false); }
  }, []);

  const logout = useCallback(async () => {
    setUser(null); setError('');
    await revokeAndClear();
  }, []);

  const value = useMemo<AuthContextValue>(() => ({
    user, initializing, loading, error,
    login: (email, password) => authenticate('login', { email, password }),
    register: (email, displayName, password) => authenticate('register', { email, displayName, password }),
    logout,
    can: permission => Boolean(user?.permissions?.includes(permission)),
    dismissError: () => setError(''),
  }), [user, initializing, loading, error, authenticate, logout]);

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

export function useAuth(): AuthContextValue {
  const auth = useContext(AuthContext);
  if (!auth) throw new Error('useAuth requires AuthProvider');
  return auth;
}
