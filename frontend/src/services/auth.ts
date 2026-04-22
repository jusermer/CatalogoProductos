import type { LoginRequest, LoginResponse } from '../types/auth';

const API_BASE_URL = import.meta.env.VITE_API_BASE_URL ?? '';

export async function loginRequest(request: LoginRequest): Promise<LoginResponse> {
  const response = await fetch(`${API_BASE_URL}/api/auth/login`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(request),
  });

  if (!response.ok) {
    let message = 'No se pudo iniciar sesión';
    try {
      const error = await response.json();
      message = error?.title ?? error?.detail ?? message;
    } catch {
      // Ignorar error de parseo.
    }
    throw new Error(message);
  }

  return response.json() as Promise<LoginResponse>;
}
