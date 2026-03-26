import { useEffect, useState } from 'react';
import { authApi, type AuthResponse, type UserProfile } from '../services/authApi';

const STORAGE_KEY = 'auth-system.tokens';

type StoredSession = AuthResponse | null;

function readStoredSession(): StoredSession {
  const raw = localStorage.getItem(STORAGE_KEY);
  return raw ? (JSON.parse(raw) as AuthResponse) : null;
}

function writeStoredSession(session: StoredSession) {
  if (!session) {
    localStorage.removeItem(STORAGE_KEY);
    return;
  }

  localStorage.setItem(STORAGE_KEY, JSON.stringify(session));
}

export function useAuth() {
  const [session, setSession] = useState<StoredSession>(() => readStoredSession());
  const [profile, setProfile] = useState<UserProfile | null>(null);
  const [loadingProfile, setLoadingProfile] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    let active = true;

    async function loadProfile() {
      if (!session?.tokens.accessToken) {
        setProfile(null);
        return;
      }

      setLoadingProfile(true);
      setError(null);

      try {
        const me = await authApi.me(session.tokens.accessToken);
        if (active) {
          setProfile(me);
        }
      } catch {
        try {
          const refreshed = await authApi.refresh(session.tokens.refreshToken);
          writeStoredSession(refreshed);
          if (!active) {
            return;
          }

          setSession(refreshed);
          const me = await authApi.me(refreshed.tokens.accessToken);
          if (active) {
            setProfile(me);
          }
        } catch (refreshError) {
          writeStoredSession(null);
          if (active) {
            setSession(null);
            setProfile(null);
            setError(refreshError instanceof Error ? refreshError.message : 'Session expired.');
          }
        }
      } finally {
        if (active) {
          setLoadingProfile(false);
        }
      }
    }

    void loadProfile();

    return () => {
      active = false;
    };
  }, [session?.tokens.accessToken, session?.tokens.refreshToken]);

  async function register(email: string, password: string) {
    setError(null);
    return authApi.register(email, password);
  }

  async function login(email: string, password: string) {
    setError(null);
    const response = await authApi.login(email, password);
    writeStoredSession(response);
    setSession(response);
    setProfile({ id: response.userId, email: response.email });
    return response;
  }

  async function refresh() {
    if (!session) {
      throw new Error('No refresh token available.');
    }

    const response = await authApi.refresh(session.tokens.refreshToken);
    writeStoredSession(response);
    setSession(response);
    setProfile({ id: response.userId, email: response.email });
    return response;
  }

  async function logout() {
    if (session) {
      await authApi.logout(session.tokens.refreshToken);
    }

    writeStoredSession(null);
    setSession(null);
    setProfile(null);
  }

  return {
    session,
    profile,
    loadingProfile,
    error,
    register,
    login,
    refresh,
    logout
  };
}
