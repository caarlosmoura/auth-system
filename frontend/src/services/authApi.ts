export type AuthTokens = {
  accessToken: string;
  accessTokenExpiresAtUtc: string;
  refreshToken: string;
  refreshTokenExpiresAtUtc: string;
};

export type AuthResponse = {
  userId: string;
  email: string;
  tokens: AuthTokens;
};

export type UserProfile = {
  id: string;
  email: string;
};

const API_BASE_URL = import.meta.env.VITE_API_BASE_URL ?? 'https://localhost:7204/api';

async function request<T>(path: string, init?: RequestInit): Promise<T> {
  const response = await fetch(`${API_BASE_URL}${path}`, {
    headers: {
      'Content-Type': 'application/json',
      ...(init?.headers ?? {})
    },
    ...init
  });

  if (!response.ok) {
    const body = await response.json().catch(() => ({ error: 'Unexpected error.' }));
    throw new Error(body.error ?? 'Unexpected error.');
  }

  if (response.status === 204) {
    return undefined as T;
  }

  return response.json() as Promise<T>;
}

export const authApi = {
  register(email: string, password: string) {
    return request<UserProfile>('/register', {
      method: 'POST',
      body: JSON.stringify({ email, password })
    });
  },
  login(email: string, password: string) {
    return request<AuthResponse>('/login', {
      method: 'POST',
      body: JSON.stringify({ email, password })
    });
  },
  refresh(refreshToken: string) {
    return request<AuthResponse>('/refresh', {
      method: 'POST',
      body: JSON.stringify({ refreshToken })
    });
  },
  logout(refreshToken: string) {
    return request<void>('/logout', {
      method: 'POST',
      body: JSON.stringify({ refreshToken })
    });
  },
  me(accessToken: string) {
    return request<UserProfile>('/me', {
      method: 'GET',
      headers: {
        Authorization: `Bearer ${accessToken}`
      }
    });
  }
};
