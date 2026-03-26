import { Alert, Box, Link, Stack } from '@mui/material';
import { useState } from 'react';
import { Link as RouterLink, useNavigate } from 'react-router-dom';
import { AuthCard } from '../components/AuthCard';
import { AuthLayout } from '../components/AuthLayout';
import { useAuth } from '../hooks/useAuth';

export function RegisterPage() {
  const auth = useAuth();
  const navigate = useNavigate();
  const [feedback, setFeedback] = useState<string | null>(null);
  const [loading, setLoading] = useState(false);

  async function handleRegister(email: string, password: string) {
    setLoading(true);
    setFeedback(null);

    try {
      await auth.register(email, password);
      navigate('/login', {
        replace: true,
        state: { successMessage: 'Account created successfully. You can sign in now.' }
      });
    } catch (error) {
      setFeedback(error instanceof Error ? error.message : 'Unexpected error.');
    } finally {
      setLoading(false);
    }
  }

  return (
    <AuthLayout
      title="Create Your Account"
      subtitle="Register with a valid email address and a password with at least 8 characters."
    >
      <Box display="flex" justifyContent="center">
        <Box width="100%" maxWidth={520}>
          <Stack spacing={2}>
            {feedback && <Alert severity="error">{feedback}</Alert>}
            <AuthCard
              title="Register"
              description="Your email must be unique before the service allows account creation."
              submitLabel="Create Account"
              loading={loading || auth.loadingProfile}
              onSubmit={handleRegister}
              passwordHelperText="At least 8 characters are required."
            />
            <Alert severity="info">
              Already have an account?{' '}
              <Link component={RouterLink} to="/login" underline="hover">
                Go to sign in
              </Link>
              .
            </Alert>
          </Stack>
        </Box>
      </Box>
    </AuthLayout>
  );
}
