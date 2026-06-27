export default function Layout({ user, onLogout, children }) {
    const getGreeting = () => {
        const now = new Date();
        const time = now.getHours() * 60 + now.getMinutes();
        if (time >= 8 * 60 + 30 && time < 12 * 60) return 'Доброе утро';
        if (time >= 12 * 60 && time < 18 * 60) return 'Добрый день';
        if (time >= 18 * 60 && time <= 19 * 60 + 50) return 'Добрый вечер';
        return 'Здравствуйте';
    };

    return (
        <div className="min-h-screen bg-zinc-950 text-zinc-100 flex flex-col">
            <header className="bg-zinc-900 border-b border-amber-500/20 p-4 flex justify-between items-center shadow-lg gap-4">
                <button onClick={onLogout}
                    className="bg-zinc-800 hover:bg-red-950 text-zinc-400 hover:text-red-400 px-4 py-2 border border-zinc-700 hover:border-red-900 rounded-xl text-sm font-semibold transition shrink-0">
                    Выйти
                </button>
                <div className="flex-1 text-center">
                    <p className="text-lg md:text-xl font-bold text-amber-500">{getGreeting()}</p>
                    <p className="text-sm text-zinc-400 mt-0.5">{user?.fio}</p>
                </div>
                <span className="text-xs font-bold uppercase tracking-widest bg-amber-500/10 text-amber-400 px-3 py-1.5 border border-amber-500/20 rounded-lg shrink-0">
                    {user?.roleDisplay || user?.role}
                </span>
            </header>
            <main className="flex-1 p-4 md:p-8 max-w-6xl w-full mx-auto">
                {children}
            </main>
        </div>
    );
}
