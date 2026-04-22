const API_BASE_URL = import.meta.env.VITE_API_BASE_URL ?? '';

export function getToken(): string | null {
  return localStorage.getItem('catalogo_token');
}

export async function apiFetch<T>(path: string, options?: RequestInit): Promise<T> {
  const token = getToken();

  const response = await fetch(`${API_BASE_URL}${path}`, {
    ...options,
    headers: {
      'Content-Type': 'application/json',
      ...(token ? { Authorization: `Bearer ${token}` } : {}),
      ...options?.headers,
    },
  });

  if (response.status === 401) {
    localStorage.removeItem('catalogo_token');
    localStorage.removeItem('catalogo_user');
    window.location.href = '/';
    throw new Error('Sesión expirada. Por favor inicia sesión de nuevo.');
  }

  if (!response.ok) {
    let message = `Error ${response.status}`;
    try {
      const error = await response.json();
      message = error?.detail ?? error?.title ?? message;
    } catch {
      // Ignorar error de parseo.
    }
    throw new Error(message);
  }

  return response.json() as Promise<T>;
}
