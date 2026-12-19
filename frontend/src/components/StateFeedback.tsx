import { Alert, AlertTitle, Box, CircularProgress, Stack, Typography } from '@mui/material';

export function LoadingState({ message = 'Loading recipes...' }: { message?: string }) {
  return (
    <Stack
      alignItems="center"
      justifyContent="center"
      spacing={2}
      sx={{ py: 10 }}
      role="status"
      aria-live="polite"
    >
      <CircularProgress color="primary" size={44} thickness={4} />
      <Typography variant="body1" color="text.secondary">
        {message}
      </Typography>
    </Stack>
  );
}

export function ErrorState({
  title = 'Something went wrong',
  message,
  action,
}: {
  title?: string;
  message: string;
  action?: React.ReactNode;
}) {
  return (
    <Box sx={{ py: 3 }}>
      <Alert severity="error" variant="outlined" action={action} sx={{ bgcolor: '#FFF8F6' }}>
        <AlertTitle>{title}</AlertTitle>
        {message}
      </Alert>
    </Box>
  );
}
