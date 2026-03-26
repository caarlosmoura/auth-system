import LoginIcon from '@mui/icons-material/Login';
import RefreshIcon from '@mui/icons-material/Refresh';
import VerifiedUserIcon from '@mui/icons-material/VerifiedUser';
import { Box, Chip, Container, Paper, Stack, Typography } from '@mui/material';
import type { PropsWithChildren } from 'react';

type AuthLayoutProps = PropsWithChildren<{
  title: string;
  subtitle: string;
}>;

export function AuthLayout({ title, subtitle, children }: AuthLayoutProps) {
  return (
    <Box
      sx={{
        minHeight: '100vh',
        py: 6,
        background:
          'radial-gradient(circle at top left, #ccfbf1, transparent 30%), linear-gradient(135deg, #eff6ff 0%, #f8fafc 100%)'
      }}
    >
      <Container maxWidth="lg">
        <Stack spacing={4}>
          <Paper
            elevation={0}
            sx={{
              p: 4,
              borderRadius: 6,
              border: '1px solid #d7e3f4',
              background: 'linear-gradient(145deg, rgba(255,255,255,0.94), rgba(240,249,255,0.88))'
            }}
          >
            <Stack direction={{ xs: 'column', md: 'row' }} spacing={3} justifyContent="space-between">
              <Box maxWidth={680}>
                <Typography variant="h3" gutterBottom>
                  {title}
                </Typography>
                <Typography variant="h6" color="text.secondary">
                  {subtitle}
                </Typography>
              </Box>
              <Stack direction="row" spacing={1} alignItems="flex-start" flexWrap="wrap">
                <Chip icon={<VerifiedUserIcon />} label="DDD" color="primary" />
                <Chip icon={<LoginIcon />} label="JWT + Refresh" color="secondary" />
                <Chip icon={<RefreshIcon />} label="Swagger + SQL Server" />
              </Stack>
            </Stack>
          </Paper>

          {children}
        </Stack>
      </Container>
    </Box>
  );
}
