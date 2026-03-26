import { Alert, Box, Button, Divider, Paper, Stack, Typography } from '@mui/material';
import { useState } from 'react';
import { Navigate, useNavigate } from 'react-router-dom';
import { AuthLayout } from '../components/AuthLayout';
import { useAuth } from '../hooks/useAuth';

export function DashboardPage() {
  const auth = useAuth();
  const navigate = useNavigate();
  const [feedback, setFeedback] = useState<string | null>(null);
  const [busyAction, setBusyAction] = useState<string | null>(null);

  if (!auth.session && !auth.loadingProfile) {
    return <Navigate to="/login" replace />;
  }

  async function handleRefresh() {
    setBusyAction('refresh');
    setFeedback(null);

    try {
      await auth.refresh();
      setFeedback('Tokens refreshed successfully.');
    } catch (error) {
      setFeedback(error instanceof Error ? error.message : 'Unexpected error.');
    } finally {
      setBusyAction(null);
    }
  }

  async function handleLogout() {
    setBusyAction('logout');
    setFeedback(null);

    try {
      await auth.logout();
      navigate('/login', { replace: true });
    } catch (error) {
      setFeedback(error instanceof Error ? error.message : 'Unexpected error.');
    } finally {
      setBusyAction(null);
    }
  }

  return (
    <AuthLayout
      title="Authenticated Area"
      subtitle="The access token lives on the client, while refresh tokens are stored and validated on the server."
    >
      <Box maxWidth={720}>
        <Stack spacing={3}>
          {feedback && (
            <Alert severity={feedback.includes('successfully') ? 'success' : 'error'}>
              {feedback}
            </Alert>
          )}

          <Paper elevation={0} sx={{ p: 4, borderRadius: 6, border: '1px solid #d7e3f4' }}>
            <Stack spacing={3}>
              <Box>
                <Typography variant="h4">Session Overview</Typography>
                <Typography color="text.secondary">
                  This page consumes the protected `/api/me` endpoint with the current JWT access token.
                </Typography>
              </Box>

              <Divider />

              <Stack spacing={1}>
                <Typography><strong>User:</strong> {auth.profile?.email ?? 'Not authenticated'}</Typography>
                <Typography><strong>User Id:</strong> {auth.profile?.id ?? '-'}</Typography>
                <Typography><strong>Access token expires at:</strong> {auth.session?.tokens.accessTokenExpiresAtUtc ?? '-'}</Typography>
                <Typography><strong>Refresh token expires at:</strong> {auth.session?.tokens.refreshTokenExpiresAtUtc ?? '-'}</Typography>
              </Stack>

              <Stack direction={{ xs: 'column', sm: 'row' }} spacing={2}>
                <Button
                  variant="outlined"
                  onClick={() => void handleRefresh()}
                  disabled={!auth.session || busyAction === 'refresh' || auth.loadingProfile}
                >
                  Refresh Tokens
                </Button>
                <Button
                  variant="contained"
                  color="secondary"
                  onClick={() => void handleLogout()}
                  disabled={!auth.session || busyAction === 'logout'}
                >
                  Sign Out
                </Button>
              </Stack>
            </Stack>
          </Paper>
        </Stack>
      </Box>
    </AuthLayout>
  );
}
