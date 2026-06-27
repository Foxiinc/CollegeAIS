import { useState, useEffect } from 'react';
import { apiFetch, API_BASE } from '../api';

const empty = {
    lastName: '', firstName: '', middleName: '', email: '',
    statusID: '1', specialtyID: '1', login: '', password: '', roleID: '1'
};

export default function EmployeeForm({ employeeId, onClose }) {
    const [form, setForm] = useState(empty);
    const [statuses, setStatuses] = useState([]);
    const [specialties, setSpecialties] = useState([]);
    const [roles, setRoles] = useState([]);
    const [photo, setPhoto] = useState(null);
    const [error, setError] = useState('');

    useEffect(() => {
        Promise.all([
            apiFetch('/lookups/statuses'),
            apiFetch('/lookups/specialties'),
            apiFetch('/lookups/roles')
        ]).then(([s, sp, r]) => {
            setStatuses(s);
            setSpecialties(sp);
            setRoles(r);
        });
    }, []);

    useEffect(() => {
        if (!employeeId) return;
        apiFetch(`/employees/${employeeId}`).then(emp => {
            setForm({
                lastName: emp.lastName,
                firstName: emp.firstName,
                middleName: emp.middleName || '',
                email: emp.email,
                statusID: String(emp.statusID || ''),
                specialtyID: String(emp.specialtyID || ''),
                login: emp.login,
                password: '',
                roleID: String(emp.roleID || '')
            });
        });
    }, [employeeId]);

    const handleChange = (e) => setForm({ ...form, [e.target.name]: e.target.value });

    const handleSubmit = async (e) => {
        e.preventDefault();
        setError('');
        const fd = new FormData();
        Object.entries(form).forEach(([k, v]) => { if (v) fd.append(k[0].toUpperCase() + k.slice(1), v); });
        if (photo) fd.append('photo', photo);

        try {
            const url = employeeId
                ? `${API_BASE}/employees/${employeeId}`
                : `${API_BASE}/employees`;
            const res = await fetch(url, { method: employeeId ? 'PUT' : 'POST', body: fd });
            if (!res.ok) {
                const data = await res.json().catch(() => ({}));
                throw new Error(data.message || 'Ошибка сохранения');
            }
            onClose();
        } catch (err) {
            setError(err.message);
        }
    };

    return (
        <div className="fixed inset-0 bg-black/70 flex items-center justify-center p-4 z-50">
            <div className="bg-zinc-900 border border-amber-500/30 rounded-2xl p-6 w-full max-w-lg max-h-[90vh] overflow-y-auto space-y-4">
                <h3 className="text-xl font-bold text-amber-500">
                    {employeeId ? 'Редактирование' : 'Новый сотрудник'}
                </h3>
                {error && <p className="text-red-400 text-sm">{error}</p>}
                <form onSubmit={handleSubmit} className="space-y-3">
                    {['lastName', 'firstName', 'middleName', 'email', 'login'].map(field => (
                        <input key={field} name={field} required={field !== 'middleName'} value={form[field]} onChange={handleChange}
                            placeholder={{ lastName: 'Фамилия', firstName: 'Имя', middleName: 'Отчество', email: 'Email', login: 'Логин' }[field]}
                            className="w-full bg-zinc-800 border border-zinc-700 rounded-xl p-2.5 text-zinc-100 focus:border-amber-500 outline-none" />
                    ))}
                    <input name="password" type="password" required={!employeeId} value={form.password} onChange={handleChange}
                        placeholder={employeeId ? 'Новый пароль (необязательно)' : 'Пароль'}
                        className="w-full bg-zinc-800 border border-zinc-700 rounded-xl p-2.5 text-zinc-100 focus:border-amber-500 outline-none" />
                    <select name="statusID" value={form.statusID} onChange={handleChange} className="w-full bg-zinc-800 border border-zinc-700 rounded-xl p-2.5 text-zinc-100">
                        {statuses.map(s => <option key={s.statusID} value={s.statusID}>{s.statusName}</option>)}
                    </select>
                    <select name="specialtyID" value={form.specialtyID} onChange={handleChange} className="w-full bg-zinc-800 border border-zinc-700 rounded-xl p-2.5 text-zinc-100">
                        {specialties.map(s => <option key={s.specialtyID} value={s.specialtyID}>{s.specialtyName}</option>)}
                    </select>
                    <select name="roleID" value={form.roleID} onChange={handleChange} className="w-full bg-zinc-800 border border-zinc-700 rounded-xl p-2.5 text-zinc-100">
                        {roles.map(r => <option key={r.roleID} value={r.roleID}>{r.roleName}</option>)}
                    </select>
                    <div>
                        <label className="text-xs text-amber-500 uppercase font-semibold">Фото</label>
                        <input type="file" accept="image/*" onChange={e => setPhoto(e.target.files[0])}
                            className="w-full mt-1 text-zinc-400 text-sm" />
                    </div>
                    <div className="flex gap-3 pt-2">
                        <button type="submit" className="flex-1 bg-amber-500 hover:bg-amber-600 text-zinc-950 font-bold py-2.5 rounded-xl">Сохранить</button>
                        <button type="button" onClick={onClose} className="flex-1 bg-zinc-800 border border-zinc-700 py-2.5 rounded-xl">Отмена</button>
                    </div>
                </form>
            </div>
        </div>
    );
}
