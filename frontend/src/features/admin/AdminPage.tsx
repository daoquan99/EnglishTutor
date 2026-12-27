import { useCallback, useEffect, useMemo, useState } from 'react';
import type { FormEvent, ReactNode } from 'react';
import { Activity, ArrowLeft, Check, ChevronRight, CircleAlert, LayoutDashboard, LoaderCircle, LockKeyhole, LogOut, MessageSquareText, Plus, RefreshCw, Shield, SlidersHorizontal, Users, Volume2, X } from 'lucide-react';
import { apiJson } from '../../shared/api/client';
import { useAuth } from '../auth/AuthProvider';

import type { AdminUser, AdminRole, AiPrompt, TeacherVoice } from '../../shared/api/contracts';
type Tab = 'overview' | 'users' | 'roles' | 'prompts' | 'voices';
type Data = { users: AdminUser[]; roles: AdminRole[]; permissions: string[]; prompts: AiPrompt[]; voices: TeacherVoice[] };
const EMPTY: Data = { users: [], roles: [], permissions: [], prompts: [], voices: [] };
const tabs: { id: Tab; name: string; Icon: typeof Users; permission?: string }[] = [
  { id: 'overview', name: 'Tổng quan', Icon: LayoutDashboard },
  { id: 'users', name: 'Người dùng', Icon: Users, permission: 'users.read' },
  { id: 'roles', name: 'Vai trò & quyền', Icon: Shield, permission: 'roles.read' },
  { id: 'prompts', name: 'AI Prompt Templates', Icon: MessageSquareText, permission: 'prompts.read' },
  { id: 'voices', name: 'Teacher Voices', Icon: Volume2 },
];

function Pill({ children, good }: { children: ReactNode; good?: boolean }) {
  return <span className={`admin-pill ${good === undefined ? 'bg-slate-100 text-slate-600' : good ? 'bg-emerald-100 text-emerald-700' : 'bg-rose-100 text-rose-700'}`}>{children}</span>;
}
function PageTitle({ kicker, title, subtitle, action }: { kicker: string; title: string; subtitle?: string; action?: ReactNode }) {
  return <div className="flex flex-wrap gap-4 items-end justify-between mb-7"><div><p className="text-xs font-bold tracking-[.16em] uppercase text-emerald-700">{kicker}</p><h1 className="text-2xl sm:text-3xl font-extrabold text-[#19392e] mt-2">{title}</h1>{subtitle && <p className="text-sm text-slate-500 mt-2">{subtitle}</p>}</div>{action}</div>;
}
function Empty({ value = 'Chưa có dữ liệu.' }: { value?: string }) { return <div className="p-10 text-center text-slate-500">{value}</div>; }

export default function AdminPage() {
  const { user, can, logout } = useAuth();
  const allowedTabs = useMemo(() => tabs.filter(t => !t.permission || can(t.permission)), [can]);
  const [tab, setTab] = useState<Tab>('overview');
  const [data, setData] = useState<Data>(EMPTY);
  const [loading, setLoading] = useState(true);
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState('');
  const [notice, setNotice] = useState('');
  const [dialog, setDialog] = useState<'user' | 'role' | 'permission' | null>(null);
  const [newUser, setNewUser] = useState({ email: '', displayName: '', password: '', role: 'Student' });
  const [newRole, setNewRole] = useState({ name: '', description: '' });
  const [newPermission, setNewPermission] = useState({ code: '', description: '' });
  const [editPrompt, setEditPrompt] = useState<AiPrompt | null>(null);
  const [promptContent, setPromptContent] = useState('');
  const [promptEnabled, setPromptEnabled] = useState(true);
  const [search, setSearch] = useState('');

  const load = useCallback(async () => {
    setLoading(true); setError('');
    try {
      const [users, roles, permissions, prompts, voices] = await Promise.all([
        can('users.read') ? apiJson<AdminUser[]>('/api/admin/users') : Promise.resolve([]),
        can('roles.read') ? apiJson<AdminRole[]>('/api/admin/roles') : Promise.resolve([]),
        can('roles.read') ? apiJson<string[]>('/api/admin/permissions') : Promise.resolve([]),
        can('prompts.read') ? apiJson<AiPrompt[]>('/api/ai-prompts') : Promise.resolve([]),
        apiJson<TeacherVoice[]>('/api/teacher-voices'),
      ]);
      setData({ users, roles, permissions, prompts, voices });
    } catch (e) { setError(e instanceof Error ? e.message : 'Không thể tải dữ liệu quản trị.'); }
    finally { setLoading(false); }
  }, [can]);

  useEffect(() => { void load(); }, [load]);

  const mutate = async (path: string, method: 'PUT' | 'POST' | 'DELETE', body?: object, message = 'Đã cập nhật thành công.') => {
    setBusy(true); setError(''); setNotice('');
    try {
      await apiJson<unknown>(path, { method, ...(body === undefined ? {} : { body: JSON.stringify(body) }) });
      setNotice(message);
      await load();
      return true;
    } catch (e) { setError(e instanceof Error ? e.message : 'Thao tác thất bại.'); return false; }
    finally { setBusy(false); }
  };

  const create = async (e: FormEvent<HTMLFormElement>) => {
    e.preventDefault();
    if (dialog === 'user' && newUser.password.length < 12) { setError('Mật khẩu phải có ít nhất 12 ký tự.'); return; }
    const action = dialog === 'user' ? ['/api/admin/users', newUser] as const
      : dialog === 'role' ? ['/api/admin/roles', newRole] as const
      : ['/api/admin/permissions', newPermission] as const;
    if (await mutate(action[0], 'POST', action[1], 'Tạo mới thành công.')) {
      setDialog(null); setNewUser({ email: '', displayName: '', password: '', role: 'Student' });
      setNewRole({ name: '', description: '' }); setNewPermission({ code: '', description: '' });
    }
  };
  const savePrompt = async () => {
    if (!editPrompt) return;
    if (await mutate(`/api/ai-prompts/${encodeURIComponent(editPrompt.code)}`, 'PUT',
      { content: promptContent, isEnabled: promptEnabled }, 'Đã lưu phiên bản prompt mới.')) setEditPrompt(null);
  };

  const current = allowedTabs.find(t => t.id === tab) ? tab : 'overview';
  const admins = data.users.filter(x => x.roles.includes('Admin')).length;
  const visibleUsers = data.users.filter(x => `${x.displayName} ${x.email} ${x.roles.join(' ')}`.toLowerCase().includes(search.toLowerCase()));
  const visiblePrompts = data.prompts.filter(x => `${x.code} ${x.category}`.toLowerCase().includes(search.toLowerCase()));
  const visibleVoices = data.voices.filter(x => `${x.displayName} ${x.persona} ${x.gender}`.toLowerCase().includes(search.toLowerCase()));
  const changeTab = (newTab: Tab) => { setTab(newTab); setSearch(''); setError(''); setNotice(''); };
  const requestDelete = async (kind: 'role' | 'permission', name: string) => {
    if (!window.confirm(`Xóa mềm ${kind === 'role' ? 'vai trò' : 'quyền'} "${name}"?`)) return;
    await mutate(`/api/admin/${kind === 'role' ? 'roles' : 'permissions'}/${encodeURIComponent(name)}`, 'DELETE');
  };

  return (
    <div className="admin-page min-h-screen bg-[#f5f7f5] text-[#243c33] lg:flex">
      <aside className="admin-sidebar bg-[#183a30] text-white lg:w-64 shrink-0 flex flex-col lg:min-h-screen">
        <a href="/" className="px-6 py-7 border-b border-white/10 block"><img src="/assets/brand/logo-horizontal.svg" alt="EnglishLiveTutor" className="h-11 max-w-full bg-white/95 p-2 rounded-lg" /><span className="text-[11px] tracking-[.22em] text-white/60 uppercase block mt-3">Administration</span></a>
        <nav aria-label="Admin navigation" className="flex lg:flex-col overflow-x-auto gap-1 p-3 flex-1">
          {allowedTabs.map(item => <button type="button" key={item.id} onClick={() => changeTab(item.id)} className={`admin-nav ${current === item.id ? 'admin-nav-active' : ''}`}><item.Icon size={18}/><span className="whitespace-nowrap">{item.name}</span>{current === item.id && <ChevronRight size={15} className="ml-auto hidden lg:block"/>}</button>)}
        </nav>
        <div className="hidden lg:block p-4 border-t border-white/10"><p className="text-sm font-semibold truncate">{user?.displayName}</p><p className="text-xs text-white/55 truncate">{user?.email}</p><button type="button" onClick={() => void logout()} className="mt-4 text-xs text-white/70 hover:text-white flex items-center gap-2"><LogOut size={15}/> Đăng xuất</button></div>
      </aside>
      <div className="min-w-0 flex-1">
        <header className="min-h-20 bg-white/80 border-b border-slate-200 flex items-center justify-between gap-4 px-5 sm:px-9"><a href="/" className="flex items-center gap-2 text-sm text-[#416b58] font-semibold hover:underline"><ArrowLeft size={17}/> Quay lại học</a><div className="flex gap-3 items-center"><Pill good>Admin console</Pill><button title="Tải lại dữ liệu" onClick={() => void load()} disabled={loading} className="admin-icon-button"><RefreshCw size={18} className={loading ? 'animate-spin' : ''}/></button><span className="w-9 h-9 rounded-full bg-[#d7ede1] grid place-items-center font-bold">{user?.displayName?.charAt(0).toUpperCase()}</span></div></header>
        <main className="max-w-7xl mx-auto px-4 sm:px-9 py-9">
          {error && <div role="alert" className="admin-alert bg-rose-50 border-rose-200 text-rose-700"><CircleAlert size={18}/> {error}<button className="ml-auto" aria-label="Đóng" onClick={() => setError('')}><X size={17}/></button></div>}
          {notice && <div role="status" className="admin-alert bg-emerald-50 border-emerald-200 text-emerald-700"><Check size={18}/> {notice}<button className="ml-auto" aria-label="Đóng" onClick={() => setNotice('')}><X size={17}/></button></div>}
          {loading && <p className="mb-5 text-sm text-slate-500 flex items-center gap-2"><LoaderCircle size={16} className="animate-spin"/> Đang tải dữ liệu…</p>}
          {current === 'overview' && <>
            <PageTitle kicker="Dashboard" title="Trung tâm quản trị" subtitle="Theo dõi tài khoản, phân quyền và cấu hình AI Teacher."/>
            <div className="grid sm:grid-cols-2 xl:grid-cols-4 gap-4 mb-8">{[
              { label: 'Người dùng', value: can('users.read') ? data.users.length : '—', icon: Users },
              { label: 'Quản trị viên', value: can('users.read') ? admins : '—', icon: Shield },
              { label: 'AI Prompts', value: can('prompts.read') ? data.prompts.length : '—', icon: MessageSquareText },
              { label: 'Giọng Teacher', value: data.voices.filter(v => v.isEnabled).length, icon: Volume2 },
            ].map(x => <div key={x.label} className="admin-panel p-6"><div className="flex justify-between text-slate-500 text-sm"><span>{x.label}</span><x.icon size={19}/></div><p className="text-4xl font-extrabold text-[#1f5140] mt-4">{x.value}</p></div>)}</div>
            <div className="admin-panel p-7"><div className="flex items-center gap-2 mb-4"><Activity size={21}/><h2 className="text-lg font-bold">Thao tác nhanh</h2></div><div className="flex flex-wrap gap-3">{allowedTabs.filter(x => x.id !== 'overview').map(x => <button key={x.id} className="admin-secondary" onClick={() => changeTab(x.id)}><x.Icon size={17}/>{x.name}<ChevronRight size={15}/></button>)}</div><p className="text-xs text-slate-500 mt-6">Các mục và nút thao tác chỉ hiển thị theo permissions của tài khoản. Backend xác thực tất cả quyền truy cập.</p></div>
          </>}
          {current === 'users' && <>
            <PageTitle kicker="Identity" title="Quản lý người dùng" subtitle="Kích hoạt tài khoản và gán vai trò cho từng người dùng." action={can('users.manage') && <button className="admin-primary" onClick={() => setDialog('user')}><Plus size={17}/> Thêm người dùng</button>}/>
            <input className="admin-input max-w-md mb-5" placeholder="Tìm tên, email hoặc vai trò…" value={search} onChange={e => setSearch(e.target.value)}/>
            <div className="admin-panel overflow-x-auto"><table className="admin-table"><thead><tr><th>Người dùng</th><th>Vai trò</th><th>Trạng thái</th>{can('users.manage') && <th>Thao tác</th>}</tr></thead><tbody>{visibleUsers.map(u => <tr key={u.id}><td><div className="font-semibold">{u.displayName}</div><div className="text-xs text-slate-500">{u.email}</div></td><td><div className="flex flex-wrap gap-1">{u.roles.map(r => <Pill key={r}>{r}</Pill>)}</div></td><td><Pill good={u.isEnabled}>{u.isEnabled ? 'Đang hoạt động' : 'Đã khóa'}</Pill></td>{can('users.manage') && <td><div className="flex flex-wrap items-center gap-2"><button disabled={busy || u.id === user?.id} title={u.id === user?.id ? 'Không thể tự khóa tài khoản' : ''} className="admin-secondary admin-small" onClick={() => void mutate(`/api/admin/users/${u.id}/enabled`, 'PUT', { enabled: !u.isEnabled })}>{u.isEnabled ? 'Khóa' : 'Mở khóa'}</button><select aria-label={`Gán hoặc gỡ role cho ${u.displayName}`} className="admin-input !w-auto !py-1.5" value="" onChange={e => { const [operation, role] = e.target.value.split(':'); if (role) void mutate(`/api/admin/users/${u.id}/roles/${encodeURIComponent(role)}`, 'PUT', { assigned: operation === 'add' }); }}><option value="">Vai trò…</option>{data.roles.flatMap(r => [{ value: `add:${r.name}`, label: `+ ${r.name}`, disabled: u.roles.includes(r.name) }, { value: `remove:${r.name}`, label: `− ${r.name}`, disabled: !u.roles.includes(r.name) || (u.id === user?.id && r.name === 'Admin') }]).map(x => <option key={x.value} value={x.value} disabled={x.disabled}>{x.label}</option>)}</select></div></td>}</tr>)}</tbody></table>{!visibleUsers.length && <Empty/>}</div>
          </>}
          {current === 'roles' && <>
            <PageTitle kicker="RBAC" title="Vai trò & Permissions" subtitle="Kiểm soát quyền truy cập hệ thống theo role." action={can('roles.manage') && <div className="flex gap-2"><button className="admin-secondary" onClick={() => setDialog('permission')}><Plus size={16}/> Permission</button><button className="admin-primary" onClick={() => setDialog('role')}><Plus size={16}/> Role</button></div>}/>
            <div className="space-y-4">{data.roles.map(role => <div className="admin-panel p-5 sm:p-6" key={role.id}><div className="flex gap-3 justify-between items-start"><div><h3 className="font-bold text-lg">{role.name}</h3><p className="text-sm text-slate-500 mt-1">{role.description}</p></div>{can('roles.manage') && role.name !== 'Admin' && role.name !== 'Student' && <button className="admin-icon-button text-rose-700" title="Xóa role" onClick={() => void requestDelete('role', role.name)}><X size={17}/></button>}</div><div className="flex flex-wrap mt-4 gap-2">{data.permissions.map(p => <label key={p} className={`admin-permission ${role.permissions.includes(p) ? 'admin-permission-on' : ''}`}><input type="checkbox" checked={role.permissions.includes(p)} disabled={!can('roles.manage') || busy} onChange={e => void mutate(`/api/admin/roles/${encodeURIComponent(role.name)}/permissions/${encodeURIComponent(p)}`, 'PUT', { granted: e.target.checked })}/>{p}</label>)}</div></div>)}{!data.roles.length && <Empty/>}</div>
            {can('roles.manage') && <div className="admin-panel p-6 mt-6"><h3 className="font-bold mb-4">Permission có trong hệ thống</h3><div className="flex flex-wrap gap-2">{data.permissions.map(p => <span key={p} className="inline-flex items-center gap-2"><Pill>{p}</Pill><button disabled={busy} title={`Xóa permission ${p}`} onClick={() => void requestDelete('permission', p)} className="text-rose-500 hover:text-rose-800"><X size={15}/></button></span>)}</div></div>}
          </>}
          {current === 'prompts' && <>
            <PageTitle kicker="AI configuration" title="AI Prompt Templates" subtitle="Chỉnh sửa prompt lưu trong database. Cập nhật tạo phiên bản mới theo backend."/>
            <input className="admin-input max-w-md mb-5" placeholder="Tìm theo code hoặc category…" value={search} onChange={e => setSearch(e.target.value)}/>
            <div className="admin-panel overflow-x-auto"><table className="admin-table"><thead><tr><th>Prompt</th><th>Danh mục</th><th>Version</th><th>Trạng thái</th><th></th></tr></thead><tbody>{visiblePrompts.map(p => <tr key={p.id}><td className="font-semibold">{p.code}<p className="text-xs text-slate-400 font-normal truncate max-w-xs mt-1">{p.content.slice(0, 120)}</p></td><td>{p.category}</td><td>v{p.version}</td><td><Pill good={p.isEnabled}>{p.isEnabled ? 'Enabled' : 'Disabled'}</Pill></td><td>{can('prompts.manage') && <button className="admin-secondary admin-small" onClick={() => { setEditPrompt(p); setPromptContent(p.content); setPromptEnabled(p.isEnabled); }}><SlidersHorizontal size={14}/> Chỉnh sửa</button>}</td></tr>)}</tbody></table>{!visiblePrompts.length && <Empty/>}</div>
          </>}
          {current === 'voices' && <>
            <PageTitle kicker="Gemini Live" title="Teacher Voices" subtitle="Danh sách 30 giọng nói đọc trực tiếp từ database."/>
            <input className="admin-input max-w-md mb-5" placeholder="Tìm theo tên, persona hoặc giới tính…" value={search} onChange={e => setSearch(e.target.value)}/>
            <div className="grid md:grid-cols-2 xl:grid-cols-3 gap-4">{visibleVoices.map(v => <div key={v.code} className="admin-panel p-5 flex gap-4"><div className="w-12 h-12 shrink-0 rounded-2xl bg-[#e2f2e7] text-[#2c7152] grid place-items-center"><Volume2 size={22}/></div><div className="flex-1 min-w-0"><div className="flex flex-wrap gap-1 items-center"><b>{v.displayName}</b>{v.isRecommended && <Pill good>Recommended</Pill>}</div><p className="text-sm text-slate-600 mt-1">{v.labelVi || `${v.gender} · ${v.persona}`}</p><p className="text-xs text-slate-500 mt-2">{v.styleVi || v.description}</p><div className="mt-4 flex justify-between items-center"><Pill good={v.isEnabled}>{v.isEnabled ? 'Enabled' : 'Disabled'}</Pill>{can('voices.manage') && <label className="flex items-center gap-2 text-xs cursor-pointer"><input type="checkbox" disabled={busy} checked={v.isEnabled} onChange={e => void mutate(`/api/teacher-voices/${encodeURIComponent(v.code)}/enabled`, 'PUT', { isEnabled: e.target.checked })}/> Bật giọng</label>}</div></div></div>)}{!visibleVoices.length && <Empty/>}</div>
          </>}
        </main>
      </div>
      {dialog && <div className="admin-modal-backdrop" role="dialog" aria-modal="true" aria-label="Tạo mới"><form className="admin-modal" onSubmit={e => void create(e)}><div className="flex justify-between items-center mb-5"><h2 className="font-extrabold text-xl">{dialog === 'user' ? 'Tạo người dùng' : dialog === 'role' ? 'Tạo vai trò' : 'Tạo permission'}</h2><button type="button" onClick={() => { setDialog(null); setError(''); }} aria-label="Đóng"><X size={19}/></button></div>
        {dialog === 'user' ? <div className="space-y-4"><label className="block"><span className="admin-label">Email</span><input className="admin-input" type="email" required maxLength={256} value={newUser.email} onChange={e => setNewUser(x => ({ ...x, email: e.target.value }))}/></label><label className="block"><span className="admin-label">Tên hiển thị</span><input className="admin-input" required value={newUser.displayName} maxLength={160} onChange={e => setNewUser(x => ({ ...x, displayName: e.target.value }))}/></label><label className="block"><span className="admin-label">Mật khẩu (≥12 ký tự)</span><input className="admin-input" type="password" required minLength={12} value={newUser.password} onChange={e => setNewUser(x => ({ ...x, password: e.target.value }))}/></label><label className="block"><span className="admin-label">Vai trò</span><select className="admin-input" value={newUser.role} onChange={e => setNewUser(x => ({ ...x, role: e.target.value }))}>{data.roles.map(r => <option key={r.id} value={r.name}>{r.name}</option>)}</select></label></div>
        : <div className="space-y-4"><label className="block"><span className="admin-label">{dialog === 'role' ? 'Tên role' : 'Mã permission'}</span><input className="admin-input" required maxLength={120} value={dialog === 'role' ? newRole.name : newPermission.code} onChange={e => dialog === 'role' ? setNewRole(x => ({ ...x, name: e.target.value })) : setNewPermission(x => ({ ...x, code: e.target.value }))}/></label><label className="block"><span className="admin-label">Mô tả</span><input className="admin-input" maxLength={500} value={dialog === 'role' ? newRole.description : newPermission.description} onChange={e => dialog === 'role' ? setNewRole(x => ({ ...x, description: e.target.value })) : setNewPermission(x => ({ ...x, description: e.target.value }))}/></label></div>}
        <div className="mt-7 flex gap-2 justify-end"><button type="button" className="admin-secondary" onClick={() => setDialog(null)}>Hủy</button><button disabled={busy} type="submit" className="admin-primary">{busy ? 'Đang lưu...' : 'Tạo mới'}</button></div>{error && <p className="text-red-700 text-sm mt-3">{error}</p>}</form></div>}
      {editPrompt && <div className="admin-modal-backdrop" role="dialog" aria-modal="true" aria-label="Chỉnh sửa AI Prompt"><div className="admin-modal !max-w-3xl"><div className="flex justify-between items-start mb-4"><div><p className="text-xs text-slate-500">AI PROMPT · v{editPrompt.version}</p><h2 className="font-extrabold text-lg break-all mt-1">{editPrompt.code}</h2></div><button onClick={() => setEditPrompt(null)} aria-label="Đóng"><X size={19}/></button></div><textarea className="admin-input min-h-72 font-mono text-sm resize-y" value={promptContent} maxLength={25000} onChange={e => setPromptContent(e.target.value)}/><div className="flex flex-wrap justify-between gap-4 mt-4"><label className="flex items-center gap-2 text-sm"><input type="checkbox" checked={promptEnabled} onChange={e => setPromptEnabled(e.target.checked)}/> Enabled</label><span className="text-xs text-slate-400">{promptContent.length} / 25.000</span></div><div className="mt-5 flex justify-end gap-2"><button className="admin-secondary" onClick={() => setEditPrompt(null)}>Hủy</button><button disabled={busy || !promptContent.trim()} className="admin-primary" onClick={() => void savePrompt()}>{busy ? 'Đang lưu...' : 'Lưu thay đổi'}</button></div>{error && <p className="text-red-700 text-sm mt-3">{error}</p>}</div></div>}
    </div>
  );
}
