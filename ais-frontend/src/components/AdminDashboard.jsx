import { useState, useEffect } from 'react';
import { apiFetch, API_BASE } from '../api';
import EmployeeForm from './EmployeeForm';

export default function AdminDashboard() {
    const [employees, setEmployees] = useState([]);
    const [statuses, setStatuses] = useState([]);
    const [search, setSearch] = useState('');
    const [sortBy, setSortBy] = useState('');
    const [statusFilter, setStatusFilter] = useState('');
    const [msg, setMsg] = useState('');
    const [editing, setEditing] = useState(null);
    const [showForm, setShowForm] = useState(false);

    const loadData = async () => {
        try {
            const params = new URLSearchParams();
            if (search) params.set('search', search);
            if (sortBy) params.set('sortBy', sortBy);
            if (statusFilter) params.set('statusId', statusFilter);
            const data = await apiFetch(`/employees?${params}`);
            setEmployees(data);
            setMsg(data.length === 0 ? 'Сотрудники не найдены.' : '');
        } catch {
            setEmployees([]);
            setMsg('Сотрудники не найдены.');
        }
    };

    useEffect(() => {
        apiFetch('/lookups/statuses').then(setStatuses).catch(() => {});
        loadData();
    }, [search, sortBy, statusFilter]);

    const handleDelete = async (id) => {
        if (!window.confirm('Удалить сотрудника?')) return;
        await apiFetch(`/employees/${id}`, { method: 'DELETE' });
        loadData();
    };

    const handleFormClose = () => {
        setShowForm(false);
        setEditing(null);
        loadData();
    };

    return (
        <div className="space-y-6">
            <div className="flex flex-col md:flex-row justify-between items-start md:items-center gap-4">
                <h2 className="text-2xl font-bold text-amber-500">Сотрудники колледжа</h2>
                <button onClick={() => { setEditing(null); setShowForm(true); }}
                    className="bg-amber-500 hover:bg-amber-600 text-zinc-950 font-bold px-5 py-2.5 rounded-xl transition">
                    + Добавить
                </button>
            </div>

            <div className="bg-zinc-900 border border-amber-500/20 p-6 rounded-2xl shadow-xl space-y-4">
                <div className="flex flex-col md:flex-row gap-3">
                    <input type="text" placeholder="Поиск по ФИО..." value={search} onChange={e => setSearch(e.target.value)}
                        className="flex-1 bg-zinc-800 border border-zinc-700 rounded-xl p-2.5 text-zinc-100 focus:border-amber-500 outline-none" />
                    <select value={statusFilter} onChange={e => setStatusFilter(e.target.value)}
                        className="bg-zinc-800 border border-zinc-700 rounded-xl p-2.5 text-zinc-100 focus:border-amber-500 outline-none">
                        <option value="">Все статусы</option>
                        {statuses.map(s => (
                            <option key={s.statusID} value={s.statusID}>{s.statusName}</option>
                        ))}
                    </select>
                    <select value={sortBy} onChange={e => setSortBy(e.target.value)}
                        className="bg-zinc-800 border border-zinc-700 rounded-xl p-2.5 text-zinc-100 focus:border-amber-500 outline-none">
                        <option value="">Без сортировки</option>
                        <option value="name">По фамилии (А-Я)</option>
                    </select>
                    <a href={`${API_BASE}/employees/export`} target="_blank" rel="noreferrer"
                        className="bg-emerald-600 hover:bg-emerald-700 text-white font-bold px-5 py-2.5 rounded-xl text-center transition whitespace-nowrap">
                        Excel
                    </a>
                </div>

                {msg ? (
                    <div className="text-center text-zinc-500 py-12 font-medium">{msg}</div>
                ) : (
                    <div className="overflow-x-auto border border-zinc-800 rounded-xl">
                        <table className="min-w-full divide-y divide-zinc-800 text-left">
                            <thead className="bg-zinc-950 text-amber-500/80 text-xs font-bold uppercase tracking-wider">
                                <tr>
                                    <th className="p-4">ФИО</th>
                                    <th className="p-4">Email</th>
                                    <th className="p-4">Статус</th>
                                    <th className="p-4">Роль</th>
                                    <th className="p-4 text-right">Действия</th>
                                </tr>
                            </thead>
                            <tbody className="divide-y divide-zinc-800 text-zinc-300">
                                {employees.map(emp => (
                                    <tr key={emp.employeeID} className="hover:bg-zinc-800/40 transition">
                                        <td className="p-4 font-medium text-zinc-100">
                                            {emp.lastName} {emp.firstName} {emp.middleName || ''}
                                        </td>
                                        <td className="p-4 text-zinc-400">{emp.email}</td>
                                        <td className="p-4">{emp.statusName || '—'}</td>
                                        <td className="p-4">{emp.roleName || '—'}</td>
                                        <td className="p-4 text-right space-x-2">
                                            <button onClick={() => { setEditing(emp.employeeID); setShowForm(true); }}
                                                className="bg-zinc-800 text-amber-400 border border-zinc-700 hover:border-amber-500 text-xs font-semibold px-3 py-1.5 rounded-lg transition">
                                                Изменить
                                            </button>
                                            <button onClick={() => handleDelete(emp.employeeID)}
                                                className="bg-red-950/30 text-red-400 border border-red-900/50 hover:bg-red-900 hover:text-white text-xs font-semibold px-3 py-1.5 rounded-lg transition">
                                                Удалить
                                            </button>
                                        </td>
                                    </tr>
                                ))}
                            </tbody>
                        </table>
                    </div>
                )}
            </div>

            {showForm && (
                <EmployeeForm employeeId={editing} onClose={handleFormClose} />
            )}
        </div>
    );
}
