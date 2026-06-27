export const API_BASE = 'https://localhost:7234/api';

export async function apiFetch(path, options = {}) {
    const res = await fetch(`${API_BASE}${path}`, options);
    const text = await res.text();
    const data = text ? JSON.parse(text) : null;
    if (!res.ok) {
        const err = new Error(data?.message || 'Ошибка запроса');
        err.status = res.status;
        err.data = data;
        throw err;
    }
    return data;
}

export function downloadUrl(path) {
    return `${API_BASE.replace('/api', '')}${path.startsWith('/') ? path : '/' + path}`;
}
