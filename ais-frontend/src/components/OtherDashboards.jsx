import { useState, useEffect } from 'react';
import { apiFetch } from '../api';

export function TeacherDashboard({ user }) {
    const [tab, setTab] = useState('journal');
    const [loads, setLoads] = useState([]);
    const [schedule, setSchedule] = useState([]);
    const [selectedLoad, setSelectedLoad] = useState('');
    const [selectedSchedule, setSelectedSchedule] = useState('');
    const [students, setStudents] = useState([]);
    const [journal, setJournal] = useState({ schedules: [], entries: [] });
    const [grades, setGrades] = useState({});
    const [msg, setMsg] = useState('');

    const employeeId = user?.employeeId;

    useEffect(() => {
        if (!employeeId) return;
        apiFetch(`/teacher/loads?employeeId=${employeeId}`).then(data => {
            setLoads(data);
            if (data.length > 0) setSelectedLoad(String(data[0].loadID));
        }).catch(() => setMsg('Не удалось загрузить нагрузку'));
        apiFetch(`/teacher/schedule?employeeId=${employeeId}`).then(setSchedule).catch(() => {});
    }, [employeeId]);

    useEffect(() => {
        if (!selectedLoad) return;
        apiFetch(`/teacher/students?loadId=${selectedLoad}`).then(setStudents).catch(() => {});
        apiFetch(`/teacher/journal?loadId=${selectedLoad}`).then(data => {
            setJournal(data);
            if (data.schedules?.length > 0 && !selectedSchedule)
                setSelectedSchedule(String(data.schedules[0].scheduleID));
            const map = {};
            data.entries?.forEach(e => {
                map[`${e.studentID}-${e.scheduleID}`] = e.grade || '';
            });
            setGrades(map);
        }).catch(() => {});
    }, [selectedLoad]);

    const saveGrade = async (studentId, scheduleId, grade) => {
        const key = `${studentId}-${scheduleId}`;
        setGrades({ ...grades, [key]: grade });
        await apiFetch('/teacher/journal', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ studentID: studentId, scheduleID: Number(scheduleId), grade })
        });
    };

    const formatDate = (d) => new Date(d).toLocaleDateString('ru-RU', { weekday: 'short', day: 'numeric', month: 'short' });

    return (
        <div className="space-y-6">
            <h2 className="text-2xl font-bold text-amber-500">Электронный журнал</h2>

            <div className="flex gap-2 border-b border-zinc-800 pb-2">
                {['journal', 'schedule'].map(t => (
                    <button key={t} onClick={() => setTab(t)}
                        className={`px-4 py-2 rounded-t-lg font-semibold text-sm transition ${tab === t ? 'bg-amber-500 text-zinc-950' : 'text-zinc-400 hover:text-amber-400'}`}>
                        {t === 'journal' ? 'Журнал успеваемости' : 'Расписание на неделю'}
                    </button>
                ))}
            </div>

            {msg && <p className="text-red-400">{msg}</p>}

            {tab === 'schedule' && (
                <div className="bg-zinc-900 border border-amber-500/20 rounded-2xl overflow-hidden">
                    {schedule.length === 0 ? (
                        <p className="text-zinc-500 p-8 text-center">Расписание на эту неделю пусто</p>
                    ) : (
                        <table className="min-w-full text-left">
                            <thead className="bg-zinc-950 text-amber-500/80 text-xs uppercase">
                                <tr>
                                    <th className="p-4">Дата</th>
                                    <th className="p-4">Пара</th>
                                    <th className="p-4">Дисциплина</th>
                                    <th className="p-4">Группа</th>
                                    <th className="p-4">Аудитория</th>
                                </tr>
                            </thead>
                            <tbody className="divide-y divide-zinc-800">
                                {schedule.map(s => (
                                    <tr key={s.scheduleID} className="hover:bg-zinc-800/40">
                                        <td className="p-4">{formatDate(s.classDate)}</td>
                                        <td className="p-4">{s.classNumber}</td>
                                        <td className="p-4">{s.disciplineName}</td>
                                        <td className="p-4">{s.groupName}</td>
                                        <td className="p-4">{s.roomNumber || '—'}</td>
                                    </tr>
                                ))}
                            </tbody>
                        </table>
                    )}
                </div>
            )}

            {tab === 'journal' && (
                <div className="bg-zinc-900 border border-amber-500/20 p-6 rounded-2xl space-y-4">
                    <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                        <div>
                            <label className="text-xs text-amber-500 uppercase font-semibold">Группа / дисциплина</label>
                            <select value={selectedLoad} onChange={e => setSelectedLoad(e.target.value)}
                                className="w-full mt-1 bg-zinc-800 border border-zinc-700 rounded-xl p-2.5 text-zinc-100">
                                {loads.map(l => (
                                    <option key={l.loadID} value={l.loadID}>{l.groupName} — {l.disciplineName}</option>
                                ))}
                            </select>
                        </div>
                        <div>
                            <label className="text-xs text-amber-500 uppercase font-semibold">Занятие</label>
                            <select value={selectedSchedule} onChange={e => setSelectedSchedule(e.target.value)}
                                className="w-full mt-1 bg-zinc-800 border border-zinc-700 rounded-xl p-2.5 text-zinc-100">
                                {journal.schedules?.map(s => (
                                    <option key={s.scheduleID} value={s.scheduleID}>
                                        {formatDate(s.classDate)} — пара {s.classNumber}
                                    </option>
                                ))}
                            </select>
                        </div>
                    </div>

                    {students.length === 0 ? (
                        <p className="text-zinc-500 text-center py-8">Студенты не найдены</p>
                    ) : (
                        <table className="min-w-full border border-zinc-800 rounded-xl overflow-hidden">
                            <thead className="bg-zinc-950 text-amber-500/80 text-xs uppercase">
                                <tr>
                                    <th className="p-4 text-left">Студент</th>
                                    <th className="p-4 text-center">Оценка / Н</th>
                                </tr>
                            </thead>
                            <tbody className="divide-y divide-zinc-800">
                                {students.map(st => {
                                    const key = `${st.studentID}-${selectedSchedule}`;
                                    return (
                                        <tr key={st.studentID} className="hover:bg-zinc-800/40">
                                            <td className="p-4">{st.lastName} {st.firstName} {st.middleName || ''}</td>
                                            <td className="p-4 text-center">
                                                <input type="text" maxLength={1} value={grades[key] || ''}
                                                    onChange={e => saveGrade(st.studentID, selectedSchedule, e.target.value.toUpperCase())}
                                                    className={`w-14 text-center border rounded-lg p-1.5 font-bold bg-zinc-800 border-zinc-700 ${grades[key] === 'Н' ? 'text-red-400' : 'text-amber-400'}`}
                                                    placeholder="—" />
                                            </td>
                                        </tr>
                                    );
                                })}
                            </tbody>
                        </table>
                    )}
                    <p className="text-xs text-zinc-500">Оценки: 2–5 или «Н» (отсутствие). Сохраняются автоматически.</p>
                </div>
            )}
        </div>
    );
}

export function DepartmentHeadDashboard({ user }) {
    const [tab, setTab] = useState('loads');
    const [groups, setGroups] = useState([]);
    const [loads, setLoads] = useState([]);
    const [teachers, setTeachers] = useState([]);
    const [disciplines, setDisciplines] = useState([]);
    const [specialties, setSpecialties] = useState([]);
    const [analytics, setAnalytics] = useState(null);
    const [newGroup, setNewGroup] = useState({ groupName: '', specialtyID: '1' });
    const [newLoad, setNewLoad] = useState({ employeeID: '', disciplineID: '', groupID: '' });

    const headId = user?.employeeId;

    const refresh = () => {
        if (!headId) return;
        apiFetch(`/departmenthead/groups?headId=${headId}`).then(setGroups);
        apiFetch(`/departmenthead/loads?headId=${headId}`).then(setLoads);
        apiFetch(`/departmenthead/analytics?headId=${headId}`).then(setAnalytics);
    };

    useEffect(() => {
        refresh();
        apiFetch('/departmenthead/teachers').then(setTeachers);
        apiFetch('/departmenthead/disciplines').then(setDisciplines);
        apiFetch('/lookups/specialties').then(setSpecialties);
    }, [headId]);

    const addGroup = async (e) => {
        e.preventDefault();
        await apiFetch('/departmenthead/groups', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ ...newGroup, specialtyID: Number(newGroup.specialtyID), departmentHeadID: headId })
        });
        setNewGroup({ groupName: '', specialtyID: '1' });
        refresh();
    };

    const addLoad = async (e) => {
        e.preventDefault();
        await apiFetch('/departmenthead/loads', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({
                employeeID: Number(newLoad.employeeID),
                disciplineID: Number(newLoad.disciplineID),
                groupID: Number(newLoad.groupID)
            })
        });
        setNewLoad({ employeeID: '', disciplineID: '', groupID: '' });
        refresh();
    };

    const deleteGroup = async (id) => {
        if (!confirm('Удалить группу?')) return;
        await apiFetch(`/departmenthead/groups/${id}`, { method: 'DELETE' });
        refresh();
    };

    const deleteLoad = async (id) => {
        if (!confirm('Снять нагрузку?')) return;
        await apiFetch(`/departmenthead/loads/${id}`, { method: 'DELETE' });
        refresh();
    };

    return (
        <div className="space-y-6">
            <h2 className="text-2xl font-bold text-amber-500">Управление отделением</h2>

            <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
                <div className="bg-zinc-900 border border-blue-500/30 rounded-xl p-4">
                    <div className="text-xs text-blue-400 uppercase font-bold">Групп</div>
                    <div className="text-3xl font-bold text-blue-300 mt-1">{analytics?.totalGroups ?? '—'}</div>
                </div>
                <div className="bg-zinc-900 border border-emerald-500/30 rounded-xl p-4">
                    <div className="text-xs text-emerald-400 uppercase font-bold">Студентов</div>
                    <div className="text-3xl font-bold text-emerald-300 mt-1">{analytics?.totalStudents ?? '—'}</div>
                </div>
                <div className="bg-zinc-900 border border-amber-500/30 rounded-xl p-4">
                    <div className="text-xs text-amber-400 uppercase font-bold">Средний балл</div>
                    <div className="text-3xl font-bold text-amber-300 mt-1">{analytics?.overallAverage ?? '—'}</div>
                </div>
            </div>

            <div className="flex gap-2 border-b border-zinc-800 pb-2 flex-wrap">
                {[['loads', 'Нагрузка'], ['groups', 'Группы'], ['analytics', 'Успеваемость']].map(([t, label]) => (
                    <button key={t} onClick={() => setTab(t)}
                        className={`px-4 py-2 rounded-t-lg font-semibold text-sm transition ${tab === t ? 'bg-amber-500 text-zinc-950' : 'text-zinc-400 hover:text-amber-400'}`}>
                        {label}
                    </button>
                ))}
            </div>

            {tab === 'groups' && (
                <div className="space-y-4">
                    <form onSubmit={addGroup} className="flex flex-wrap gap-3 bg-zinc-900 border border-zinc-800 p-4 rounded-xl">
                        <input value={newGroup.groupName} onChange={e => setNewGroup({ ...newGroup, groupName: e.target.value })}
                            placeholder="Название группы (ИП-22)" required
                            className="bg-zinc-800 border border-zinc-700 rounded-xl p-2.5 text-zinc-100 flex-1 min-w-[140px]" />
                        <select value={newGroup.specialtyID} onChange={e => setNewGroup({ ...newGroup, specialtyID: e.target.value })}
                            className="bg-zinc-800 border border-zinc-700 rounded-xl p-2.5 text-zinc-100">
                            {specialties.map(s => <option key={s.specialtyID} value={s.specialtyID}>{s.specialtyName}</option>)}
                        </select>
                        <button type="submit" className="bg-amber-500 text-zinc-950 font-bold px-4 py-2.5 rounded-xl">Добавить</button>
                    </form>
                    <div className="bg-zinc-900 border border-zinc-800 rounded-xl divide-y divide-zinc-800">
                        {groups.map(g => (
                            <div key={g.groupID} className="p-4 flex justify-between items-center">
                                <div>
                                    <span className="font-bold text-zinc-100">{g.groupName}</span>
                                    <span className="text-zinc-500 text-sm ml-2">{g.specialtyName} · {g.studentCount} студ.</span>
                                </div>
                                <button onClick={() => deleteGroup(g.groupID)} className="text-red-400 text-sm hover:underline">Удалить</button>
                            </div>
                        ))}
                    </div>
                </div>
            )}

            {tab === 'loads' && (
                <div className="space-y-4">
                    <form onSubmit={addLoad} className="grid grid-cols-1 md:grid-cols-4 gap-3 bg-zinc-900 border border-zinc-800 p-4 rounded-xl">
                        <select required value={newLoad.groupID} onChange={e => setNewLoad({ ...newLoad, groupID: e.target.value })}
                            className="bg-zinc-800 border border-zinc-700 rounded-xl p-2.5 text-zinc-100">
                            <option value="">Группа</option>
                            {groups.map(g => <option key={g.groupID} value={g.groupID}>{g.groupName}</option>)}
                        </select>
                        <select required value={newLoad.disciplineID} onChange={e => setNewLoad({ ...newLoad, disciplineID: e.target.value })}
                            className="bg-zinc-800 border border-zinc-700 rounded-xl p-2.5 text-zinc-100">
                            <option value="">Дисциплина</option>
                            {disciplines.map(d => <option key={d.disciplineID} value={d.disciplineID}>{d.disciplineName}</option>)}
                        </select>
                        <select required value={newLoad.employeeID} onChange={e => setNewLoad({ ...newLoad, employeeID: e.target.value })}
                            className="bg-zinc-800 border border-zinc-700 rounded-xl p-2.5 text-zinc-100">
                            <option value="">Преподаватель</option>
                            {teachers.map(t => <option key={t.employeeID} value={t.employeeID}>{t.name}</option>)}
                        </select>
                        <button type="submit" className="bg-amber-500 text-zinc-950 font-bold rounded-xl">Назначить</button>
                    </form>
                    <table className="min-w-full bg-zinc-900 border border-zinc-800 rounded-xl overflow-hidden">
                        <thead className="bg-zinc-950 text-amber-500/80 text-xs uppercase">
                            <tr>
                                <th className="p-3 text-left">Группа</th>
                                <th className="p-3 text-left">Дисциплина</th>
                                <th className="p-3 text-left">Преподаватель</th>
                                <th className="p-3"></th>
                            </tr>
                        </thead>
                        <tbody className="divide-y divide-zinc-800">
                            {loads.map(l => (
                                <tr key={l.loadID}>
                                    <td className="p-3">{l.groupName}</td>
                                    <td className="p-3">{l.disciplineName}</td>
                                    <td className="p-3">{l.teacherName}</td>
                                    <td className="p-3 text-right">
                                        <button onClick={() => deleteLoad(l.loadID)} className="text-red-400 text-sm">Снять</button>
                                    </td>
                                </tr>
                            ))}
                        </tbody>
                    </table>
                </div>
            )}

            {tab === 'analytics' && (
                <div className="bg-zinc-900 border border-zinc-800 rounded-xl overflow-hidden">
                    <table className="min-w-full">
                        <thead className="bg-zinc-950 text-amber-500/80 text-xs uppercase">
                            <tr>
                                <th className="p-4 text-left">Группа</th>
                                <th className="p-4 text-center">Студентов</th>
                                <th className="p-4 text-center">Средний балл</th>
                            </tr>
                        </thead>
                        <tbody className="divide-y divide-zinc-800">
                            {analytics?.groups?.map(g => (
                                <tr key={g.groupName}>
                                    <td className="p-4 font-medium">{g.groupName}</td>
                                    <td className="p-4 text-center">{g.studentCount}</td>
                                    <td className="p-4 text-center text-amber-400 font-bold">{g.averageGrade ?? '—'}</td>
                                </tr>
                            ))}
                        </tbody>
                    </table>
                </div>
            )}
        </div>
    );
}
