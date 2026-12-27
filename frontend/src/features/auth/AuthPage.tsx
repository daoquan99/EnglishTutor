import { useState } from 'react';
import type { FormEvent } from 'react';
import { ArrowRight, BookOpenCheck, Eye, EyeOff, LockKeyhole, Mail, UserRound, Sparkles } from 'lucide-react';
import { useAuth } from './AuthProvider';

export default function AuthPage({ mode, onChangeMode }: { mode: 'login' | 'register'; onChangeMode: (mode: 'login' | 'register') => void }) {
  const { login, register, loading, error, dismissError } = useAuth();
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [displayName, setDisplayName] = useState('');
  const [visible, setVisible] = useState(false);
  const [localError, setLocalError] = useState('');
  const creating = mode === 'register';

  const submit = async (e: FormEvent<HTMLFormElement>) => {
    e.preventDefault(); setLocalError(''); dismissError();
    if (creating && password.length < 12) { setLocalError('Mật khẩu phải có ít nhất 12 ký tự.'); return; }
    try {
      if (creating) await register(email.trim(), displayName.trim(), password);
      else await login(email.trim(), password);
    } catch { /* Provider displays the server message. */ }
  };

  return (
    <div className="auth-page min-h-screen grid lg:grid-cols-2 bg-[#f7f9f5] text-[#173b30]">
      <div className="hidden lg:flex relative overflow-hidden min-h-screen bg-[#173d34] text-white flex-col justify-between p-14 xl:p-20">
        <div className="absolute -right-28 top-12 w-96 h-96 rounded-full border-[55px] border-white/5" />
        <div className="absolute -left-28 bottom-4 w-72 h-72 rounded-full bg-[#bfe7d3]/10 blur-2xl" />
        <img src="/assets/brand/logo-horizontal.svg" alt="English Live Tutor" className="relative h-12 w-fit bg-white/95 p-2 rounded-xl" />
        <div className="relative max-w-xl">
          <span className="inline-flex items-center gap-2 text-sm px-4 py-2 bg-white/10 rounded-full"><Sparkles size={16}/> Learn, speak, grow</span>
          <h1 className="text-5xl xl:text-6xl tracking-tight font-extrabold mt-8 leading-tight">Tiếng Anh tốt hơn,<br/><span className="text-[#b7efd4]">mỗi ngày một chút.</span></h1>
          <p className="text-white/75 mt-7 text-lg leading-relaxed">Luyện nói trực tiếp với AI Teacher, ghi nhớ từ vựng bằng flashcard và theo dõi tiến bộ trên một không gian học tập.</p>
          <div className="mt-10 flex flex-wrap gap-3"><span className="auth-chip">AI Live Tutor</span><span className="auth-chip">CEFR A1–C2</span><span className="auth-chip">Smart Flashcards</span></div>
        </div>
        <p className="relative text-sm text-white/50">EnglishLiveTutor · Your personal English practice space</p>
      </div>
      <div className="flex items-center justify-center p-5 sm:p-10">
        <div className="w-full max-w-md bg-white lg:bg-transparent rounded-3xl p-6 sm:p-9 lg:p-0 shadow-lg lg:shadow-none">
          <div className="lg:hidden mb-10"><img src="/assets/brand/logo-horizontal.svg" alt="English Live Tutor" className="h-12"/></div>
          <div className="w-12 h-12 rounded-2xl bg-[#e1f1e8] grid place-items-center mb-7"><BookOpenCheck size={25}/></div>
          <p className="text-xs font-bold uppercase tracking-[.18em] text-[#47816e]">Welcome to EnglishLiveTutor</p>
          <h2 className="font-extrabold text-3xl mt-3 mb-2">{creating ? 'Tạo tài khoản mới' : 'Đăng nhập'}</h2>
          <p className="text-[#668278] mb-8">{creating ? 'Bắt đầu hành trình luyện nói và ghi nhớ từ vựng.' : 'Tiếp tục hành trình học tiếng Anh của bạn.'}</p>
          <form onSubmit={submit} className="space-y-5">
            {creating && <label className="block"><span className="auth-label">Tên hiển thị</span><span className="auth-input-wrap"><UserRound size={18}/><input required maxLength={160} value={displayName} onChange={e => setDisplayName(e.target.value)} placeholder="Tên của bạn" autoComplete="name"/></span></label>}
            <label className="block"><span className="auth-label">Địa chỉ email</span><span className="auth-input-wrap"><Mail size={18}/><input type="email" required value={email} onChange={e => setEmail(e.target.value)} placeholder="you@example.com" autoComplete="email"/></span></label>
            <label className="block"><span className="auth-label">Mật khẩu</span><span className="auth-input-wrap"><LockKeyhole size={18}/><input type={visible ? 'text' : 'password'} required minLength={creating ? 12 : undefined} value={password} onChange={e => setPassword(e.target.value)} placeholder={creating ? 'Ít nhất 12 ký tự' : 'Nhập mật khẩu'} autoComplete={creating ? 'new-password' : 'current-password'}/><button type="button" aria-label={visible ? 'Ẩn mật khẩu' : 'Hiện mật khẩu'} onClick={() => setVisible(v => !v)}>{visible ? <EyeOff size={18}/> : <Eye size={18}/>}</button></span></label>
            {(localError || error) && <div role="alert" className="text-sm p-3 rounded-xl border border-red-200 bg-red-50 text-red-700">{localError || error}</div>}
            <button disabled={loading} type="submit" className="auth-primary w-full mt-3">{loading ? 'Đang xử lý...' : creating ? 'Đăng ký tài khoản' : 'Đăng nhập'} <ArrowRight size={18}/></button>
          </form>
          <p className="mt-9 text-center text-sm text-[#6b8279]">{creating ? 'Đã có tài khoản?' : 'Bạn chưa có tài khoản?'}{' '}<button type="button" className="font-bold text-[#205642] hover:underline" onClick={() => { setLocalError(''); dismissError(); onChangeMode(creating ? 'login' : 'register'); }}>{creating ? 'Đăng nhập' : 'Đăng ký miễn phí'}</button></p>
          <p className="text-xs text-[#81968c] mt-8 text-center">Tài khoản quản trị được tạo bằng cấu hình bootstrap Admin trên backend.</p>
        </div>
      </div>
    </div>
  );
}
