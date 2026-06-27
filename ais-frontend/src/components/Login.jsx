import { useState } from 'react';
import { API_BASE } from '../api';

const iconClass = "w-5 h-5 text-amber-500 hover:text-amber-400 transition";

const EyeOpen = () => (
    <svg xmlns="http://www.w3.org/2000/svg" fill="none" viewBox="0 0 24 24" strokeWidth={1.5} stroke="currentColor" className={iconClass}>
        <path strokeLinecap="round" strokeLinejoin="round" d="M2.036 12.322a1.012 1.012 0 0 1 0-.639C3.423 7.51 7.36 4.5 12 4.5c4.638 0 8.573 3.007 9.963 7.178.07.207.07.431 0 .639C20.577 16.49 16.64 19.5 12 19.5c-4.638 0-8.573-3.007-9.963-7.178Z" />
        <path strokeLinecap="round" strokeLinejoin="round" d="M15 12a3 3 0 1 1-6 0 3 3 0 0 1 6 0Z" />
    </svg>
);

const EyeSlash = () => (
    <svg xmlns="http://www.w3.org/2000/svg" fill="none" viewBox="0 0 24 24" strokeWidth={1.5} stroke="currentColor" className={iconClass}>
        <path strokeLinecap="round" strokeLinejoin="round" d="M3.98 8.223A10.477 10.477 0 0 0 1.934 12C3.226 16.338 7.244 19.5 12 19.5c.993 0 1.953-.138 2.863-.395M6.228 6.228A10.451 10.451 0 0 1 12 4.5c4.756 0 8.773 3.162 10.065 7.498a10.522 10.522 0 0 1-4.293 5.774M6.228 6.228 3 3m3.228 3.228 3.65 3.65m7.894 7.894L21 21m-3.228-3.228-3.65-3.65m0 0a3 3 0 1 0-4.243-4.243m4.242 4.242L9.88 9.88" />
    </svg>
);

export default function Login({ onLoginSuccess }) {
    const [login, setLogin] = useState('');
    const [password, setPassword] = useState('');
    const [showPassword, setShowPassword] = useState(false);
    const [captchaInput, setCaptchaInput] = useState('');
    const [captchaText, setCaptchaText] = useState('');
    const [requiresCaptcha, setRequiresCaptcha] = useState(false);
    const [error, setError] = useState('');
    const [locked, setLocked] = useState(false);
    const [lockSeconds, setLockSeconds] = useState(0);

    const startLockout = (seconds) => {
        setLocked(true);
        setLockSeconds(seconds);
        const interval = setInterval(() => {
            setLockSeconds(prev => {
                if (prev <= 1) {
                    clearInterval(interval);
                    setLocked(false);
                    return 0;
                }
                return prev - 1;
            });
        }, 1000);
    };

    const handleSubmit = async (e) => {
        e.preventDefault();
        if (locked) return;
        setError('');
        try {
            const response = await fetch(`${API_BASE}/auth/login`, {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ login, password, captchaInput })
            });
            const data = await response.json();
            if (!response.ok) {
                setError(data.message || 'Ошибка авторизации');
                if (data.requiresCaptcha) {
                    setRequiresCaptcha(true);
                    if (data.captchaText) setCaptchaText(data.captchaText);
                }
                if (response.status === 423 && data.lockoutSecondsRemaining) {
                    startLockout(data.lockoutSecondsRemaining);
                }
                return;
            }
            onLoginSuccess(data);
        } catch {
            setError('Ошибка соединения с API. Запустите бэкенд (AIS.WebApi).');
        }
    };

    return (
        <div className="min-h-screen bg-zinc-950 flex items-center justify-center p-4">
            <div className="w-full max-w-md bg-zinc-900 border border-amber-500/30 rounded-2xl p-8 shadow-[0_0_50px_rgba(245,158,11,0.15)] space-y-6">
                <div className="text-center">
                    <h2 className="text-3xl font-extrabold text-transparent bg-clip-text bg-gradient-to-r from-amber-400 to-yellow-600 tracking-wide">
                        Вход в личный кабинет
                    </h2>
                    <p className="text-zinc-500 text-sm mt-2">АИС Колледжа</p>
                </div>

                {error && (
                    <div className="bg-red-950/50 border border-red-500/50 text-red-400 p-3 rounded-xl text-sm text-center font-medium">
                        {error}
                    </div>
                )}

                {locked && (
                    <div className="bg-amber-950/50 border border-amber-500/50 text-amber-400 p-3 rounded-xl text-sm text-center">
                        Повторный вход через {lockSeconds} сек.
                    </div>
                )}

                <form onSubmit={handleSubmit} className="space-y-4">
                    <div>
                        <label className="block text-xs font-semibold text-amber-500 uppercase tracking-wider mb-1">Логин</label>
                        <input type="text" required disabled={locked} value={login} onChange={e => setLogin(e.target.value)}
                            className="w-full bg-zinc-800 text-zinc-100 p-3 border border-zinc-700 rounded-xl focus:border-amber-500 focus:ring-1 focus:ring-amber-500 outline-none transition disabled:opacity-50" />
                    </div>

                    <div>
                        <label className="block text-xs font-semibold text-amber-500 uppercase tracking-wider mb-1">Пароль</label>
                        <div className="relative flex items-center">
                            <input type={showPassword ? 'text' : 'password'} required disabled={locked} value={password} onChange={e => setPassword(e.target.value)}
                                className="w-full bg-zinc-800 text-zinc-100 p-3 pr-12 border border-zinc-700 rounded-xl focus:border-amber-500 focus:ring-1 focus:ring-amber-500 outline-none transition disabled:opacity-50" />
                            <button type="button" onClick={() => setShowPassword(!showPassword)} className="absolute right-3.5" title={showPassword ? 'Скрыть пароль' : 'Показать пароль'}>
                                {showPassword ? <EyeSlash /> : <EyeOpen />}
                            </button>
                        </div>
                    </div>

                    {requiresCaptcha && (
                        <div className="bg-zinc-800/50 p-4 border border-zinc-700 rounded-xl space-y-3">
                            <label className="block text-xs font-semibold text-amber-500 uppercase tracking-wider">CAPTCHA</label>
                            <div className="flex justify-center select-none bg-zinc-950 py-3 rounded-xl font-mono text-2xl tracking-[0.4em] text-amber-500/60 line-through decoration-amber-600 decoration-2 italic font-black">
                                {captchaText}
                            </div>
                            <input type="text" required disabled={locked} value={captchaInput} onChange={e => setCaptchaInput(e.target.value.toUpperCase())}
                                className="w-full bg-zinc-800 text-zinc-100 p-2.5 border border-zinc-700 rounded-xl text-center uppercase font-bold focus:border-amber-500 outline-none disabled:opacity-50" placeholder="Введите символы" />
                        </div>
                    )}

                    <button type="submit" disabled={locked}
                        className="w-full bg-gradient-to-r from-amber-500 to-yellow-600 hover:from-amber-600 hover:to-yellow-700 disabled:from-zinc-600 disabled:to-zinc-700 text-zinc-950 disabled:text-zinc-400 font-bold p-3.5 rounded-xl transition shadow-[0_4px_20px_rgba(245,158,11,0.2)] active:scale-[0.98]">
                        {locked ? `Заблокировано (${lockSeconds})` : 'Войти'}
                    </button>
                </form>
            </div>
        </div>
    );
}
