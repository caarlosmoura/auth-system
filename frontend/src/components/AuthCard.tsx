import { Box, Button, Card, CardContent, Stack, TextField, Typography } from '@mui/material';
import { useState } from 'react';

type AuthCardProps = {
  title: string;
  description: string;
  submitLabel: string;
  passwordHelperText?: string;
  loading?: boolean;
  onSubmit: (email: string, password: string) => Promise<void>;
};

export function AuthCard({
  title,
  description,
  submitLabel,
  passwordHelperText = 'Minimum 8 characters.',
  loading,
  onSubmit
}: AuthCardProps) {
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');

  async function handleSubmit(event: React.FormEvent<HTMLFormElement>) {
    event.preventDefault();
    await onSubmit(email, password);
  }

  return (
    <Card elevation={0} sx={{ border: '1px solid #d7e3f4', backdropFilter: 'blur(20px)' }}>
      <CardContent>
        <Stack component="form" spacing={3} onSubmit={handleSubmit}>
          <Box>
            <Typography variant="h5">{title}</Typography>
            <Typography color="text.secondary">{description}</Typography>
          </Box>
          <TextField
            label="Email"
            type="email"
            value={email}
            onChange={(event) => setEmail(event.target.value)}
            required
            fullWidth
          />
          <TextField
            label="Password"
            type="password"
            value={password}
            onChange={(event) => setPassword(event.target.value)}
            required
            fullWidth
            helperText={passwordHelperText}
          />
          <Button type="submit" variant="contained" size="large" disabled={loading}>
            {submitLabel}
          </Button>
        </Stack>
      </CardContent>
    </Card>
  );
}
