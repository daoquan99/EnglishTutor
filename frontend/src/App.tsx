import { useEffect, useState } from 'react';
import { AuthProvider, useAuth } from './features/auth/AuthProvider';
import AuthPage from './features/auth/AuthPage';
import AdminPage from './features/admin/AdminPage';
import TutorPage from './features/tutor/TutorPage';

function usePath() {
  const [path, setPath] = useState(window.location.pathname);
  useEffect(() => {
    const onNavigation = () => setPath(window.location.pathname);
    window.addEventListener('popstate', onNavigation);
    return () => window.removeEventListener('popstate', onNavigation);
  }, []);
  const navigate = (next: string) => { window.history.pushState(null, '', next); setPath(next); };
  return { path, navigate };
}

function Gate() {
  const { user, initializing, error, can } = useAuth();
  const { path, navigate } = usePath();
  const isRegistration = path === '/register';
  const adminAccess = ['users.read', 'users.manage', 'roles.read', 'roles.manage', 'prompts.read', 'prompts.manage', 'voices.manage'].some(can);

  useEffect(() => {
    if (user && (path === '/login' || path === '/register')) navigate('/');
  }, [user, path]);

  if (initializing) return <div className="min-h-screen grid place-items-center bg-[#f5f9f5] text-[#275342]"><div className="text-center"><img src="/assets/brand/logo-horizontal.svg" alt="EnglishLiveTutor" className="h-12 mx-auto mb-5"/><p className="font-semibold">Đang khôi phục phiên đăng nhập…</p></div></div>;
  if (!user) return <AuthPage mode={isRegistration ? 'register' : 'login'} onChangeMode={mode => navigate(`/${mode}`)}/>;
  if (path.startsWith('/admin')) {
    if (!adminAccess) return <div className="min-h-screen grid place-items-center p-6 bg-slate-50"><div className="text-center max-w-sm"><h1 className="text-2xl font-bold mb-3">403 · Không có quyền truy cập</h1><p className="text-slate-500 mb-5">Tài khoản của bạn chưa được cấp quyền quản trị.</p><a href="/" className="auth-primary inline-flex">Về trang học</a></div></div>;
    return <AdminPage/>;
  }
  return <TutorPage key={user.id}/>;
}

export default function App() { return <AuthProvider><Gate/></AuthProvider>; }
