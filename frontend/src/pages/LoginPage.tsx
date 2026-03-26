import { Alert, Box, Link, Stack } from '@mui/material';
import { useState } from 'react';
import { Link as RouterLink, Navigate, useLocation, useNavigate } from 'react-router-dom';
import { AuthCard } from '../components/AuthCard';
import { AuthLayout } from '../components/AuthLayout';
import { useAuth } from '../hooks/useAuth';

export function LoginPage() {
  const auth = useAuth();
  const location = useLocation();
  const navigate = useNavigate();
  const [feedback, setFeedback] = useState<{ message: string; severity: 'success' | 'error' } | null>(
    (location.state as { successMessage?: string } | null)?.successMessage
      ? {
          message: (location.state as { successMessage?: string }).successMessage!,
          severity: 'success'
        }
      : null
  );
  const [loading, setLoading] = useState(false);

  if (auth.session) {
    return <Navigate to="/dashboard" replace />;
  }

  async function handleLogin(email: string, password: string) {
    setLoading(true);
    setFeedback(null);

    try {
      await auth.login(email, password);
      navigate('/dashboard', { replace: true });
    } catch (error) {
      setFeedback({
        message: error instanceof Error ? error.message : 'Unexpected error.',
        severity: 'error'
      });
    } finally {
      setLoading(false);
    }
  }

  return (
    <AuthLayout
      title="Welcome Back"
      subtitle="Sign in to receive a 15-minute access token and a 7-day refresh token."
    >
      <Box display="flex" justifyContent="center">
        <Box width="100%" maxWidth={520}>
          <Stack spacing={2}>
            {feedback && <Alert severity={feedback.severity}>{feedback.message}</Alert>}
            <AuthCard
              title="Login"
              description="Use your account credentials to start an authenticated session."
              submitLabel="Sign In"
              loading={loading || auth.loadingProfile}
              onSubmit={handleLogin}
              passwordHelperText="Minimum 8 characters."
            />
            <Alert severity="info">
              Need an account?{' '}
              <Link component={RouterLink} to="/register" underline="hover">
                Create one here
              </Link>
              .
            </Alert>
          </Stack>
        </Box>
      </Box>
    </AuthLayout>
  );
}
